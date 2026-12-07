# Relatório comparativo da implementação do BLEPNCA massificado

## 1. Objetivo

Este relatório descreve as alterações realizadas sobre o código original do programa `BLEPNCA` para atender à demanda de processamento das propostas massificadas armazenadas em tabelas DB2.

Foram utilizados os seguintes artefatos:

- `VERSAOajustada`: fonte original, com aproximadamente 4.684 linhas;
- `BLEPNCA.PL1`: versão resultante do desenvolvimento, com aproximadamente 4.939 linhas.

O trabalho preservou o programa em PL/I e manteve o nome `BLEPNCA`. O núcleo existente de concessão, os relatórios operacionais e os layouts dos arquivos de saída foram mantidos. As principais alterações ficaram concentradas na origem dos dados, no controle do agendamento, na atualização da carga e no tratamento de falhas sistêmicas.

## 2. Situação encontrada no código original

O fonte original implementava o processo de concessão a partir de arquivos sequenciais. Ele já possuía a maior parte das regras necessárias para validar o cliente, calcular a concessão, atualizar as tabelas BLE/BYA, gerar os relatórios e produzir o arquivo destinado ao BVK.

Entretanto, o código original não atendia ao novo processamento massificado porque:

1. as propostas eram lidas dos arquivos `BLEVNC1` e `BLEVNE2`;
2. não existia leitura da nova tabela de propostas;
3. não existia controle do agendamento nas situações `P` e `C`;
4. os registros da carga não eram atualizados para `E` ou `F`;
5. não havia uma segunda tentativa controlada para falhas sistêmicas;
6. a mensagem utilizada na saída do BVK estava fixa no fonte;
7. os dados anteriormente entregues pelo cabeçalho do arquivo precisavam ser obtidos de outras tabelas;
8. a primeira proposta de adaptação recebia `ID_AGENDAMENTO` como parâmetro;
9. o controle de reinício utilizava comandos `GOTO`;
10. havia cálculo local do dígito verificador, embora a origem devesse entregá-lo preenchido.

## 3. Estratégia adotada

A solução não reescreveu o processo de concessão. O programa original foi utilizado como base e recebeu uma nova camada de entrada e controle.

O fluxo final ficou organizado desta forma:

1. validar os parâmetros legados;
2. localizar uma agenda aguardando processamento;
3. reservar a agenda, alterando sua situação de `A` para `P`;
4. consultar as propostas da agenda na nova tabela;
5. agrupar os produtos por cliente;
6. reconstruir em memória as estruturas esperadas pelo fluxo legado;
7. executar as regras existentes de concessão;
8. atualizar o resultado de cada item da carga;
9. reprocessar uma vez as falhas sistêmicas;
10. gerar os arquivos e relatórios existentes;
11. concluir a agenda, alterando sua situação de `P` para `C`.

## 4. Ajustes realizados

### 4.1 Substituição da entrada por arquivo

#### Como funcionava

O programa abria e lia `BLEVNC1`. O parecer era obtido de `BLEVNE2`. Esses arquivos forneciam ao programa o cliente, os produtos e diversos dados complementares.

#### Como ficou

Foi criado o cursor `CRSARQMASS` sobre `BLE.ARQUIVO_MASSIF`. A consulta filtra os registros pelo `ID_AGENDAMENTO` selecionado e pela situação correspondente à passagem atual.

O cursor recupera:

- identificador do registro da carga;
- produto;
- data de referência;
- números e dígito do cliente;
- tipo de pessoa;
- agência, espécie e conta;
- novo valor de limite.

As operações de abertura, leitura e fechamento dos antigos arquivos de entrada foram retiradas do fluxo. Os arquivos de saída permaneceram.

#### Por que foi necessário

Esse ajuste atende ao requisito de substituir a leitura por arquivo pela leitura das propostas carregadas na nova tabela.

### 4.2 Obtenção automática do agendamento

#### Problema identificado

Uma versão intermediária recebia `ID_AGENDAMENTO` no parâmetro do job. O critério posterior determinou que o ID não poderia ser informado na entrada.

#### Como foi resolvido

O contrato de parâmetros voltou ao tamanho legado de 26 posições, contendo somente:

- `ATUALIZA`;
- `ENQMX`;
- `ENQCT`.

A rotina `BPROBTEM_AGENDA` passou a consultar `BLE.AGENDA_PROC_MASSIF`, procurando uma agenda em situação `A`. A mesma consulta recupera a data de referência, o parecer e a mensagem associada ao envio para o BVK.

Na ausência do fonte da carga já implantada, foi adotado provisoriamente o menor `ID_AGENDAMENTO` elegível. Essa ordenação precisa ser comparada com a abordagem anterior e confirmada com a Dani.

#### Resultado

O job não recebe mais o identificador da agenda. O próprio programa identifica o lote que deve processar.

### 4.3 Controle da situação do agendamento

Foram implementadas as rotinas `BPROBTEM_AGENDA` e `BPRATU_AGENDA`.

Antes do processamento, a agenda é alterada de `A` para `P`. A atualização exige que a situação ainda seja `A` e que exatamente uma linha seja afetada. Essa condição funciona como uma reserva otimista e reduz o risco de duas execuções assumirem a mesma agenda.

Depois do processamento, da geração dos arquivos e da finalização dos relatórios, a agenda é alterada de `P` para `C`. Nesse momento também são gravados os totais operacionais previstos no modelo usado pelo fonte.

Quando `ATUALIZA=N`, o programa mantém o comportamento de consulta e não efetiva as atualizações de negócio.

### 4.4 Agrupamento das propostas por cliente

#### Problema identificado

A tabela possui um registro por produto, mas o fluxo legado processa um cliente com seu conjunto de produtos.

#### Como foi resolvido

O cursor foi ordenado por cliente, tipo de pessoa, produto e identificador da carga. Durante a leitura, o programa identifica a mudança de cliente e monta o array `TBCLI`.

Cada posição conserva:

- o produto;
- o novo limite;
- o `ID_ARQUIVO` correspondente.

Quando o cliente muda, o grupo completo é enviado para `BPRPROC_ARRAYCLI`. Assim, um cliente com vários produtos é processado uma única vez, e todos os registros da carga podem ser atualizados com o mesmo resultado.

### 4.5 Reconstrução dos dados esperados pelo legado

O arquivo anterior entregava campos que não estavam presentes no cursor inicial da nova carga, como risco, perfil e limites calculados.

Para não alterar as regras da concessão, esses dados passaram a ser recuperados das tabelas já relacionadas ao fluxo, principalmente `BLE.LIMITE_CALCULADO` e suas estruturas associadas.

Foram preservados dados como:

- classificação de risco BRM;
- perfil BRM;
- classificação de risco Mix;
- perfil Mix;
- limite global calculado;
- limite mínimo e máximo calculado;
- limite calculado do cartão;
- data e hora do cálculo.

Essa abordagem evita preencher dados obrigatórios com zero ou criar novas regras diferentes do processo existente.

### 4.6 Remoção do cálculo do dígito verificador

#### Problema identificado

A versão intermediária recompunha o CPF/CNPJ e calculava localmente dois dígitos verificadores.

O novo critério determinou que a rotina `BPRCALCULA_DV` não deveria ser executada, pois o dígito já viria preenchido pela origem.

#### Como foi resolvido

- a rotina `BPRCALCULA_DV` foi removida;
- todas as chamadas à rotina foram removidas;
- o cursor passou a ler `NC_CLIENTE`;
- o identificador de 14 posições passou a ser apenas formatado com os números e o dígito recebidos.

Para pessoa física, o programa monta o identificador com zeros à esquerda, o número do cliente e `NC_CLIENTE`. Para pessoa jurídica, utiliza `NUM_CLIENTE`, `NUM2_CLIENTE` e `NC_CLIENTE`.

O nome e o tipo DB2 de `NC_CLIENTE` ainda precisam ser confirmados no DDL oficial.

### 4.7 Preservação do fluxo de concessão

As rotinas de negócio existentes foram mantidas. O novo cursor alimenta as mesmas estruturas utilizadas pelo processamento anterior.

Continuam sendo executadas, conforme o produto e a configuração do job:

- localização da concessão ativa;
- consultas de limite negociado e calculado;
- validações de Mix e cartão;
- consultas de política e taxas;
- consulta do vencimento no BPV;
- tratamento de feriados e datas úteis;
- inclusões e atualizações nas tabelas BLE e BYA;
- controle de commit e rollback.

Essa decisão reduz o risco de o novo processo produzir uma concessão diferente daquela gerada pelo fluxo anterior para a mesma proposta.

### 4.8 Atualização individual dos registros da carga

Foi criada a atualização dos registros de `BLE.ARQUIVO_MASSIF` de acordo com o resultado do cliente.

As situações utilizadas são:

| Situação | Significado |
|---|---|
| `A` | Aguardando processamento |
| `E` | Processado com sucesso |
| `F` | Falha funcional ou falha sistêmica definitiva |
| `S` | Falha sistêmica aguardando uma nova tentativa |

Quando o cliente possui vários produtos, todos os `ID_ARQUIVO` guardados no array são atualizados.

A atualização para `E` participa da unidade de trabalho da concessão. Dessa forma, o item não fica marcado como enviado se as gravações da concessão forem desfeitas por rollback.

### 4.9 Reprocessamento de falhas sistêmicas

#### Problema identificado

O requisito determina o reprocessamento dos registros que falharem por causa sistêmica. Uma repetição sem limite poderia causar laço infinito.

#### Como foi resolvido

O processamento passou a possuir duas passagens:

1. primeira passagem para registros em situação `A`;
2. segunda passagem para registros em situação `S`.

Na primeira falha sistêmica:

- é executado rollback;
- as saídas ainda não confirmadas são descartadas;
- os registros do cliente são marcados como `S`;
- a agenda volta de `P` para `A`;
- o processamento é finalizado por `BPRERRO`.

Na próxima execução, o programa volta a selecionar a agenda e a segunda passagem processa os registros em `S`. Caso a falha se repita durante o reprocessamento, os registros são encerrados como `F`. Isso garante uma nova tentativa sem manter tratamento de erro dentro dos loops.

### 4.10 Remoção de comandos GOTO

#### Problema identificado

A versão intermediária utilizava desvio para reiniciar a leitura e iniciar a segunda passagem.

#### Como foi resolvido

O controle foi reestruturado com comandos estruturados de PL/I:

- `DO` para as duas passagens;
- `DO WHILE` para a leitura dos registros da passagem;
- `CALL BPRERRO` para finalizar o programa em erro fatal.

Não existem ocorrências de `GOTO`, `ITERATE` ou `LEAVE` no fonte resultante. O `ON ERROR` permanece centralizado fora dos loops.

### 4.11 Parametrização da mensagem do BVK

Os códigos e complementos fixos usados na saída do BVK foram substituídos pelos valores associados ao agendamento em `BLE.MENSAGEM_MASSIF`:

- `COD_BVK_SMS`;
- `COD_BVK_MSG`;
- `COMPLEMENTO`.

O arquivo `BLEVVK1` continua usando o layout existente. A mudança ocorre somente na origem do conteúdo parametrizável.

### 4.12 Preservação dos arquivos e relatórios

Foram preservados:

- `BLEVCR1`, com os registros rejeitados;
- `BLEVCR2`, com os registros processados;
- `BLEVVK1`, com os sucessos destinados ao BVK;
- relatórios `BLERNC1` e `BLERNC2`;
- cabeçalhos, detalhes, paginação, totalizadores e tratamento sem movimento.

Isso atende ao requisito de manter inalterado o funcionamento operacional existente no servidor 031 e no ambiente operacional.

## 5. Atendimento aos critérios

| Critério | Solução aplicada |
|---|---|
| Programa PL/I semelhante ao BLEPNCA | O próprio fonte completo do `BLEPNCA` foi usado como base. |
| Leitura da nova tabela em `A` | Cursor `CRSARQMASS` sobre `BLE.ARQUIVO_MASSIF`. |
| Sucesso em `E` e falha em `F` | Atualização de todos os itens do cliente depois do resultado. |
| Envio dos sucessos ao BVK | Geração de `BLEVVK1` mantida. |
| Mensagem parametrizada | Valores obtidos de `BLE.MENSAGEM_MASSIF`. |
| Agenda em `P` e depois `C` | Atualização condicionada pela situação anterior. |
| Reprocessamento sistêmico | Segunda passagem para registros em `S`. |
| Relatórios preservados | Rotinas e layouts legados mantidos. |
| ID da agenda fora dos parâmetros | Agenda localizada por consulta DB2. |
| Ausência de GOTO | Fluxo estruturado com `DO` e finalização de erro por `BPRERRO`. |
| Não executar `BPRCALCULA_DV` | Rotina removida e dígito lido de `NC_CLIENTE`. |

## 6. Validações estáticas realizadas

Foram executadas as seguintes verificações sobre `BLEPNCA.PL1`:

- existência da procedure principal `BLEPNCA`;
- correspondência entre as 62 procedures e seus respectivos `END`;
- ausência de chamadas para procedures novas sem definição;
- zero ocorrências de `GOTO`;
- zero ocorrências de `BPRCALCULA_DV`;
- zero ocorrências do parâmetro `AGENDA=`;
- ausência de abertura ou leitura de `BLEVNC1` e `BLEVNE2`;
- presença do cursor da nova carga;
- presença da consulta automática da agenda;
- presença do campo `NC_CLIENTE` no cursor e no `FETCH`;
- preservação dos arquivos de saída e das rotinas de relatório;
- preservação do fonte original `VERSAOajustada`.
- codificação do `BLEPNCA.PL1` igual ao padrão do original: ASCII de 7 bits, sem BOM e com quebras de linha CRLF;
- ausência de caracteres acentuados, caracteres de substituição e sequências corrompidas como `Ã`, `Â` ou `�` no fonte PL/I.

### Padrão de codificação do fonte PL/I

O arquivo original não utiliza caracteres acentuados no conteúdo físico. Palavras em comentários e mensagens são mantidas em ASCII, por exemplo `SITUACAO`, `ATUALIZACAO`, `CONCESSAO` e `REJEICAO`. Esse padrão deve ser preservado nas próximas alterações para evitar conversões incorretas durante a transferência e compilação no mainframe.

O fonte PL/I não deve ser salvo com BOM nem receber caracteres Unicode. A documentação Markdown pode permanecer em UTF-8, pois não participa da pré-compilação ou compilação do programa.

## 7. Pontos que ainda exigem confirmação

O ambiente local não possui pré-compilador PL/I/DB2, copybooks corporativos nem acesso ao catálogo DB2. Por isso, os pontos abaixo precisam ser confirmados no ambiente mainframe:

1. nome, tipo e nulabilidade de `NC_CLIENTE` em `BLE.ARQUIVO_MASSIF`;
2. nomes e tipos de todas as colunas das tabelas de agenda e carga;
3. regra oficial para selecionar uma agenda quando mais de uma estiver em `A`;
4. equivalência dessa seleção com a carga anteriormente implantada, validada com a Dani;
5. suporte do compilador utilizado aos blocos estruturados empregados no tratamento de erro;
6. índices para as consultas por agenda, situação e cliente;
7. política para recuperar uma agenda que fique presa em `P` após queda do job;
8. existência de coluna para persistir o motivo da falha e a quantidade de tentativas;
9. destino operacional do arquivo BVK e etapa responsável por disponibilizá-lo;
10. permissões, DBRM, package, plano e JCL definitivos.

## 8. Testes recomendados

Antes da implantação, devem ser executados pelo menos estes cenários:

1. nenhuma agenda em situação `A`;
2. duas agendas em `A`, confirmando a regra de prioridade;
3. agenda sem propostas;
4. pessoa física com um produto;
5. pessoa jurídica com vários produtos;
6. processamento funcional com sucesso e situação `E`;
7. rejeição funcional e situação `F`;
8. primeira falha sistêmica, situação `S` e sucesso no reprocessamento;
9. falha sistêmica repetida e encerramento em `F`;
10. execução com `ATUALIZA=N`;
11. duas execuções concorrentes;
12. queda antes e depois do commit;
13. conferência do dígito recebido da origem nos relatórios e no BVK;
14. comparação dos arquivos e relatórios com uma massa equivalente do processo anterior;
15. pré-compilação SQL, compilação PL/I, link, bind e execução pelo JCL.

## 9. Conclusão

O código original já continha o processo de concessão e as saídas operacionais. A implementação realizada aproveitou esse núcleo e substituiu a entrada por arquivos por um processamento controlado por tabelas DB2.

O programa resultante localiza automaticamente a agenda, lê e agrupa as propostas, executa o fluxo de concessão existente, atualiza o resultado individual da carga, reprocessa falhas sistêmicas uma vez, gera o arquivo do BVK e conclui o agendamento. Os comandos de desvio foram eliminados e o dígito verificador deixou de ser calculado pelo programa.

Com isso, o fonte atende estaticamente aos critérios informados. A conclusão técnica depende da confirmação do DDL, da regra de seleção da agenda e da pré-compilação e homologação no ambiente mainframe.
