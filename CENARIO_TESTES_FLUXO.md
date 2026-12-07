# Cenario de Testes do Fluxo

Este arquivo resume os cenarios de teste sugeridos para validar o que foi desenvolvido em mensagens dinamicas e encerramento de limites.

## Projeto de testes criado

- Projeto: `bleu01xn_tests`
- Arquivo do projeto: [Bleu01xn.csproj](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleu01xn_tests/Bleu01xn.csproj:1)
- Testes de mensagens: [Bleu01xn_MensagensTests.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleu01xn_tests/pgm/Bleu01xn_MensagensTests.cs:1)
- Testes de encerramento: [Bleu01xn_EncerramentoDeLimitesCartaoMixPFTests.cs](C:/Users/felipe.alves/Documents/GitHub/classe-de-mensagens/bleu01xn_tests/pgm/Bleu01xn_EncerramentoDeLimitesCartaoMixPFTests.cs:1)

## Cenarios de mensagens

### 1. Mensagem existente na `BLE.MENSAGEM`
- Metodo: `Mensagens.ObterMensagem`
- Resultado esperado:
  - retorno `OK`
  - descricao preenchida

### 2. Mensagem inexistente
- Metodo: `Mensagens.ObterMensagem`
- Resultado esperado:
  - retorno `OK`
  - `Dados = String.Empty`

### 3. Wrapper `pgm.Mensagem`
- Metodo: construtor `Mensagem(Infra, Int16, params String[])`
- Resultado esperado:
  - `Identificador` preenchido
  - `ParaOperador` preenchido
  - `ParaUsuario` igual a `ParaOperador`

## Cenarios de encerramento de limites

### 1. Validacao de obrigatoriedade
- Entrada sem `NumCliente`, `NcCliente` ou `CodOperadorEnc`
- Resultado esperado:
  - retorno `Falha`

### 2. Cliente sem proposta ativa
- Resultado esperado:
  - retorno `OK`
  - mensagem `691`

### 3. Cliente com proposta ativa e sem cartao ativo
- Resultado esperado:
  - retorno `OK`
  - mensagem `938`

### 4. Cliente com proposta ativa e cartao ativo
- Resultado esperado:
  - produto alterado para encerramento com:
    - `CodEncerramento = 108`
    - `SitProduto = "E"`
  - se nao restarem produtos ativos:
    - concessao encerrada

## Ajustes necessarios no ambiente real

- trocar os CPFs de exemplo pelos CPFs reais do seu banco de testes
- conferir se o framework de testes do ambiente possui:
  - `AbstractTester<T>`
  - `TOPhaServidorBuild`
  - `MAssert`
  - `NUnit.Framework`
- incluir o projeto `Bleu01xn` na sua solution de testes real
