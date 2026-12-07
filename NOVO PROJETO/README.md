# Mensagem Massif — CRE2507P

Esta pasta foi alinhada às camadas Q e S ajustadas a partir dos fontes funcionais enviados.
Identificador confirmado: mm. Tabela confirmada: BLE.MENSAGEM_MASSIF.

## Como usar no ambiente

1. Preserve os csproj, AssemblyInfo, GUIDs, referências e HintPaths que você já corrigiu no ambiente.
   Esta pasta contém fontes e telas; não contém projetos novos configurados para as suas DLLs.
2. Use uma única definição de Bergs.Ble.Blebtoxn.TOMensagemMassif.
   O arquivo Blebtoxn/pgm/Blebtoxn_TOMensagemMassif.cs deve ser incluído no Blebtoxn.
   Se o TO já existir, compare e alinhe a definição, sem adicionar uma classe duplicada.
3. Substitua a Q e a S por:
   - Bleqmmxn_MensagemMassificada/pgm/Bleqmmxn_MensagemMassif.cs
   - Blesmmxn_MensagemMassificada/pgm/Blesmmxn_MensagemMassificada.cs
4. Na W, inclua Cadastro.cs, Filtro.cs, Lista.cs e EntradaMensagemMassif.cs da pasta pgm.
   Inclua/publique os três ASMX, três XHTML e três JS da pasta link.
5. Na S, substitua o item Compile Blesmmxn_MensagemMassif.cs por Blesmmxn_MensagemMassificada.cs.
   Nao mantenha as duas versoes da S no projeto. Evite definicoes duplicadas do TO e do leitor W.
6. Compile na ordem Blebtoxn → Q → S → W e publique o conjunto de DLLs compatíveis.
   A classe da S e Bergs.Ble.Blesmmxn.MensagemMassificada; a Q permanece MensagemMassif e o TO, TOMensagemMassif.
7. Mantenha no MM4 a associação dos scripts às telas e a criação de oCadastro/oFiltro/oLista,
   seguindo a configuração do projeto de referência.

Os fontes C# são UTF-8. Os XHTML usam entidades numéricas XML nos acentos e declaração ISO-8859-1, conforme a referência MM4. Os JavaScripts usam escapes Unicode nas strings. Telas e scripts contêm somente bytes ASCII, compatíveis com UTF-8 e ISO-8859-1. Não substituir os csproj funcionais por projetos de outra versão.

## Contrato alinhado ao gerador

| Coluna / atributo XML | Propriedade | Tipo e limite |
| --- | --- | --- |
| COD_MSG_MASSIF / cod_msg_massif | CodMsgMassif | short / Int16, chave |
| DESCR_MENSAGEM / descr_mensagem | DescrMensagem | string, 100, obrigatório |
| COD_BVK_MSG / cod_bvk_msg | CodBvkMsg | short / Int16, obrigatório |
| COD_BVK_SMS / cod_bvk_sms | CodBvkSms | short / Int16, obrigatório conforme S gerada |
| COMPLEMENTO / complemento | Complemento | string opcional, 50 |
| IND_PRINCIPAL / ind_principal | IndPrincipal | CampoObrigatorio<string>; S/N no banco e XML |
| COD_OPERADOR / cod_operador | CodOperador | string, 6, usuário autenticado |
| ULT_ATUALIZACAO / ult_atualizacao | UltAtualizacao | DateTime / TIMESTAMP(6) |

O mapeamento SQL veio da Q gerada. O TO fornecido aqui representa IND_PRINCIPAL como
O TO usa CampoObrigatorio<string> para IND_PRINCIPAL, com valores S ou N e mapeamento CHAR(1). A alteracao para enum foi revertida temporariamente.
Os códigos são aceitos de 0 a 32767; não são textos nem códigos decimais de dez posições.
Não há campo de tipo/canal da mensagem no BLE.

## Comportamento

- CRUD, contagem e listagem paginada de 20 registros.
- Filtros por código, descrição (LIKE contém) e código BVK.
- Inclusao consulta o codigo disponivel e o exibe como sugestao somente para leitura.
  Q.Incluir calcula o codigo por NVL/MAX, com bloqueio transacional iniciado pela S.
- Chave imutável na edição; leitura de código e timestamp para obtenção/exclusão.
- Campos obrigatórios na inclusão; alterações parciais na S não podem enviar descrição vazia.
- Na W, todos os dados obrigatórios são enviados ao salvar.
- Operador obtido no servidor. Timestamp automático via CURRENT_TIMESTAMP na Q.
- Alteração/exclusão usam o timestamp original no WHERE para detectar concorrência.
- Ao marcar S, a S desmarca as outras principais dentro da mesma transação.
  As desmarcações usam Q.Alterar, atualizando operador/timestamp.
- Pode haver zero principais ao desmarcar ou excluir, conforme comportamento ainda não restringido pela área.
- Exclusão física e tratamento padrão PWX para duplicidade e FK.
- Complemento vazio é convertido em NULL.
- A regra de principal único foi incorporada às versões desta pasta:
  elas têm esse acréscimo em relação aos arquivos isolados AJUSTE Q e AJUSTE S.

Todas as gravações da S obtêm um bloqueio de tabela com
LOCK TABLE BLE.MENSAGEM_MASSIF IN EXCLUSIVE MODE dentro do EscopoTransacional.
Isso serializa as manutenções, inclusive quando a tabela está vazia.
Validar o suporte do método AlterarDados ao comando, privilégios DB2 e retenção até commit/rollback.
Não chamar a gravação da Q diretamente fora da S.
Uma falha no bloqueio ou na desmarcação é devolvida e a transação não é efetivada.

## Controles das telas

| Controle | Campo |
| --- | --- |
| txtCodMsgMassif | código sugerido automaticamente e somente leitura |
| txtDescrMensagem | descrição |
| txtCodBvkMsg | código BVK |
| txtCodBvkSms | código SMS |
| txtComplemento | complemento |
| chkPrincipal / txtIndPrincipal | checkbox / valor oculto S ou N |
| txtUltAtualizacao | timestamp integral oculto, sem máscara |
| txtUltAtualizacao2 | data somente para exibição |
| txtCodOperador | operador somente para exibição |

Endpoints: Blewmmxn_Cadastro.asmx, Blewmmxn_Filtro.asmx e Blewmmxn_Lista.asmx.
Telas: Blewmmhn_Cadastro.xhtml, Blewmmhn_Filtro.xhtml e Blewmmhn_Lista.xhtml.
Scripts: Blesmmhn_Cadastro.js, Blesmmhn_Filtro.js e Blesmmhn_Lista.js.
Ação da linha: clicarCelulaLista(acao, codMsgMassif, ultAtualizacao).
Colunas: código, descrição, BVK, SMS, principal e excluir.
O cadastro recarrega o timestamp depois de alterar. A exclusão pela lista retorna à primeira página.
O código, BVK e SMS usam campos de 6 posições visuais, com limite de 5 dígitos.
A descrição ocupa 2 linhas por 40 colunas e mantém o limite de 100 caracteres.
Os asteriscos vermelhos ficam após descrição, BVK e SMS. Código é calculado pelo sistema. A observação geral de obrigatoriedade foi retirada.

## Código automático por consulta

A inclusao chama Cadastro.asmx/Obter com txtConsultarCodigo=S. A W chama S.ConsultarCodigoDisponivel e a Q executa a consulta NVL/MAX.
Ao salvar, Q.Incluir executa uma unica vez:
SELECT NVL(MAX(INTEGER(COD_MSG_MASSIF)), 0) + 1 AS COD_MSG_MASSIF FROM BLE.MENSAGEM_MASSIF.
A Q valida o limite Int16, popula o identificador no TO e limpa o comando antes do INSERT.
Tabela vazia gera 1. Lacunas nao sao reaproveitadas. O calculo pela listagem foi removido.
Obter retorna sugestao quando txtConsultarCodigo=S; nas demais chamadas consulta o registro existente.
Na inclusao, a S obtem o bloqueio transacional existente antes de chamar Q.Incluir.
Inclusoes simultaneas recalculam o codigo sob o bloqueio transacional.
A W devolve cod_msg_massif efetivamente salvo e o JavaScript usa esse valor para pesquisar.
Ao chegar a 32767, a inclusão retorna falha. Excluir o maior código permite sua reutilização.
Não requer SEQUENCE, IDENTITY nem nova DDL.
Atualizar Q, S, W e arquivos link em conjunto, e recarregar o navegador sem cache.

## Correção dos caracteres

A imagem recebida mostra o padrão de UTF-8 interpretado como ISO-8859-1.
Entidades XML (ex.: &#243;) e escapes JS (ex.: \\u00f3) mantêm o texto correto
sem depender do charset adotado pelo transporte MM4. Validar a renderização no ambiente.

## Pendências externas

- Confirmar criação da tabela e aplicar a FK da BLE.AGENDA_PROC_MASSIF com exclusão restrita.
  Sem a FK, capturar ChaveEstrangeiraReferenciadaException não bloqueia sozinho a exclusão.
- Informar dois códigos BTR e a assinatura de LogAuditoria para configurar Incluir/Alterar/Excluir na Q.
  Nenhum código fictício foi colocado; a auditoria BTR ainda não está configurada.
- Criar o menu/transação PHA e verificar permissões no servidor, inclusive chamadas diretas aos ASMX.
  Os metadados das telas não substituem a autorização no servidor.
- Validar no MM4 o carregamento dos scripts, a serialização dos campos vazios e do timestamp,
  a paginação e a renderização de valores textuais.
- Compilar com .NET Framework 4.8 e DLLs corporativas e testar no DB2.
  Este ambiente não dispõe dessas referências para uma compilação completa.

## Verificação local

- C#: dotnet run --project "NOVO PROJETO/verificacao/Verificar.csproj"
- JavaScript: node "NOVO PROJETO/verificacao/verificar-telas.cjs"
- Sintaxe JS: node --check em cada script; XHTML validado por parser XML.

A verificação C# confere a sintaxe dos sete fontes e executa a S, o TO e o leitor W reais
com Q/PWX simulados em Cenarios.cs.txt. Verifica troca de principal, rollback, bloqueio com falha,
duplicidade, obrigatórios, contrato Int16, limpeza de complemento e precisão do timestamp.
Não é uma compilação contra as DLLs corporativas nem um teste do bloqueio real no DB2.
Os testes JS também usam infraestrutura simulada. Não representam homologação no MM4.

Testar em homologação: duplicidade, obrigatórios, códigos fora de Int16, limites de texto,
limpeza de complemento, combinação de filtros, mais de 20 registros, timestamp desatualizado,
FK da agenda, duas gravações simultâneas como principal, rollback durante desmarcação e BTR.
