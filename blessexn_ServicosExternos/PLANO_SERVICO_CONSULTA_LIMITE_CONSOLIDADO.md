# Plano do serviço de consulta do limite contratado consolidado

## Objetivo

Criar no componente `Blessexn_ServicosExternos` um novo serviço online para o BUX consultar o valor consolidado dos limites contratados dos produtos elegíveis ao seguro.

O serviço deve consultar e retornar separadamente:

- Cheque Especial;
- Crédito 1 Minuto;
- Cartão de Crédito;
- Banricompras;
- total consolidado dos quatro produtos.

## Local da implementação

O desenvolvimento será realizado no projeto `blessexn_ServicosExternos`, seguindo o padrão dos serviços de alteração e encerramento de limites.

Arquivos previstos:

| Artefato | Responsabilidade |
|---|---|
| `pgm/Blessexn_ConsultaLimiteContratadoConsolidado.cs` | Regra de negócio, consultas, consolidação e registro separado dos valores no log da Infra. |
| `pgm/Blessexn_ServicosExternosWebService.cs` | Exposição do novo `[WebMethod]`, desserialização da entrada, chamada da RN e retorno XML. |
| `Blessexn.csproj` | Inclusão do novo fonte no projeto. |
| `../blebtoxn/pgm/Blebtoxn_TOConsultaLimiteContratadoConsolidado.cs` | Contrato XML de entrada e saída do BUX no componente corporativo de TOs. |
| Testes do componente consumidor | Cenários unitários e de integração dos quatro produtos. |

Nome de trabalho sugerido:

- WebService: `ServicosExternosWebService`;
- arquivo ASMX: `Blessexn_ServicosExternosWebService.asmx`;
- WebMethod: `ConsultarLimiteContratadoConsolidado`;
- RN: `ConsultaLimiteContratadoConsolidado`;
- método da RN: `Consultar`;
- TO: `TOConsultaLimiteContratadoConsolidado`.

Os nomes devem ser confirmados antes da publicação para evitar alteração posterior do WSDL.

## Contrato proposto

### Entrada

O critério informa que o serviço receberá somente:

- CPF;
- agência;
- conta.

Proposta inicial de campos XML:

| Campo | Tipo sugerido | Obrigatório | Observação |
|---|---:|---:|---|
| `cpf` | String | Sim | Preservar zeros à esquerda e validar 11 dígitos. |
| `agencia` | Int16 | Sim | Agência da conta corrente. |
| `conta` | String ou Int32 | Sim | O tipo e a composição precisam ser confirmados com o contrato do canal. |
| `grava_log_htt` | String | Não | Somente se o padrão operacional exigir. |

O CPF deve ser convertido internamente para os campos utilizados pelo BLE (`NUM_CLIENTE`, `NUM2_CLIENTE`, `NC_CLIENTE` e `TIPO_PESSOA`) sem exigir que o BUX conheça essa divisão.

Não será incluído na entrada nenhum campo de produto ou valor.

### Saída

Proposta inicial:

| Campo | Tipo | Regra |
|---|---:|---|
| `limite_cheque_especial` | Decimal | Limite contratado da concessão vigente ou zero. |
| `limite_credito_um_minuto` | Decimal | Limite contratado da concessão vigente ou zero. |
| `limite_cartao_credito` | Decimal | Limite contratado da concessão vigente ou zero. |
| `limite_banricompras` | Decimal | Valor retornado pelo canal de Contas Correntes ou zero quando não localizado. |
| `limite_total_consolidado` | Decimal | Soma dos quatro limites. |

O retorno continuará usando a estrutura padrão `Retorno<T>` da Infra e será convertido para `XmlDocument` pelo WebService.

## Fluxo proposto

1. O BUX chama `ConsultarLimiteContratadoConsolidado` com CPF, agência e conta.
2. O WebService desserializa o XML para o TO de consulta.
3. A RN valida os três campos obrigatórios.
4. A RN converte o CPF para a chave interna do cliente PF.
5. O BLE consulta a concessão vigente do cliente.
6. Quando houver concessão vigente, o BLE lista os produtos contratados ativos.
7. O BLE obtém os valores de:
   - produto `1`: Cheque Especial;
   - produto `2`: Crédito 1 Minuto;
   - produto `3`: Cartão de Crédito.
8. Produto ausente ou sem concessão vigente recebe valor zero.
9. O adaptador de Banricompras consulta o canal de Contas Correntes usando agência e conta.
10. Banricompras não localizado recebe valor zero.
11. Cada valor é registrado separadamente por `RotinasGenericas.GravaLogBle`.
12. A RN soma os quatro valores.
13. O WebService devolve ao BUX os valores individuais e o total consolidado.

## Consulta dos produtos BLE

A implementação deve reutilizar as RNs existentes, sem consultar diretamente as tabelas no WebService.

Padrão identificado no projeto:

1. montar um `TOLimiteNegociado` somente com a chave do cliente PF;
2. chamar `LimiteNegociadoGerenciar.ObterPropostaAtiva`;
3. validar a existência de `DTHR_NEGOCIACAO_LG` no retorno;
4. listar os produtos da proposta por meio da RN de limite negociado/produto negociado;
5. considerar somente produtos ativos/contratados da concessão vigente;
6. usar o campo de valor contratado confirmado para cada produto.

Antes da implementação definitiva, deve ser confirmado se o valor correto para os três produtos é `VLR_CONTRATADO` ou `LIMITE_CONTRATADO`. Os dois campos existem no contrato atual e possuem usos diferentes no legado.

## Consulta de Banricompras

A integração será encapsulada em um método próprio, evitando misturar a chamada do canal com a consulta das concessões BLE.

Contrato recebido:

| Informação | Valor |
|---|---|
| Sistema | `BDY` |
| Produto | Conta Corrente Metamodelo |
| Mnemônico | `5DY1` |
| WebService | `Bvpsccxn_LimiteBanricomprasWebService.asmx` |
| Método documentado inicialmente | `Obter` |
| Parâmetro | `xmlLimiteBanricomprasFiltro` |
| Codificação declarada | `iso-8859-1` |

Entrada documentada do método `Obter`:

```xml
<?xml version="1.0" encoding="iso-8859-1"?>
<xml>
  <status codigoretorno="00" codigomensagem="" mensagem="" />
  <dados>
    <registrousuario cod_especie="xx"
                     cod_extracontabil="xx"
                     limite="xx" />
  </dados>
</xml>
```

Campos obrigatórios informados pelo contrato:

- `cod_especie`;
- `cod_extracontabil`;
- `limite`.

Retorno relevante:

```xml
<dados>
  <registrousuario limite="" />
</dados>
```

Contrato esperado do adaptador:

```text
Entrada: agência e conta
Saída: limite Banricompras encontrado e valor contratado
```

Regras:

- retorno de negócio indicando que não há Banricompras: valor zero;
- chamada bem-sucedida sem limite localizado: valor zero;
- indisponibilidade, timeout ou erro técnico do canal: retornar falha técnica, sem transformar silenciosamente o erro em zero;
- não utilizar o produto `2` de uma concessão BLE como substituto da consulta ao canal, pois o critério exige consulta direta a Contas Correntes.

### Padrão de chamada confirmado no código corporativo

Foi localizado um exemplo existente que deve ser reproduzido no novo serviço:

```csharp
String xmlFiltro = Conversor.Serializar<TOBvpLimiteBanricomprasFiltro>(filtro);
Dictionary<String, String> parametros = new Dictionary<String, String>();
parametros.Add("xmlLimiteBanricomprasFiltro", xmlFiltro);

Retorno<List<TOBvpFaixasLimiteBanricompras>> retorno =
    this.Infra.ChamarTransacaoExterna<List<TOBvpFaixasLimiteBanricompras>>(
        @"Bvpsccxn_LimiteBanricomprasWebService.asmx/ListarFaixasLimites",
        parametros);
```

Decisões confirmadas:

- endpoint usado pelo código: `Bvpsccxn_LimiteBanricomprasWebService.asmx/ListarFaixasLimites`;
- mecanismo disponível no componente: `Infra.ChamarTransacaoExterna<T>`;
- dicionário: `Dictionary<String, String>` com o filtro previamente serializado;
- chave do parâmetro: `xmlLimiteBanricomprasFiltro`;
- filtro: `TOBvpLimiteBanricomprasFiltro`;
- retorno: `Retorno<List<TOBvpFaixasLimiteBanricompras>>`;
- obrigatórios validados pelo exemplo: `CodEspecie` e `CodExtracontabil`;
- falhas externas devem ser convertidas para a mensagem corporativa correspondente;
- exceções devem ser tratadas e devolvidas pela Infra, sem `throw` para o consumidor.

### TO de retorno confirmado

Os contratos de Banricompras foram incorporados ao componente de TOs deste contexto:

- assembly: `Blebtoxn.dll`;
- namespace: `Bergs.Ble.Blebtoxn`;
- filtro: `Blebtoxn_TOBvpLimiteBanricomprasFiltro.cs`;
- retorno: `Blebtoxn_TOBvpFaixasLimiteBanricompras.cs`.

Campos disponíveis:

| Propriedade | XML | Campo de origem | Finalidade |
|---|---|---|---|
| `Limite` | `limite` | `LIMITE_BANRICOMP` | Valor de Banricompras da faixa. |
| `LimiteContaInicial` | `limite_conta_inicial` | `LIM_CTA_INIC` | Início da faixa de conta. |
| `LimiteContaFinal` | `limite_conta_final` | `LIM_CTA_FIM` | Final da faixa de conta. |

A seleção prevista é localizar a faixa em que o número da conta esteja entre `LimiteContaInicial` e `LimiteContaFinal`, inclusive, e utilizar `Limite`. Essa regra precisa ser confirmada com o exemplo funcional ou com o código consumidor original antes da implementação definitiva.

O serviço utiliza a referência já existente a `Blebtoxn.dll`; não depende de `Blebt0xn.dll` para estes contratos.

O método `Obter` presente na documentação inicial não será usado sem nova evidência. O código corporativo encontrado utiliza `ListarFaixasLimites` e passa a ser a referência da implementação.

Ainda faltam estas regras para concluir a integração:

1. confirmação da regra que compara a conta com `LimiteContaInicial` e `LimiteContaFinal`;
2. validação integrada de `CodEspecie` e `CodExtracontabil` com o canal;
3. significado dos códigos de retorno relevantes.

## Registro separado dos valores

O requisito de armazenar o limite de cada produto será atendido pelo log corporativo da Infra. Não será criada tabela nem persistência DB2 para essa finalidade.

A RN deve instanciar `Blesrgxn.RotinasGenericas` e chamar `GravaLogBle` separadamente para cada valor:

| Ponto sugerido | Informação registrada |
|---:|---|
| `30` | `Produto=CHEQUE_ESPECIAL; ValorContratado=<valor>` |
| `40` | `Produto=CREDITO_UM_MINUTO; ValorContratado=<valor>` |
| `50` | `Produto=CARTAO_CREDITO; ValorContratado=<valor>` |
| `60` | `Produto=BANRICOMPRAS; ValorContratado=<valor>` |
| `70` | `Produto=TOTAL_CONSOLIDADO; ValorContratado=<valor>` |

Todos os registros devem usar:

- a mesma chave de log do serviço;
- o mesmo nome de rotina;
- a mesma correlação da requisição;
- valor decimal formatado de forma determinística;
- indicação da origem `BLE` ou `CONTAS_CORRENTES`;
- valor zero quando o produto não for encontrado;
- nenhuma exposição do CPF completo.

Modelo de mensagem:

```text
Correlacao=<id>; Origem=BLE; Produto=CHEQUE_ESPECIAL; ValorContratado=1000.00
```

A falha ao executar `GravaLogBle` deve seguir o padrão já adotado pelo componente e ser encaminhada ao tratamento da Infra. O serviço não deve escrever no console.

## Exposição no WebService

O método seguirá o mesmo padrão de Alteração e Encerramento:

1. atributo `[WebMethod()]`;
2. criação de correlação por chamada;
3. desserialização com `Conversor.DeserializarParaTO<T>`;
4. log das etapas sem expor o CPF completo;
5. instanciação da RN pela Infra;
6. execução de `Consultar`;
7. retorno com `this.Infra.Retornar(retorno)`;
8. exceções encaminhadas para `this.Infra.TratarExcecao(ex)`.

O WebService será apenas uma camada de transporte. Consulta, consolidação, integração e gravação dos logs permanecerão na RN.

## Regras de consolidação

```text
TOTAL = CHEQUE_ESPECIAL
      + CREDITO_UM_MINUTO
      + CARTAO_CREDITO
      + BANRICOMPRAS
```

- produto BLE não encontrado: zero;
- concessão BLE vigente não encontrada: os três produtos BLE recebem zero;
- Banricompras não encontrado: zero;
- nenhum limite encontrado: total zero;
- valores negativos não devem ser consolidados sem uma regra funcional explícita;
- a soma deve usar `Decimal`, sem conversão para ponto flutuante.

## Logs e segurança

- não registrar o CPF completo;
- usar uma correlação por requisição;
- registrar a etapa e a origem da falha;
- registrar cada produto em uma chamada separada de `GravaLogBle`;
- registrar o total consolidado em outra chamada de `GravaLogBle`;
- não registrar XML completo se ele contiver CPF sem mascaramento;
- diferenciar produto inexistente de falha técnica;
- não escrever no console;
- manter o tratamento de exceção pela Infra.

## Cenários mínimos de teste

1. entrada sem CPF;
2. entrada sem agência;
3. entrada sem conta;
4. CPF inválido;
5. cliente sem concessão vigente e sem Banricompras;
6. somente Cheque Especial;
7. somente Crédito 1 Minuto;
8. somente Cartão de Crédito;
9. somente Banricompras;
10. quatro produtos com valores positivos;
11. concessão vigente sem um ou mais produtos;
12. Banricompras não localizado;
13. canal de Contas Correntes indisponível;
14. erro ao consultar o BLE;
15. erro ao gravar um dos valores no log da Infra;
16. total consolidado igual a zero;
17. repetição da mesma consulta conforme a regra de idempotência;
18. validação do XML e do WSDL consumidos pelo BUX.

## Informações necessárias para concluir o código

1. confirmação da regra que seleciona a faixa pela conta;
2. validação integrada de `CodEspecie` e `CodExtracontabil` com o canal;
3. tipos de retorno e códigos de negócio do serviço de Banricompras;
4. definição da conta de entrada: conta completa ou espécie e número separados;
5. confirmação do campo de valor: `VLR_CONTRATADO` ou `LIMITE_CONTRATADO`;
6. definição do TO e do XML aprovados para o BUX;
7. regra para valores negativos;
8. regra de timeout e disponibilidade parcial do canal;
9. confirmação da chave, nome da rotina e pontos de log usados em produção.

## Estado atual

O método público, a RN, o contrato XML, os contratos locais de Banricompras e os testes isolados foram incluídos. Os valores dos quatro produtos e o total são registrados em chamadas separadas de `GravaLogBle`. A publicação ainda depende da validação integrada com o canal de Contas Correntes no ambiente corporativo.
