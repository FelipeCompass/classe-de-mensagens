# Revisão do novo processamento massificado

> Revisão preliminar preservada como histórico. A decisão posterior foi manter o nome **BLEPNCA**. A implementação final e as conclusões atualizadas estão em `RELATORIO_AJUSTES_BLEPNCA.md`.

## Fonte adotada como base

O arquivo `VERSAOajustada`, com 4.684 linhas, é a versão principal para a evolução. O conteúdo corresponde ao fluxo completo do BLEPNCA e preserva as rotinas de concessão, geração dos arquivos BVK, relatórios, integrações e controle de commit.

A versão menor recebida anteriormente deve ser usada somente como referência funcional. Ela contém ideias para substituir a entrada por arquivo, mas termina no meio do processamento principal e não contém as subrotinas necessárias para compilar ou executar o programa.

## Diagnóstico da versão principal

O fonte completo ainda executa o comportamento antigo:

- declara o programa como `BLEPNCA`;
- abre `BLEVNC1` e `BLEVNE2` como arquivos de entrada;
- lê os registros de `BLEVNC1`;
- obtém os pareceres de `BLEVNE2`;
- não consulta a nova tabela de propostas massificadas;
- não controla o agendamento com as situações `P` e `C`;
- não atualiza os registros da carga para `E` ou `F`;
- não possui reprocessamento dos registros com falha sistêmica;
- mantém valores fixos relacionados à mensagem BVK.

Portanto, essa versão é uma boa base técnica, mas ainda não atende aos novos critérios da PO.

## Partes que devem ser preservadas

As rotinas abaixo representam o fluxo legado cuja alteração aumenta muito o risco funcional:

- `BPRPROC_ARRAYCLI` e as validações que ela coordena;
- consultas das concessões anteriores;
- `BPRINSERTDB2` e as inclusões das novas concessões;
- rotinas BYA;
- cálculo de datas e feriados;
- consultas BSS, BPV, BRM e BTP;
- `BPR_EFETIVADOS`;
- `BPR_REJEITADOS`;
- `BPRGRV_VCR1`;
- `BPRGRV_VCR2`;
- `BPRGRV_VK1`;
- layouts e chamadas dos relatórios operacionais;
- política atual de commits, após validar sua compatibilidade com a atualização da carga.

A mudança deve ficar concentrada na obtenção da entrada, na montagem de `TBCLI`, no controle da carga e no controle do agendamento.

## Alterações aproveitáveis da proposta menor

Faz sentido reaproveitar conceitualmente:

1. Obter `ID_AGENDAMENTO` por consulta à tabela de agendamento, sem recebê-lo no job.
2. Consultar a configuração do agendamento antes de iniciar a carga.
3. Atualizar o agendamento para `P` antes do processamento.
4. Ler a tabela de carga por `ID_AGENDAMENTO` e situação.
5. Ordenar os registros por cliente e produto para reconstruir a estrutura `TBCLI`.
6. Usar a data de referência e o parecer obtidos do agendamento.
7. Manter os arquivos `BLEVCR1`, `BLEVCR2` e `BLEVVK1`.
8. Atualizar os registros processados somente depois de conhecido o resultado da concessão.
9. Executar uma etapa controlada de reprocessamento das falhas sistêmicas.
10. Atualizar o agendamento para `C` somente depois de fechar o BVK e finalizar os relatórios.

## Alterações que não devem ser copiadas sem revisão

### Nome BLEPNCA

Após esta análise preliminar, foi decidido manter `BLEPNCA` no `PROC`, na documentação e no link. A versão final segue essa decisão. Job, plano/package DB2 e bibliotecas de implantação ainda devem ser conferidos pelo processo normal de promoção.

### Situação `S` não formalizada

A proposta menor introduziu `S` para falha sistêmica, enquanto os critérios mencionam `A`, `E` e `F`. Antes da implementação, deve ser aprovado um dos modelos:

- `F` representa todas as falhas e outro campo informa se a falha é reprocessável; ou
- `F` representa falha funcional e `S` representa falha sistêmica reprocessável.

Sem essa decisão, o critério de reprocessamento não pode ser implementado de forma segura.

### Reprocessamento sem limite

Não deve existir uma nova leitura contínua de registros `S` sem contador de tentativas. Uma falha persistente criaria repetição ou deixaria o job sem conclusão previsível.

Devem ser definidos:

- número máximo de tentativas por execução;
- número máximo total de tentativas;
- momento do reprocessamento, na mesma execução ou em uma execução posterior;
- situação final após exceder o limite.

### Identificação dos registros da carga

Cada linha da carga possui um identificador, mas o fluxo de concessão trabalha agrupado por cliente. É necessário guardar todos os identificadores associados ao cliente dentro da estrutura de trabalho ou atualizá-los por uma chave completa e inequívoca.

Não é suficiente manter somente um `ID_ARQUIVO` escalar durante o `FETCH`, pois um cliente pode possuir vários produtos.

### Dados ausentes na nova entrada

O arquivo antigo fornece informações que não aparecem no cursor proposto, incluindo risco, perfil, limites calculados, tipo de cálculo, código de parecer e tipo de produto.

Para cada campo deve ser documentado se ele será:

- obtido de outra tabela;
- derivado a partir do produto;
- carregado pelo agendamento;
- preenchido com uma regra fixa aprovada;
- eliminado do novo fluxo.

Não se deve chamar `BPRPROC_ARRAYCLI` antes de montar integralmente o mesmo contrato de dados esperado pelo fluxo legado.

## Modelo recomendado de situações

| Situação | Significado | Reprocessar |
|---|---|---|
| `A` | Aguardando processamento | Sim |
| `P` | Registro reservado por uma execução | Apenas em recuperação controlada |
| `E` | Concessão concluída e enviada para o arquivo BVK | Não |
| `F` | Falha funcional ou definitiva | Não |
| `S` | Falha sistêmica temporária | Sim, com limite |

O `P` no registro da carga não está explicitamente solicitado, mas é recomendável para impedir que duas execuções processem a mesma proposta. Se não for permitido adicionar essa situação, o bloqueio deve ser garantido pelo agendamento e pela estratégia de isolamento DB2.

## Transação e consistência

Para cada cliente, a mesma unidade lógica deve controlar:

1. geração da concessão;
2. atualizações das tabelas BLE/BYA;
3. atualização dos registros da carga;
4. registro de motivo e tentativa.

O arquivo BVK não participa da transação DB2. Por isso, o programa precisa evitar situações em que a concessão seja confirmada sem que o registro possa ser enviado ao BVK.

A alternativa mais segura é registrar no banco quais sucessos pertencem à execução e gerar o BVK a partir dos sucessos já confirmados. Assim, o arquivo pode ser regenerado depois de uma interrupção sem repetir a concessão.

## Mensagem BVK

A parametrização deve preencher explicitamente os campos já existentes no layout:

- código da mensagem SMS;
- código da mensagem geral;
- regra de envio;
- complemento de 20 posições;
- complemento de 50 posições.

É necessário validar os tamanhos dos campos da tabela contra os campos `PIC` e `CHAR` do arquivo para impedir truncamento silencioso.

## Controle do agendamento

O fluxo atualizado é:

1. localizar uma agenda elegível em situação `A` pela mesma regra da carga implantada;
2. obter seu `ID_AGENDAMENTO` e a mensagem associada;
3. impedir outra execução para a mesma agenda;
4. atualizar para `P`;
5. processar a carga;
6. finalizar os relatórios;
7. gerar e fechar o BVK;
8. atualizar totais da agenda;
9. atualizar para `C`.

Também deve existir uma situação ou procedimento de recuperação para erro fatal. Sem isso, uma queda deixa a agenda permanentemente como `P`.

## Atendimento dos critérios na versão atual

| Critério | Estado no fonte de 4.684 linhas |
|---|---|
| Programa PL/I | Atendido na versão final mantendo o nome BLEPNCA por decisão posterior |
| Leitura da nova tabela em `A` | Não atendido |
| Geração da concessão | Atendido pelo fluxo legado existente |
| Atualização `E`/`F` | Não atendido |
| Arquivo BVK | Atendido pelo fluxo legado, ainda sem vínculo com a nova carga |
| Mensagem parametrizada | Não atendido |
| Agenda `P`/`C` | Não atendido |
| Reprocessamento sistêmico | Não atendido |
| Relatórios inalterados | Atendido no código atual e deve ser preservado |

## Artefatos adicionais necessários

Além do fonte PL/I, a entrega deve incluir ou confirmar:

- DDL das tabelas de carga, agenda e mensagem;
- índices da consulta por agenda, situação e cliente;
- regra de concorrência;
- JCL do novo programa;
- DDs de saída e destino do BVK;
- etapa que transfere ou disponibiliza o BVK;
- bind do novo package e plano;
- permissões DB2;
- política de restart;
- monitoramento de agenda presa em `P`;
- massa e roteiro de testes;
- comparação dos relatórios antigo e novo;
- teste de regeneração do BVK;
- teste com vários produtos para o mesmo cliente;
- teste de falha após commit e antes do fechamento do arquivo.

## Sequência recomendada de implementação

1. Copiar o fonte completo para o nome definitivo do novo programa.
2. Preservar as rotinas de concessão e relatório.
3. Definir os contratos das tabelas e situações.
4. Implementar leitura e bloqueio da agenda.
5. Implementar o cursor da carga.
6. Mapear os registros da tabela para `TBCLI`.
7. Armazenar os IDs de todos os registros do cliente.
8. Integrar a atualização de situação à transação da concessão.
9. Implementar reprocessamento limitado.
10. Parametrizar a mensagem BVK.
11. Finalizar agenda somente após arquivo e relatórios.
12. Validar reinício, concorrência e idempotência.

