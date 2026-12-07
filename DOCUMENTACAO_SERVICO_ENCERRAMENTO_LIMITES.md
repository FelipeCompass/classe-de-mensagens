# Servico BLE - Encerramento de Limites de Cartao

## Visao Geral

Este documento descreve o servico desenvolvido no componente `Blessexn` para encerramento do produto Cartao de Credito de uma concessao PF no BLE, sem atualizacao no canal/BSS.

O objetivo desta documentacao e permitir que outros sistemas do banco entendam o comportamento implementado e consigam realizar a integracao corretamente.

## Identificacao do Servico

- Componente: `Blessexn`
- Arquivo: `Blessexn_EncerramentoDeLimitesCartaoMixPF.cs`
- Classe: `EncerramentoDeLimitesCartaoMixPF`
- Metodo: `EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal`

Assinatura do metodo:

```csharp
public virtual Retorno<Int32> EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(TOLimiteNegociado toLimiteNegociado)
```

## Objetivo do Servico

Encerrar o produto Cartao de Credito de uma concessao ativa de cliente PF no BLE.

Se o cartao for o ultimo produto ativo da concessao, o servico tambem encerra a propria concessao.

O fluxo nao aciona atualizacao no canal/BSS.

## TO de Entrada

### Chamada pelo WebService

O WebMethod de encerramento foi adicionado ao fonte local e precisa ser compilado e publicado no ambiente de destino:

```text
Blessexn_ServicosExternosWebService.asmx/EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal
```

Recebe somente o parametro `xmlTOLimiteNegociado`. O XML de exemplo esta em [xml-exemplo-encerramento-limites.xml](xml-exemplo-encerramento-limites.xml); substituir cliente e operador pelos dados reais de teste.

O WebMethod desserializa a entrada, chama a RN de encerramento e preserva seu retorno, inclusive as mensagens 691 e 938. O chamador deve verificar `OK` antes de acessar `Dados`.

Nao usar `FinalizarProcesso` para essa operacao: ele pertence ao fluxo BCG/BYA. Nao enviar `xmlPaginacao` ao WebMethod de encerramento.

O servico recebe como entrada o TO:

- `TOLimiteNegociado`

## Campos Obrigatorios da Entrada

Os campos obrigatorios validados no servico sao:

- `NumCliente`
- `NcCliente`
- `CodOperadorEnc`

## Campos Tratados Internamente

Durante o processamento, o servico assume os seguintes valores:

- `Num2Cliente = 0`
- `TipoPessoa = Fisica`

## Identificacao do Cliente

Para integracao, a identificacao do cliente deve seguir o padrao do `TOLimiteNegociado`, utilizando:

- `NumCliente`
- `Num2Cliente`
- `NcCliente`

Observacao:

- `Num2Cliente` deve ser enviado como `0` para o cenario PF
- se houver em algum XML de exemplo um campo derivado como `cod_cliente_formatado`, ele deve ser tratado apenas como informativo, nao como identificador principal da chamada

## Comportamento do Servico

O processamento implementado segue as etapas abaixo:

1. Valida os campos obrigatorios da entrada.
2. Monta um TO de consulta para buscar a proposta ativa do cliente.
3. Consulta a proposta ativa no BLE por meio da RN `LimiteNegociadoGerenciar`.
4. Se nao existir proposta ativa valida, retorna sucesso com a mensagem `691`.
5. Se existir proposta ativa, consulta os produtos vinculados a essa proposta.
6. O servico procura especificamente o produto Cartao de Credito com:
   - `CodProdCred = 3`
   - `SitProduto = "C"`
7. Se nao existir produto cartao ativo, retorna sucesso com a mensagem `938`.
8. Se existir produto cartao ativo:
   - prepara o produto para encerramento
   - atualiza o produto no BLE
9. Depois disso, o servico consulta novamente os produtos ativos restantes da proposta.
10. Se nao houver mais produtos ativos, o servico tambem encerra a concessao.
11. Ao final, efetiva a transacao e retorna sucesso.

## Regras de Alteracao Aplicadas

Quando o produto cartao e encontrado para encerramento, o servico grava os seguintes valores:

- `TipoProdCred = "R"`
- `CodProdCred = 3`
- `CodEncerramento = 108`
- `CodOperadorEnc = valor recebido na entrada`
- `DtEncerramento = DateTime.Today`
- `SitProduto = "E"`

## Regra para Encerramento da Concessao

Se, apos o encerramento do cartao, nao restarem produtos ativos na concessao, a concessao tambem e encerrada com os seguintes dados:

- `CodOperadorEnc = valor recebido na entrada`
- `DtEncerramento = DateTime.Today`

## Mensagens de Retorno

As mensagens relevantes do fluxo sao:

- `691`
  - significado funcional: cliente sem proposta ativa valida
- `938`
  - significado funcional: proposta ativa encontrada, mas sem produto cartao ativo para encerramento

## Tipo de Retorno

O metodo retorna:

```csharp
Retorno<Int32>
```

### Retorno de Sucesso

- `Dados = 1`
- mensagem de operacao realizada

### Retorno de Falha

Em caso de erro de validacao, erro de consulta ou erro de atualizacao, o servico retorna falha com a mensagem correspondente do framework/RN chamada.

## Exemplo Conceitual de Entrada

Exemplo simplificado da estrutura esperada para identificacao do cliente e operador:

```xml
<registrousuario num_cliente="123456789" num2_cliente="0" nc_cliente="2" tipo_pessoa="F" cod_operador_enc="T11508" />
```

## Resumo para Integracao

Para consumir corretamente este servico, o sistema chamador deve:

1. Enviar um `TOLimiteNegociado` com `NumCliente`, `Num2Cliente`, `NcCliente` e `CodOperadorEnc`.
2. Considerar que o servico trata o fluxo como PF.
3. Tratar a mensagem `691` como cliente sem proposta ativa.
4. Tratar a mensagem `938` como cliente com proposta ativa, mas sem produto cartao ativo.
5. Considerar que, se o cartao for o ultimo produto ativo, a concessao inteira tambem sera encerrada.

## Arquivo de Implementacao

Referencia principal da implementacao:

- `blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs`
