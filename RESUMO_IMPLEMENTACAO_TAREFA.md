# Resumo da Implementacao da Tarefa

Este documento relaciona cada item da `tarefa.txt` com o ponto onde ele foi implementado no codigo, incluindo arquivo, classe e linha de referencia.

## Escopo principal

### 1. Criar servico de mensagens para cadastrar as mensagens do sistema

#### 1.1. Solicitar criacao de nova tabela `BLE.MENSAGEM`
- Status: feito fora do codigo.
- Observacao: a tabela foi criada no banco e a camada Q foi preparada para usar `BLE.MENSAGEM`.
- Referencia no codigo: [Bleqsmxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleqsmxn_Mensagem/pgm/Bleqsmxn_Mensagem.cs:13)
- Classe: `Bergs.Ble.Bleqsmxn.Mensagem`
- Implementacao relacionada: construtor aponta para `base("BLE.MENSAGEM")`.

### 2. Criar servico de encerramento do limite de cartao

#### 2.1. Verificar se tem limite de cartao ativo para o cliente
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:41)
- Classe: `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
- Implementacao: chamada de `LimiteNegociadoGerenciar.ObterPropostaAtiva(...)`.

#### 2.2. Se nao encontrar limite/cartao ativo, devolver mensagem 691
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:44)
- Classe: `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
- Implementacao: retorno de sucesso com `new Bergs.Ble.Blesmsxn.pgm.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado))`.
- Formatacao do CPF: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:235)

#### 2.3. Se encontrar, encerrar o limite de cartao com codigo 108 e sem chamar BSS
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:70)
- Classe: `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
- Implementacao: preparacao e alteracao do produto com `CodEncerramento = 108`.
- Preparacao do produto: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:189)

#### 3.4. Verificar se ainda existem limites ativos
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:79)
- Classe: `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
- Implementacao: nova chamada de `ProdutoLimNegoc.Listar(...)` apos o encerramento.

#### 1.4.1. Encerrar a concessao de limites
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:89)
- Classe: `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
- Implementacao: se nao houver mais produtos ativos, chama `LimiteNegociado.Alterar(...)`.
- Preparacao da concessao: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:204)

## Definicao detalhada - Mensagens

### Mensagens.1. Criar servicos Q e S para obtencao das mensagens
- Status: feito.
- Q: [Bleqsmxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleqsmxn_Mensagem/pgm/Bleqsmxn_Mensagem.cs:10)
- Classe Q: `Bergs.Ble.Bleqsmxn.Mensagem`
- S: [Blesmsxn_Mensagens.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagens.cs:16)
- Classe S: `Bergs.Ble.Blesmsxn.Mensagens`

### Mensagens.2. Usar gerador e inclusao de codigo BTR
- Status: feito.
- Referencia Q: [Bleqsmxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleqsmxn_Mensagem/pgm/Bleqsmxn_Mensagem.cs:10)
- Classe: `Bergs.Ble.Bleqsmxn.Mensagem`
- Implementacao: uso de `AplicacaoDadosGenerica<TOMensagem, TOMensagem>`, padrao de gerador.

### Mensagens.3. Usar MS para Q: `Bleqmsxn` com classe `Mensagens`
- Status: atendido com ajuste de nome.
- Referencia: [Bleqsmxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleqsmxn_Mensagem/pgm/Bleqsmxn_Mensagem.cs:10)
- Classe implementada: `Mensagem` no namespace `Bergs.Ble.Bleqsmxn`
- Observacao: a implementacao foi feita na classe singular `Mensagem`, nao em `Mensagens`.

### Mensagens.4. Para S ja existe um MS: `Blesmxxn`
- Status: feito.

#### 4.1. Criar uma classe nova `Mensagens` herdando de aplicacao de regra de negocio
- Status: feito.
- Referencia: [Blesmsxn_Mensagens.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagens.cs:16)
- Classe: `Bergs.Ble.Blesmsxn.Mensagens`

#### 4.2. Criar metodo `ObterMensagem` que retorne `Retorno<String>`
- Status: feito.
- Referencia: [Blesmsxn_Mensagens.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagens.cs:23)
- Classe: `Bergs.Ble.Blesmsxn.Mensagens`

#### 4.2.1. Chamar `Obter` da camada Q e retornar `DESCR_MENSAGEM`
- Status: feito.
- Referencia: [Blesmsxn_Mensagens.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagens.cs:30)
- Classe: `Bergs.Ble.Blesmsxn.Mensagens`

#### 4.3. Aproveitar a classe `Mensagem`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:13)
- Classe: `Bergs.Ble.Blesmsxn.pgm.Mensagem`

#### 4.3.1. Fazer herdar de `Pwx.Pwxoiexn.Mensagens.Mensagem`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:13)

#### 4.3.2. Criar overrides `Identificador`, `ParaOperador` e `ParaUsuario`
- Status: feito.
- Referencias:
- `Identificador`: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:28)
- `ParaUsuario`: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:44)
- `ParaOperador`: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:55)

#### 4.3.3. Criar metodo privado `RetornarMensagem(...)`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:109)

#### 4.3.3.1. Chamar `ObterMensagem` da classe `Mensagens`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:111)

#### 4.3.3.2. Se nao encontrar, usar `Mensagem nao definida`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:131)

#### 4.3.3.3. Substituir parametros e setar identificador/descricao
- Status: feito.
- Referencia substituicao: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:121)
- Referencia identificador: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:113)

#### 4.3.4. Criar construtor `Mensagem(Infra infra, Int16 codMensagem, params String[] msgParametro)`
- Status: feito.
- Referencia: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:69)

## Definicao detalhada - Servico de Encerramento Limite Cartao

### Servico.1. Criar classe `Blessexn_EncerramentoDeLimitesCartaoMixPF` e metodo `EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal`
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:19)
- Metodo: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:27)

### Servico.2. Obrigar CPF e codigo do operador; setar tipo pessoa fisica
- Status: feito.
- Validacao de entrada: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:114)
- Montagem da consulta com `TiposPessoa.Fisica`: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:141)

### Servico.3. Verificar proposta ativa com `ObterPropostaAtiva`
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:41)

### Servico.4. Se nao retornou OK ou `Contratado != "S"`, retornar sucesso com codigo 691
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:44)

### Servico.5. Se retornou OK e `Contratado == "S"`
- Status: feito.

#### 5.1. Buscar produto ativo via `ProdutoLimNegoc.Listar`
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:54)

#### 5.2. Se existir produto ativo, alterar produto
- Status: feito.
- Referencia alteracao: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:73)
- Preparacao dos campos: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:189)

#### 5.2.1. Popular `CodProdCred = 3`, `TipoProdCred = "R"`, `CodEncerramento = 108`, operador e data
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:191)

#### 5.2.2. Listar novamente os produtos ativos
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:79)

#### 5.2.3. Se quantidade == 0, encerrar concessao
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:89)

#### 5.2.4.1. Chamar `LimiteNegociado.Alterar`
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:94)

#### 5.3. Senao, retornar sucesso com codigo 938
- Status: feito.
- Referencia: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:61)
- Fallback da mensagem 938: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:251)

## Classes envolvidas

- `Bergs.Ble.Bleqsmxn.Mensagem`
  - Arquivo: [Bleqsmxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleqsmxn_Mensagem/pgm/Bleqsmxn_Mensagem.cs:10)
- `Bergs.Ble.Blesmsxn.Mensagens`
  - Arquivo: [Blesmsxn_Mensagens.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagens.cs:16)
- `Bergs.Ble.Blesmsxn.pgm.Mensagem`
  - Arquivo: [Blesmsxn_Mensagem.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blesmsxn_mensagens/pgm/Blesmsxn_Mensagem.cs:13)
- `Bergs.Ble.Blessexn.EncerramentoDeLimitesCartaoMixPF`
  - Arquivo: [Blessexn_EncerramentoDeLimitesCartaoMixPF.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs:19)

## Observacoes

- A camada Q existe e esta implementada por heranca em `AplicacaoDadosGenerica`, por isso a classe pode parecer vazia.
- O item `1.1` foi atendido fora do codigo, no banco.
- A mensagem `691` e a `938` dependem do cadastro em `BLE.MENSAGEM` para retorno dinamico completo; quando nao houver cadastro, existe fallback local no fluxo.
