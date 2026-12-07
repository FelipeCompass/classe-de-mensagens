# Relatório de revisão e complementação do BLEPNCA

> **Escopo:** a solução é um programa **PL/I batch para mainframe**, com SQL estático DB2 e execução por JCL. Não há implementação .NET. Os objetos C# encontrados no repositório foram consultados somente como referência documental; o DDL DB2 é a fonte oficial.

## Resultado

A versão completa foi gerada em `BLEPNCA.PL1`, tomando como base integral o fonte de 4.684 linhas armazenado em `VERSAOajustada`. O nome do programa, da procedure principal e do link permanece **BLEPNCA**, conforme decisão do responsável pela manutenção.

O fonte-base não foi sobrescrito. Isso permite comparar a implementação nova com o fluxo legado e evita perder a referência usada atualmente.

## O que foi preservado

O processamento de concessão existente foi mantido, incluindo:

- consultas e validações de concessões nas tabelas `LIMITE_NEGOCIADO`, `DIVISAO_LIM_NEGOC`, `PRODUTO_LIM_NEGOC`, `LIMITE_CALCULADO`, `DIVISAO_LIM_CALC` e `PRODUTO_LIM_CALC`;
- validações de enquadramento do Mix e do cartão;
- consulta de dia de vencimento no BPV;
- gravações nas tabelas do BLE e do BYA;
- geração dos arquivos `BLEVCR1`, `BLEVCR2` e `BLEVVK1`;
- relatórios `BLERNC1` e `BLERNC2`, inclusive cabeçalhos, detalhes, rodapés e comportamento sem movimento;
- parâmetros legados `ATUALIZA`, `ENQMX` e `ENQCT`.

Essa preservação é necessária porque a solicitação troca a origem das propostas, mas não redefine as regras de concessão nem o formato dos relatórios e do arquivo BVK.

## O que faltava na versão de 4 mil linhas

### 1. A entrada ainda era feita por arquivo

O programa ainda abria e lia `BLEVNC1` e `BLEVNE2`. Isso não atendia ao requisito de consumir propostas da nova tabela.

Foi incluído o cursor `CRSARQMASS`, que lê `BLE.ARQUIVO_MASSIF` por `ID_AGENDAMENTO` e situação, ordenando os registros por cliente e produto. As aberturas, leituras e fechamentos dos dois arquivos de entrada foram removidos. Os três arquivos de saída foram mantidos.

### 2. O agendamento precisava ser obtido pelo próprio programa

O processo não recebe `ID_AGENDAMENTO` como parâmetro. Foi preservado o contrato legado de 26 posições, contendo apenas `ATUALIZA`, `ENQMX` e `ENQCT`.

`BPROBTEM_AGENDA` consulta a tabela de agendamento e seleciona uma linha em situação `A`, junto com a mensagem parametrizada do BVK. Em seguida, `BPRATU_AGENDA('P')` tenta reservar exatamente essa linha com a condição `SITUACAO = 'A'`.

Como o fonte da carga já implantada não foi disponibilizado, a versão usa o menor `ID_AGENDAMENTO` elegível. Essa ordenação deve ser confrontada com a regra aplicada anteriormente e validada com a Dani antes do bind definitivo.

### 3. Não havia controle P/C do agendamento

Foram criadas as rotinas `BPROBTEM_AGENDA` e `BPRATU_AGENDA`.

- `P` é gravado antes do início da leitura das propostas.
- `C` é gravado somente depois do processamento, da geração do BVK e do fechamento dos arquivos de saída.
- A mudança para `P` exige que o estado anterior seja `A` e que exatamente uma linha seja atualizada. Isso reduz o risco de duas execuções processarem o mesmo agendamento.
- A mudança para `C` exige que o estado anterior seja `P`.
- Com `ATUALIZA=N`, nenhuma situação é alterada.

### 4. Não havia atualização individual da carga

Cada item da carga agora conserva seu `ID_ARQUIVO` no mesmo array dos produtos do cliente. Isso é necessário porque um cliente pode possuir mais de um produto.

Os estados usados são:

| Situação | Significado | Momento da gravação |
|---|---|---|
| `A` | Aguardando processamento | Estado selecionado na primeira passagem |
| `E` | Enviada/processada com sucesso | Depois de concluir as gravações da concessão e antes do commit |
| `F` | Falha funcional ou falha sistêmica após nova tentativa | Depois da rejeição ou da segunda falha sistêmica |
| `S` | Falha sistêmica pendente de reprocessamento | Depois do rollback da primeira falha sistêmica |

A atualização para `E` participa da mesma unidade de trabalho da concessão. Assim, uma falha antes do commit não deixa a carga como enviada sem que a concessão tenha sido confirmada.

### 5. Não existia reprocessamento de falhas sistêmicas

O processamento agora tem duas passagens:

1. registros em `A`;
2. registros em `S`.

Na primeira falha sistêmica, o cliente sofre rollback, seus itens são marcados como `S` e a agenda volta de `P` para `A`. O processamento é encerrado pelo tratamento padronizado `BPRERRO`. Na próxima execução, a segunda passagem processa os registros em `S`. Se a falha sistêmica se repetir durante o reprocessamento, os itens são encerrados como `F`.

### 6. A mensagem do BVK estava fixa no fonte

Os códigos `4022` e `4023` e os complementos literais foram substituídos pelos dados obtidos da mensagem vinculada ao agendamento em `BLE.MENSAGEM_MASSIF`:

- `COD_BVK_SMS`;
- `COD_BVK_MSG`;
- `COMPLEMENTO`.

Com isso, o arquivo `BLEVVK1` continua no padrão legado, mas seu conteúdo parametrizável vem do agendamento.

### 7. A nova entrada não possuía todos os campos do cabeçalho legado

O arquivo antigo entregava risco, perfil e limites calculados no registro `BLEC10`. A tabela de carga informada contém os dados da proposta, mas não esses campos.

Para preservar o cálculo, após localizar a concessão ativa o programa copia de `BLE.LIMITE_CALCULADO` os seguintes dados:

- risco e perfil BRM;
- risco e perfil Mix;
- limite global, mínimo e máximo calculado;
- limite calculado de cartão;
- data/hora do cálculo.

Essa solução usa a mesma versão de `LIMITE_CALCULADO` já relacionada à concessão localizada pelo fluxo legado. Preencher esses campos com zero mudaria o cálculo e poderia gerar concessões incorretas.

### 8. O CPF/CNPJ precisava ser recomposto sem calcular o dígito

O legado usa um identificador de 14 posições nos relatórios e no BVK. A tabela separa `NUM_CLIENTE`, `NUM2_CLIENTE` e `TIPO_PESSOA`.

Foi incluída a recomposição do CPF/CNPJ usando `NUM_CLIENTE`, `NUM2_CLIENTE`, `TIPO_PESSOA` e o dígito já fornecido em `NC_CLIENTE`. A chave DB2 continua usando os campos numéricos originais; a recomposição serve para manter os formatos dos arquivos e relatórios. Nenhuma rotina de cálculo de dígito é chamada pelo novo fluxo.

### 9. O parecer vinha de um segundo arquivo

O arquivo `BLEVNE2` foi eliminado. O texto do parecer passa a vir de `DESCR_PARECER` do agendamento. Quando estiver vazio, o programa usa a descrição funcional padrão de concessão massificada já existente no código legado.

## Atendimento aos critérios da PO

| Critério | Atendimento na versão completa |
|---|---|
| Programa PL/I semelhante ao BLEPNCA | O próprio `BLEPNCA` foi mantido e seu núcleo legado foi preservado. |
| Ler situação A da nova tabela | `CRSARQMASS` filtra `ID_AGENDAMENTO` e `SITUACAO='A'`. |
| Executar concessão e atualizar E/F | `BPRPROC_ARRAYCLI` continua executando o fluxo e chama a atualização da carga para `E` ou `F`. |
| Enviar sucessos ao BVK | `BPR_EFETIVADOS` e `BPRGRV_VK1` foram mantidos. |
| Usar mensagem parametrizada | Os dados são carregados de `MENSAGEM_MASSIF` pelo vínculo do agendamento. |
| Agenda P/C | Atualização controlada antes da leitura e após a geração dos arquivos. |
| Reprocessar falhas sistêmicas | Segunda passagem para situação `S`, com uma nova tentativa. |
| Preservar relatórios | As rotinas `BLERNC1` e `BLERNC2` não foram reescritas. |
| Obter ID do agendamento sem parâmetro | `BPROBTEM_AGENDA` seleciona uma agenda em `A`; o parâmetro continua com o layout legado de 26 posições. |
| Não usar desvio incondicional | As duas passadas usam `DO`; erros fatais são finalizados por `BPRERRO`, sem desvios para fora dos loops. |
| Não calcular dígito verificador | O cursor lê `NC_CLIENTE` da origem e a montagem apenas formata o identificador. |

## Pontos que exigem conferência com o DDL

Não foi fornecido o DDL nem o copybook das tabelas `AGENDA_PROC_MASSIF` e `ARQUIVO_MASSIF`. O fonte usa os nomes encontrados no código parcial e nos objetos da solução, mas estes campos precisam ser comparados com o catálogo DB2 antes do bind:

### `BLE.AGENDA_PROC_MASSIF`

- `ID_AGENDAMENTO`
- `SITUACAO`
- `DT_REFERENCIA`
- `DESCR_PARECER`
- `COD_MSG_MASSIF`
- `QTD_LIDO`
- `QTD_GRAVADO`
- `QTD_REJEITADO`
- `QTD_HABILITADO`
- `ULT_ATUALIZACAO`

### `BLE.ARQUIVO_MASSIF`

- `ID_ARQUIVO`
- `ID_AGENDAMENTO`
- `COD_PROD_CRED`
- `DT_REFERENCIA`
- `NUM_CLIENTE`
- `NUM2_CLIENTE`
- `NC_CLIENTE`
- `TIPO_PESSOA`
- `AGE_CONTA_CORR`
- `ESP_CONTA_CORR`
- `CTA_CONTA_CORR`
- `VALOR_NOVO_LIMITE`
- `SITUACAO`
- `ULT_ATUALIZACAO`

Os campos de `BLE.MENSAGEM_MASSIF` foram conferidos nos fontes C# presentes no projeto: `COD_MSG_MASSIF`, `COD_BVK_MSG`, `COD_BVK_SMS` e `COMPLEMENTO`.

O motivo de falha permanece nos relatórios e logs do fluxo legado. Ele não foi gravado na tabela da carga porque o nome de uma coluna de motivo não foi fornecido. Caso exista, a rotina `BPRATU_ARQMASSIF` é o ponto correto para incluí-la.

## Validações executadas

- o arquivo gerado contém a procedure principal `BLEPNCA`;
- todas as procedures internas possuem `END` correspondente;
- não existem procedures novas sem definição;
- o ID do agendamento não aparece no contrato de entrada;
- não existe comando de desvio incondicional no fonte;
- não existe rotina nem chamada de cálculo do dígito verificador;
- não há `OPEN`, `READ` ou `CLOSE` dos antigos arquivos de entrada `BLEVNC1` e `BLEVNE2`;
- os arquivos de saída e as rotinas de relatório permanecem presentes;
- os valores fixos `4022`, `4023`, `CONTEUDO M1C20` e `ind_push_ble` foram removidos da gravação BVK;
- o fonte-base `VERSAOajustada` não foi modificado.

Não foi possível executar pré-compilação PL/I/DB2 neste ambiente, pois o compilador, os copybooks corporativos e o catálogo DB2 não estão disponíveis. A validação final deve incluir pré-compilação, bind e execução controlada com uma agenda de teste.

## Cenários mínimos para homologação

1. nenhuma agenda em situação `A`;
2. mais de uma agenda em `A`, confirmando a regra de ordenação aprovada;
3. agenda sem registros;
4. um cliente com um produto processado com sucesso;
5. um cliente com vários produtos processados com sucesso;
6. rejeição funcional, confirmando situação `F` e relatório `BLERNC1`;
7. falha sistêmica na primeira passagem, confirmando `S` e o reprocessamento;
8. falha sistêmica repetida, confirmando encerramento em `F`;
9. sucesso, confirmando situação `E`, relatório `BLERNC2` e registro no `BLEVVK1`;
10. execução com `ATUALIZA=N`, confirmando ausência de alterações no banco;
11. duas execuções concorrentes para o mesmo agendamento, confirmando que apenas uma muda de `A` para `P`;
12. comparação byte a byte dos layouts `BLEVCR1`, `BLEVCR2` e `BLEVVK1` com o processo anterior.


