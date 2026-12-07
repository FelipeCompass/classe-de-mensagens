# Tasks de implementação do BLEPNCA massificado

Este backlog parte do fonte [BLEPNCA.PL1](BLEPNCA.PL1) e do diagnóstico registrado em [RELATORIO_AJUSTES_BLEPNCA.md](RELATORIO_AJUSTES_BLEPNCA.md). A ordem abaixo considera dependências técnicas e reduz o risco de alterar o fluxo legado de concessão.

> **Escopo tecnológico:** toda a implementação será feita em **PL/I no mainframe**, com SQL estático DB2, pré-compilação, DBRM, bind/package e execução batch por JCL. Não faz parte do escopo implementar serviço, biblioteca ou fluxo em .NET. Os fontes C# existentes servem somente como referência documental; o contrato definitivo deve vir do DDL e do catálogo DB2.

## Visão geral

| ID | Task | Prioridade | Dependência | Responsável sugerido |
|---|---|---:|---|---|
| BLEPNCA-01 | Confirmar o contrato das tabelas DB2 | Bloqueante | Nenhuma | Desenvolvimento + DBA |
| BLEPNCA-02 | Formalizar situações e reprocessamento | Bloqueante | BLEPNCA-01 | Desenvolvimento + PO |
| BLEPNCA-03 | Obter e controlar o agendamento | Alta | BLEPNCA-01 | Desenvolvimento mainframe |
| BLEPNCA-04 | Implementar leitura da carga massificada | Alta | BLEPNCA-01 | Desenvolvimento mainframe |
| BLEPNCA-05 | Montar o cliente no formato esperado pelo legado | Alta | BLEPNCA-04 | Desenvolvimento mainframe |
| BLEPNCA-06 | Completar dados ausentes no novo formato | Alta | BLEPNCA-01 e 05 | Desenvolvimento mainframe |
| BLEPNCA-07 | Integrar o fluxo legado de concessão | Alta | BLEPNCA-05 e 06 | Desenvolvimento mainframe |
| BLEPNCA-08 | Atualizar o resultado de cada item da carga | Alta | BLEPNCA-02 e 07 | Desenvolvimento mainframe |
| BLEPNCA-09 | Implementar recuperação e reprocessamento sistêmico | Alta | BLEPNCA-02 e 08 | Desenvolvimento mainframe |
| BLEPNCA-10 | Parametrizar a mensagem do BVK | Alta | BLEPNCA-01 e 03 | Desenvolvimento mainframe |
| BLEPNCA-11 | Preservar e validar arquivos e relatórios | Alta | BLEPNCA-07 e 10 | Desenvolvimento + operação |
| BLEPNCA-12 | Tratar concorrência e idempotência | Alta | BLEPNCA-02, 03 e 08 | Desenvolvimento + DBA |
| BLEPNCA-13 | Preparar JCL, DBRM, bind e promoção | Alta | BLEPNCA-03 a 12 | Desenvolvimento + produção |
| BLEPNCA-14 | Criar massa e executar testes técnicos | Alta | BLEPNCA-03 a 13 | Desenvolvimento + QA |
| BLEPNCA-15 | Homologar com a área de negócio e operação | Alta | BLEPNCA-14 | PO + operação |
| BLEPNCA-16 | Preparar implantação e retorno | Média | BLEPNCA-15 | Desenvolvimento + produção |

---

## BLEPNCA-01 — Confirmar o contrato das tabelas DB2

**Objetivo:** eliminar as suposições de nomes, tipos, nulabilidade e relacionamentos usadas no fonte preliminar.

### Atividades

- Obter o DDL ou copybooks oficiais de:
  - `BLE.AGENDA_PROC_MASSIF`;
  - `BLE.ARQUIVO_MASSIF`;
  - `BLE.MENSAGEM_MASSIF`.
- Confirmar, em `AGENDA_PROC_MASSIF`:
  - chave `ID_AGENDAMENTO`;
  - `SITUACAO`;
  - `DT_REFERENCIA`;
  - campo de parecer;
  - vínculo com `COD_MSG_MASSIF`;
  - campos de totais;
  - `ULT_ATUALIZACAO`.
- Confirmar, em `ARQUIVO_MASSIF`:
  - chave `ID_ARQUIVO`;
  - vínculo com o agendamento;
  - dados do cliente, conta, produto e limite;
  - dígito verificador já preenchido pela origem;
  - situação;
  - campo para motivo da falha;
  - campo de quantidade de tentativas, se existente;
  - `ULT_ATUALIZACAO`.
- Confirmar os tamanhos de `COD_BVK_SMS`, `COD_BVK_MSG` e `COMPLEMENTO`.
- Verificar índices para a consulta por agendamento, situação, cliente e produto.

### Critérios de aceite

- Todos os host variables do PL/I correspondem ao tipo DB2.
- Todos os nomes usados nos comandos SQL existem no catálogo.
- O relacionamento agenda–mensagem está confirmado.
- Existe um índice adequado para o cursor principal.
- As divergências encontradas estão registradas e corrigidas no fonte.

---

## BLEPNCA-02 — Formalizar situações e reprocessamento

**Objetivo:** obter uma definição única para os estados da agenda e da carga.

### Atividades

- Validar com a PO e o DBA o uso das situações da carga:
  - `A` — aguardando;
  - `E` — enviada/processada;
  - `F` — falha funcional ou definitiva;
  - `S` — falha sistêmica reprocessável.
- Confirmar se existe uma situação intermediária para reservar o item durante o processamento.
- Confirmar que uma falha sistêmica libera a agenda para nova execução e terá uma nova tentativa controlada.
- Definir o estado final após a segunda falha sistêmica.
- Definir como uma agenda presa em `P` será recuperada depois de queda do job.
- Definir se o motivo e o número de tentativas serão persistidos.

### Critérios de aceite

- Máquina de estados aprovada pela PO.
- Transições permitidas documentadas.
- Limite de tentativas definido.
- Procedimento para agenda presa em `P` definido.
- Não existe possibilidade de repetição infinita de registros.

---

## BLEPNCA-03 — Obter e controlar o agendamento

**Objetivo:** localizar uma agenda elegível sem receber `ID_AGENDAMENTO` e controlar seu ciclo de vida.

### Atividades

- Preservar somente os parâmetros legados `ATUALIZA`, `ENQMX` e `ENQCT`.
- Consultar uma agenda em situação `A` antes da abertura do processamento.
- Comparar a consulta e a ordenação com a carga já implantada e validar a regra com a Dani.
- Validar que o agendamento está elegível.
- Atualizar a agenda de `A` para `P` antes da leitura.
- Atualizar de `P` para `C` somente depois da geração e fechamento dos arquivos.
- Gravar os totais processados, caso os campos existam no DDL.
- Manter `ATUALIZA=N` sem alterações no banco.

### Critérios de aceite

- O job não recebe `ID_AGENDAMENTO`.
- Ausência de agenda elegível encerra o job com mensagem identificável.
- Exatamente uma linha muda de `A` para `P`.
- `C` somente é gravado após a conclusão dos arquivos e relatórios.
- Execução de consulta não altera a agenda.

---

## BLEPNCA-04 — Implementar leitura da carga massificada

**Objetivo:** substituir integralmente a entrada dos arquivos `BLEVNC1` e `BLEVNE2`.

### Atividades

- Declarar o cursor da `BLE.ARQUIVO_MASSIF`.
- Filtrar por `ID_AGENDAMENTO` e situação.
- Ordenar por cliente, tipo de pessoa, produto e identificador da carga.
- Acrescentar o cursor nas rotinas `BPROPEN`, `BPRFETCH` e `BPRCLOSE`.
- Remover `OPEN`, `READ`, `ON ENDFILE` e `CLOSE` dos arquivos antigos de entrada.
- Manter apenas os arquivos de saída legados.
- Contabilizar somente os registros da primeira passagem como registros originais lidos.

### Critérios de aceite

- Não existe leitura de `BLEVNC1` ou `BLEVNE2`.
- Somente registros do agendamento solicitado são lidos.
- A primeira passagem seleciona apenas `A`.
- A passagem de reprocessamento seleciona somente o estado sistêmico aprovado.
- Um agendamento sem registros termina de forma controlada.

---

## BLEPNCA-05 — Montar o cliente no formato esperado pelo legado

**Objetivo:** reconstruir em memória o contrato antes fornecido pelos registros `BLEC10` e `BLEC20`.

### Atividades

- Agrupar todas as linhas do mesmo cliente antes de chamar `BPRPROC_ARRAYCLI`.
- Preencher `TBCLI` com produto e novo limite.
- Guardar todos os `ID_ARQUIVO` associados ao grupo.
- Validar a quantidade máxima de produtos suportada pelo array.
- Montar agência, espécie e conta no mesmo formato usado pelos relatórios.
- Recompor CPF/CNPJ de 14 posições usando o dígito fornecido pela origem.
- Garantir que nenhuma rotina de cálculo de dígito seja executada.
- Inicializar e limpar integralmente os arrays na mudança de cliente.

### Critérios de aceite

- Um cliente com vários produtos é processado uma única vez.
- Todos os identificadores da carga são preservados.
- Não ocorre mistura de produtos entre clientes.
- CPF/CNPJ e conta permanecem no layout dos arquivos atuais.
- O dígito verificador usado é exatamente o recebido da origem.
- Excesso de produtos gera falha controlada.

---

## BLEPNCA-06 — Completar dados ausentes no novo formato

**Objetivo:** fornecer ao núcleo legado os campos que antes vinham no cabeçalho do arquivo.

### Atividades

- Após localizar a concessão ativa, carregar de `BLE.LIMITE_CALCULADO`:
  - classificação de risco BRM;
  - perfil BRM;
  - classificação de risco Mix;
  - perfil Mix;
  - limite global calculado;
  - limite mínimo calculado;
  - limite máximo calculado;
  - limite calculado de cartão;
  - data/hora do cálculo.
- Confirmar a origem do código de parecer.
- Confirmar se o tipo de produto deve vir da carga ou ser derivado das tabelas de política.
- Rejeitar o registro quando os dados obrigatórios da concessão anterior não forem encontrados.

### Critérios de aceite

- Nenhum valor de risco, perfil ou limite é preenchido arbitrariamente com zero.
- Os dados carregados pertencem à mesma concessão localizada pelo fluxo.
- Ausência de dados obrigatórios produz rejeição funcional identificável.
- O cálculo obtém o mesmo resultado que o fluxo anterior para uma massa equivalente.

---

## BLEPNCA-07 — Integrar o fluxo legado de concessão

**Objetivo:** usar a entrada tabular sem modificar as regras atuais de concessão.

### Atividades

- Chamar `BPRPROC_ARRAYCLI` somente depois da montagem completa do cliente.
- Preservar consultas de concessão, políticas e taxas.
- Preservar validações de Mix, cartão e BPV.
- Preservar inclusões e atualizações BLE/BYA.
- Confirmar que `ATUALIZA=N` não executa atualizações.
- Revisar o limite dos arrays internos para produtos PMT agregados.

### Critérios de aceite

- As regras de concessão não foram duplicadas.
- O processamento usa as procedures legadas existentes.
- Uma massa equivalente produz os mesmos valores nas tabelas BLE/BYA.
- Os resultados com `ENQMX` e `ENQCT` permanecem compatíveis.

---

## BLEPNCA-08 — Atualizar o resultado de cada item da carga

**Objetivo:** manter a carga sincronizada com o resultado da concessão.

### Atividades

- Atualizar todos os IDs do cliente para `E` após sucesso.
- Atualizar todos os IDs para `F` após rejeição funcional.
- Fazer a atualização para `E` na mesma unidade de trabalho da concessão.
- Validar `SQLCODE` e quantidade de linhas atualizadas.
- Gravar o motivo da falha, se o DDL disponibilizar coluna.
- Gravar quantidade de tentativas, se o modelo aprovado possuir esse campo.

### Critérios de aceite

- Nenhum produto do grupo permanece em `A` depois de resultado definitivo.
- Não existe registro `E` sem concessão confirmada.
- Uma atualização que não afete exatamente a linha esperada provoca rollback.
- O motivo de rejeição fica disponível para operação quando houver coluna própria.

---

## BLEPNCA-09 — Implementar recuperação e reprocessamento sistêmico

**Objetivo:** cumprir o reprocessamento automático sem duplicar concessões ou saídas.

### Atividades

- Interceptar erro sistêmico durante o processamento de um cliente.
- Executar rollback da unidade de trabalho pendente.
- Marcar os itens da primeira falha como `S`.
- Reiniciar a leitura sem repetir registros já confirmados.
- Executar uma segunda passagem para `S`.
- Encerrar como `F` quando a nova tentativa falhar, caso esse seja o modelo aprovado.
- Descartar do buffer de saída concessões desfeitas pelo rollback.
- Reinicializar contador parcial de commit após rollback.
- Registrar diagnóstico suficiente no spool/log.

### Critérios de aceite

- Falha sistêmica na primeira tentativa é reprocessada.
- Rollback não gera linha indevida no BVK.
- Não ocorre loop infinito.
- Sucessos confirmados anteriormente não são processados novamente.
- A segunda falha termina no estado definido pela PO.

---

## BLEPNCA-10 — Parametrizar a mensagem do BVK

**Objetivo:** eliminar códigos e complementos fixos do arquivo `BLEVVK1`.

### Atividades

- Obter a mensagem vinculada à agenda.
- Mapear:
  - `COD_BVK_SMS` para `VK1CODSMSP06`;
  - `COD_BVK_MSG` para `VK1CODMSGP06`;
  - `COMPLEMENTO` para os campos de complemento do layout.
- Confirmar a regra para `VK1REGRAENVIOC02`.
- Definir como dividir ou truncar complemento de 50 posições no campo de 20.
- Validar mensagem inexistente, inativa ou incompleta.

### Critérios de aceite

- Não existem `4022`, `4023` ou textos fixos no fonte.
- O arquivo contém os códigos vinculados ao agendamento.
- Tamanhos incompatíveis são tratados sem truncamento silencioso.
- Agenda sem mensagem válida não inicia o processamento.

---

## BLEPNCA-11 — Preservar e validar arquivos e relatórios

**Objetivo:** garantir que a troca da entrada não altere as saídas operacionais.

### Atividades

- Manter `BLEVCR1`, `BLEVCR2` e `BLEVVK1`.
- Manter relatórios `BLERNC1` e `BLERNC2`.
- Validar cabeçalhos, detalhes, rodapés e negativa sem movimento.
- Confirmar DDs e destino do arquivo BVK.
- Comparar os layouts byte a byte com os arquivos atuais.
- Confirmar geração no servidor 031 e no ambiente operacional.

### Critérios de aceite

- Comprimento e posição de todos os campos permanecem iguais.
- Relatórios não apresentam mudança de conteúdo ou paginação não aprovada.
- Somente sucessos são gravados no arquivo BVK.
- A operação confirma o recebimento nos mesmos destinos atuais.

---

## BLEPNCA-12 — Tratar concorrência e idempotência

**Objetivo:** impedir processamento duplicado da agenda e das propostas.

### Atividades

- Tornar a transição `A → P` da agenda atômica.
- Validar que exatamente uma linha foi atualizada.
- Definir nível de isolamento e estratégia de lock.
- Avaliar execução concorrente para o mesmo agendamento.
- Avaliar retomada depois de queda entre commit DB2 e gravação física do BVK.
- Definir como regenerar o BVK sem repetir a concessão.
- Avaliar necessidade de registrar lote/execução nos sucessos.

### Critérios de aceite

- Duas execuções simultâneas não processam a mesma agenda.
- Uma proposta `E` não volta ao fluxo normal.
- Existe procedimento documentado para queda durante geração do arquivo.
- A retomada não duplica concessão.

---

## BLEPNCA-13 — Preparar JCL, DBRM, bind e promoção

**Objetivo:** integrar o programa ao ambiente batch mantendo o nome BLEPNCA.

### Atividades

- Manter no JCL somente os parâmetros legados `ATUALIZA`, `ENQMX` e `ENQCT`.
- Remover DDs exclusivos de `BLEVNC1` e `BLEVNE2`.
- Manter DDs de `BLEVCR1`, `BLEVCR2`, `BLEVVK1` e relatórios.
- Confirmar destino do arquivo enviado ao BVK.
- Pré-compilar SQL, compilar e linkar o PL/I.
- Gerar DBRM e executar bind/rebind de package e plano.
- Confirmar permissões DB2 para as três novas tabelas.
- Confirmar bibliotecas de execução e procedimento de promoção.

### Critérios de aceite

- Pré-compilação e compilação sem erros.
- Bind concluído.
- JCL passa validação de sintaxe.
- Programa encontra todas as DDs em execução.
- Usuário do batch possui privilégios de leitura e atualização necessários.

---

## BLEPNCA-14 — Criar massa e executar testes técnicos

**Objetivo:** comprovar o funcionamento e as recuperações antes da homologação.

### Cenários obrigatórios

1. nenhuma agenda em `A`;
2. múltiplas agendas em `A`, confirmando a ordenação aprovada;
3. agenda sem registros;
4. cliente PF com um produto;
5. cliente PJ com vários produtos;
6. produto cartão;
7. produto PMT;
8. cliente sem concessão ativa;
9. ausência de limite calculado;
10. rejeição por enquadramento Mix;
11. rejeição por enquadramento cartão;
12. falha na consulta BPV;
13. sucesso com situação `E`;
14. rejeição com situação `F`;
15. falha sistêmica seguida de sucesso;
16. falha sistêmica repetida;
17. execução com `ATUALIZA=N`;
18. duas execuções concorrentes;
19. queda antes do commit;
20. queda depois do commit e antes do fechamento do BVK;
21. mensagem BVK diferente por agendamento;
22. comparação com o BLEPNCA anterior usando massa equivalente.
23. inspeção do fonte confirmando ausência de comando de desvio incondicional;
24. inspeção e execução confirmando ausência de cálculo do dígito verificador;
25. confirmação de que o ID da agenda não é informado no JCL.

### Critérios de aceite

- Evidências de entrada, spool, SQL e arquivos anexadas.
- Estados finais correspondem ao esperado.
- Não existem concessões ou linhas BVK duplicadas.
- Relatórios comparados com o processo anterior.
- Todos os defeitos bloqueantes corrigidos.

---

## BLEPNCA-15 — Homologar com a área de negócio e operação

**Objetivo:** validar que o processo atende à PO e permanece operável.

### Atividades

- Demonstrar o ciclo completo da agenda.
- Validar resultados de sucesso e falha.
- Validar mensagem parametrizada.
- Validar arquivo recebido pelo BVK.
- Validar relatórios do servidor 031 e do ambiente operacional.
- Apresentar comportamento do reprocessamento sistêmico.
- Obter aceite formal da PO e da operação.

### Critérios de aceite

- Todos os oito critérios da PO possuem evidência.
- PO aprova o tratamento de falha funcional e sistêmica.
- Operação aprova spool, relatórios e procedimento de recuperação.
- Aceite formal registrado.

---

## BLEPNCA-16 — Preparar implantação e retorno

**Objetivo:** implantar com controle e possibilidade de recuperação.

### Atividades

- Definir janela de implantação.
- Guardar load module, DBRM/package e JCL anteriores.
- Planejar rebind e retorno.
- Definir agenda piloto com poucos registros.
- Monitorar primeira execução e recepção no BVK.
- Conferir totais da agenda, carga, relatórios e arquivo.
- Documentar contatos e decisões para incidente.

### Critérios de aceite

- Plano de implantação aprovado.
- Plano de retorno testado ou revisado.
- Agenda piloto definida.
- Monitoramento da primeira execução atribuído.
- Checklist pós-implantação concluído.

---

## Definição de pronto da entrega

A implementação estará pronta quando:

- o DDL estiver confirmado;
- o PL/I estiver pré-compilando e compilando sem erros;
- o bind estiver concluído;
- o JCL estiver atualizado;
- os estados `A/P/C/E/F/S` estiverem formalizados;
- todos os critérios da PO tiverem teste e evidência;
- os arquivos e relatórios tiverem sido comparados com o processo atual;
- o BVK tiver confirmado o arquivo parametrizado;
- a operação tiver um procedimento de recuperação;
- PO e operação tiverem aprovado a homologação.
