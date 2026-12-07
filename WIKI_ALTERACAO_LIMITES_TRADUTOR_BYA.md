# Wiki — Alteração de limites de cartão PF e tradutor BYA

## Visão geral

A regra `AlteracaoDeLimitesCartaoMixPF.AlterarLimiteCartaoSemAtualizacaoNoCanal` cria uma nova proposta de limite de cartão para pessoa física a partir de uma proposta ativa. Ela replica e ajusta os produtos da proposta anterior, encerra os registros antigos com o código `108`, ativa a nova proposta e atualiza o limite global no BSS. Quando recebe, em conjunto, `Comunicacao` e `TradutorBya`, também abre, popula e finaliza um processo BYA.

O nome do método foi preservado, mas a implementação **chama o BSS** em `BssAlteraLimiteAutomatico`. Portanto, `SemAtualizacaoNoCanal` não significa ausência de integração externa neste fluxo.

| Identificação | Valor |
| --- | --- |
| Componente | `Blessexn` |
| Classe | `AlteracaoDeLimitesCartaoMixPF` |
| Método | `AlterarLimiteCartaoSemAtualizacaoNoCanal` |
| Entrada | `TOLimiteNegociado` |
| Saída | `Retorno<Int32>`; `Dados = 1` nos retornos de sucesso |
| Integração BYA | Opcional; exige `Comunicacao` e `TradutorBya` juntos |
| Integração BSS | Obrigatória após ativar a nova proposta, com ou sem BYA |

Assinatura:

```csharp
public virtual Retorno<Int32> AlterarLimiteCartaoSemAtualizacaoNoCanal(
    TOLimiteNegociado toLimiteNegociado,
    Bergs.Ble.Blesexxn.Comunicacao rnComunicacao = null,
    TradutorBya rnTradutorBya = null)
```

## Contrato de entrada e XML de chamada

O arquivo [xml-exemplo-alteracao-limites.xml](xml-exemplo-alteracao-limites.xml) contém um exemplo de entrada no formato serializado de `TOLimiteNegociado`, seguindo o envelope `<xml><status/><dados><registrousuario .../></dados></xml>` usado nos exemplos locais. Os valores são ilustrativos; substituir cliente, operador, conta e valores pela massa autorizada antes de usar a chamada.

Campos verificados pela regra antes de alterar dados:

| Grupo | Atributos XML |
| --- | --- |
| Cliente | `num_cliente`, `nc_cliente` |
| Limites | `limite_global_calc`, `lg_ct_sugerido`, `lim_global_negoc` (alternativa legada a `VlrNegociado`) |
| Perfil e risco | `classific_risco`, `cod_tp_perfil` |
| Conta e agência | `age_conta_corr`, `esp_conta_corr`, `cta_conta_corr`, `agencia_operador` |
| Origem e data | `dthr_calculo_lg`, `sigla_sistema_orig` |
| Operadores | `cod_operador`, `cod_operador_enc` |

A regra ajusta internamente `tipo_pessoa` para `F`, `num2_cliente` para `0` nas consultas e `cod_conta_mae` para `32100081`. Se `cod_operador_enc` estiver ausente, usa `cod_operador`; o XML fornece ambos explicitamente. O TO do ambiente pode expor `VlrNegociado`; no TO legado deste repositório o atributo disponível é `lim_global_negoc`.

**Como chamar:** em código, desserializar o XML para `TOLimiteNegociado` e invocar a regra de negócio. O fonte local de `Blessexn_ServicosExternosWebService` não expõe um WebMethod específico para `AlterarLimiteCartaoSemAtualizacaoNoCanal`. O arquivo XML é o payload do TO, não um envelope SOAP nem uma URL de serviço publicada.

## Fluxo desenvolvido

1. Valida a entrada e identifica o cliente PF. Busca a proposta ativa e os produtos contratados. A proposta precisa ter `Contratado = "S"` e data de negociação; o cartão precisa ter `CodProdCred = 3` e `SitProduto = "C"`.
2. Se a proposta, a lista ou o cartão ativo não atenderem a essas condições, retorna sucesso com a mensagem `691` e o CPF formatado. Não prossegue com a alteração.
3. Com BYA habilitado, consulta processos em andamento. Se já existir processo, retorna falha. Caso contrário, inclui o processo, consulta o registro incluído e envia os produtos e campos traduzidos.
4. Consulta o Mix e as taxas atuais. Clona os produtos contratados para a nova data de negociação. O novo cartão recebe o valor negociado da entrada e o limite contratado da proposta ativa; os demais dados são preservados e ajustados conforme o estado do produto.
5. Inclui o novo limite calculado, a nova proposta, as divisões e os produtos. Encerra os produtos e a proposta anteriores com `CodEncerramento = 108`, data e operador. Consulta as versões persistidas e ativa a nova proposta (`SitNegociacao = 2`) e os novos produtos pendentes (`SitProduto = "C"`).
6. Chama o BSS com `NovoLimite = 0`, número único de crédito da proposta anterior, canal `M` e demanda específica `27`. Se BYA estiver habilitado, finaliza o processo após o BSS. Efetiva a transação local somente após esses retornos serem OK.

Erros de validação, consultas obrigatórias, inclusão, atualização ou integração externa retornam falha e interrompem o fluxo. As gravações locais usam um `EscopoTransacional`; a participação de BYA e BSS na mesma transação distribuída não está demonstrada pelo código local.

## O que faz o `TradutorBya`

`TradutorBya` transforma TOs do BLE em objetos aceitos pelo processo BYA. Ele **monta os dados**, enquanto `Bergs.Ble.Blesexxn.Comunicacao` executa as consultas e inclusões no BYA. O tradutor não faz chamada remota por si só.

| Conversão | Resultado |
| --- | --- |
| `TOLimiteNegociado` para consulta | `TOClienteProcBya` com identificação do cliente PF e `Num2Cliente = 0` |
| `TOLimiteNegociado` para inclusão | `TOClienteProcBya` com `CodProcesso = 12`, data do novo processo, operador, agência, perfil, risco, conta mãe `32100081`, situação ativa e demais indicadores exigidos |
| `TOProdutoLimNegoc` para produto | `TOClienteProdBya` com código do produto, sequência, cliente, processo, atualização e status BYA: contratado quando `SitProduto = "C"`, pendente nos demais casos |
| `TOProdutoLimNegoc` para campos | Lista de `TOClienteCampoBya` para `BYA.CLIENTE_CAMPO`: código `10` para valor utilizado e `20` para limite; campos adicionais variam conforme o produto e os atributos preenchidos |

Somente produtos com código `1`, `2`, `3` ou `31` são enviados ao BYA pela regra. O tradutor emite os campos opcionais quando há conteúdo: por exemplo, `EctProduto` no produto `1`, dia de vencimento em `2` ou `31`, e dados BPV em `31`. Para o limite do campo `20`, usa `VlrLimite` quando esse atributo existe no TO do ambiente ou `VlrContratado` no TO legado; a ausência de ambos gera erro explícito.

Há uma diferença deliberada a validar com o contrato BYA: o processo recebe `CodProcesso = 12`, enquanto os registros de `CLIENTE_CAMPO` recebem `CodProcesso = 10`. O tradutor usa reflexão para alguns campos que variam entre versões dos TOs; campos obrigatórios incompatíveis geram erro, em vez de serem omitidos.

## Retorno e pontos de integração

O sucesso da alteração retorna `Retorno<Int32>` com `Dados = 1`. A mensagem de sucesso informa se o fluxo BYA foi executado. O consumidor deve consultar `OK` antes de usar `Dados`; `691` é um retorno de sucesso funcional para ausência de proposta ou cartão ativo.

Na homologação, conferir as assinaturas e campos reais dos TOs, as taxas e o Mix, os códigos de campos BYA, a execução do BSS e a finalização BYA. Também é necessário verificar o comportamento de reexecução quando uma integração externa responde OK e a transação local falha depois disso. O `TradutorBya` está no projeto `Blessexn` desta workspace; a definição de destino na branch de integração deve ser alinhada com `Blesexxn`.

## Referências no código

- [Regra de alteração](blessexn_ServicosExternos/pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF.cs)
- [Encerramento, ativação e BSS](blessexn_ServicosExternos/pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF_Ativacao.cs)
- [Tradutor BYA](blessexn_ServicosExternos/pgm/Blessexn_TradutorBya.cs)
- [Contrato XML do TO](blebtoxn/pgm/Blebtoxn_TOLimiteNegociado.cs)
- [Cenários de teste e gerador de XML](bleu01xn_tests/pgm/Bleu01xn_AlteracaoDeLimitesCartaoMixPFTests.cs)
