# Diagnóstico da integração de encerramento do cartão

## Normalização de TIPO_PESSOA — 10/09/2026

O log DB2 fornecido identificou `TIPO_PESSOA` como String de comprimento 6 para Size=1. O valor não estava no log, portanto a hipótese de texto `Fisica` não estava confirmada. O contrato local de TOLimiteNegociado e TOProdutoLimNegoc é CampoObrigatorio<string>, com DbType.String e tamanho 1: deve receber "F", não um char nem o nome do enum.

A RN de encerramento agora usa a constante `TipoPessoaFisicaBanco = "F"` nos cinco pontos de saída: consulta da proposta, consulta do cartão, consulta dos produtos restantes, alteração do produto e alteração da concessão. Foram removidas a atribuição de `TiposPessoa.Fisica` e as cópias de tipo do retorno para as consultas. Isso respeita o escopo exclusivo PF e evita uma conversão genérica pela primeira letra.

O novo marcador da RN é `BLE-LIMITES-PF-20260910-01`. Registra tipo de pessoa da entrada, da proposta e do produto retornados e dos TOs efetivamente enviados. Se o erro persistir, comparar os registros da RN com os parâmetros finais da camada Q; o erro 22001 isolado não prova que o parâmetro continua sendo TIPO_PESSOA. Compilação e execução PWX/DB2 ainda dependem do ambiente do banco. XML permanece com `tipo_pessoa="F"`.

## Revisão após o erro das 11:49

O novo stack continua em `ServicosExternosWebService.FinalizarProcesso`, linha 458. Não mostra entrada no novo WebMethod de encerramento. Isso confirma a rota executada; não confirma sozinho se há DLL antiga, configuração antiga de URL ou algum redirecionamento. Conferir o endereço efetivamente enviado por `ChamarTransacaoExterna` e a DLL carregada.

O novo XML não contém `cod_cliente`, nem `id_contrato_bcg`/`css_id`. Isso é válido para o encerramento, mas não para `FinalizarProcesso`. A revisão encontrou que, além da concatenação de `IdContratoBcg` já corrigida, o WebMethod lia `CodCliente.ToString()` antes da validação na RN. Portanto a hipótese anterior sobre um único campo não é conclusiva: precisamos da expressão correspondente no fonte/PDB publicado ou dos novos logs para identificar a conversão exata.

Correções adicionais locais:

- Validação explícita de `CodCliente` e `IdContratoBcg` (aceitando o fallback já existente de `CssId`) antes de suas leituras na rota BCG. Retorna erro com nome do campo e nome da rota.
- Logs nos dois WebMethods com marcador `BLE-LIMITES-20260909-02`, método, etapa, correlação, assembly e MVID do módulo carregado. O log de entrada lista apenas `FoiSetado`, sem converter wrappers nem copiar o CPF.
- Logs na RN de encerramento para consultas, alterações e commit, incluindo preenchimento de chaves e `UltAtualizacao`. As falhas retornadas pelas dependências ficam registradas, inclusive antes da conversão existente para mensagem 691.
- Exceção completa por `ex.ToString()`. O logger diagnóstico protege sua própria falha e usa `Trace` como alternativa; a disponibilidade/persistência dos logs ainda depende da infraestrutura do ambiente.

Como interpretar:

1. Procurar `BLE-LIMITES-20260909-02` no log `Blessexn_WS_DiagnosticoLimites`.
2. Conferir `Metodo`. Se for `FinalizarProcesso`, corrigir a URL/configuração do consumidor; não acrescentar contrato BCG ao XML de encerramento.
3. Comparar MVID da DLL carregada com o artefato publicado; ausência do marcador também pode significar falha/configuração de logging, não prova isoladamente DLL antiga.
4. Conferir `FoiSetado` após a desserialização. Campo presente no XML e `False` aqui indica problema de mapeamento/serialização ou versão do TO.
5. Se a rota for a de encerramento, consultar também `Blessexn_RN_EncerramentoCartao` e a etapa que falhou.

O XML salvo continua correto para a assinatura do encerramento; sua estrutura e os nomes dos atributos foram conferidos. Não houve execução do conversor PWX neste ambiente. Os novos logs não podem descobrir automaticamente o nome de um campo privado lido em uma DLL externa: nesses casos delimitam a etapa e preservam o stack e a mensagem da dependência.

Análise de 09/09/2026 dos fontes locais e das imagens do chamador e do stack. Atualização: o WebMethod proposto abaixo foi implementado localmente, a leitura de IdContratoBcg no log foi protegida e o gerador de XML agora informa o operador e verifica a desserialização dos campos obrigatórios. Ainda faltam compilação, testes no ambiente do banco e publicação. A alteração do chamador deve ser aplicada no projeto do consumidor, que não está neste repositório.

As seções de diagnóstico abaixo descrevem o estado encontrado antes dessas correções locais.

## Problema confirmado

O chamador utiliza `Blessexn_ServicosExternosWebService.asmx/FinalizarProcesso`. No fonte local, esse WebMethod chama `ServicosExternos.FinalizarProcesso`, que exige `CodCliente` e `IdContratoBcg` e chama `InterfaceBYA.BcgReativarProcessoPF`.

Esse caminho não chama `EncerramentoDeLimitesCartaoMixPF.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal`. A regra de encerramento existe e consta no projeto, mas não possui WebMethod correspondente no arquivo local.

Referências:
- `blessexn_ServicosExternos/pgm/Blessexn_ServicosExternosWebService.cs`, método `FinalizarProcesso`, linhas 398–458.
- `blessexn_ServicosExternos/pgm/Blessexn_ServicosExternos.cs`, método `FinalizarProcesso`, linha 901 em diante.
- `blessexn_ServicosExternos/pgm/Blessexn_EncerramentoDeLimitesCartaoMixPF.cs`, método de encerramento, linha 27.

## Exceção de campo opcional

O stack mostra `CampoOpcional<T>.get_Conteudo`, seguido de `op_Implicit`, dentro de `ServicosExternosWebService.FinalizarProcesso`. No fonte local, o log da linha 438 concatena diretamente `toLimiteNegociado.IdContratoBcg`, sem conferir preenchimento. O XML não contém `id_contrato_bcg` nem `css_id`; este último poderia preencher o primeiro no início do método.

Essa expressão é um forte candidato à exceção, mas a linha 458 local pertence ao `catch`: é necessário comparar fonte, DLL e PDB publicados para confirmar a linha exata. Não afirmar que o stack identifica sozinho o nome do campo.

Para o log, usar uma leitura protegida, por exemplo:

```csharp
String idContratoBcgLog = toLimiteNegociado.IdContratoBcg.FoiSetado
    ? toLimiteNegociado.IdContratoBcg.LerConteudoOuPadrao()
    : String.Empty;
```

Usar `idContratoBcgLog` na concatenação. A validação de obrigatoriedade continua necessária para a operação BCG. Essa proteção não transforma `FinalizarProcesso` em encerramento de cartão. Não preencher um contrato fictício para contornar o erro.

## Correção proposta para disponibilizar o encerramento

Adicionar um WebMethod específico à classe `ServicosExternosWebService`, mantendo o método BCG com sua finalidade atual:

```csharp
[WebMethod()]
public XmlDocument EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(
    String xmlTOLimiteNegociado)
{
    try
    {
        TOLimiteNegociado entrada =
            Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlTOLimiteNegociado);

        EncerramentoDeLimitesCartaoMixPF rn =
            this.Infra.InstanciarRN<EncerramentoDeLimitesCartaoMixPF>();

        Retorno<Int32> retorno =
            rn.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(entrada);

        return this.Infra.Retornar(retorno);
    }
    catch (Exception ex)
    {
        return this.Infra.TratarExcecao(ex);
    }
}
```

Depois da publicação, o endereço relativo proposto é:

```text
Blessexn_ServicosExternosWebService.asmx/EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal
```

No chamador mostrado nas imagens, usar apenas o parâmetro `xmlTOLimiteNegociado`:

```csharp
Dictionary<String, ITO> parametros = new Dictionary<String, ITO>();
parametros.Add("xmlTOLimiteNegociado", toBleLimiteNegociado);

Retorno<Int32> retorno =
    this.Infra.ChamarTransacaoExterna<TOBleLimiteNegociado, Int32>(
        "Blessexn_ServicosExternosWebService.asmx/EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal",
        parametros);

if (!retorno.OK)
{
    return this.Infra.RetornarFalha<Int32>(retorno.Mensagem);
}

// Ler/logar Dados somente depois da verificação de OK.
// Preservar as mensagens 691 e 938 recebidas do serviço.
return retorno;
```

Esse trecho é uma proposta baseada na API utilizada pelo próprio chamador; deve ser validado no projeto dele. Não enviar `xmlPaginacao`: a assinatura proposta recebe somente uma string e a regra faz as consultas internamente. Se o contrato do chamador exigir `Dados == 1`, verificar isso após `OK` e tratar resultado inesperado com falha apropriada.

## XML e campos a enviar

Arquivo: `xml-exemplo-encerramento-limites.xml`. Os dados são ilustrativos: substituir pelo cliente de teste e pela matrícula real do operador autorizado.

O conteúdo completo do XML é o valor de `xmlTOLimiteNegociado`. Com `ChamarTransacaoExterna`, manter o padrão de passar o TO no dicionário e deixar a infraestrutura serializar. O arquivo não é um envelope SOAP nem uma URL completa do ambiente.

| Campo | Uso |
| --- | --- |
| `num_cliente` | Obrigatório na regra: nove primeiros dígitos do CPF. Zeros iniciais podem aparecer no XML; o TO BLE é numérico. |
| `nc_cliente` | Obrigatório na regra: dois últimos dígitos do CPF. |
| `cod_operador_enc` | Obrigatório na regra: matrícula real do operador do encerramento. |
| `num2_cliente` | Enviar `0`; a regra também define zero nas consultas. |
| `tipo_pessoa` | Enviar `F`; a consulta da proposta é definida como pessoa física. |
| `grava_log_htt` | Opcional para a regra de encerramento; exemplo usa `NAO`. O serviço local não propaga esse campo ao novo TO de consulta. |

`cod_cliente` não é utilizado pela regra de encerramento e foi omitido do exemplo. O atributo da imagem está presente para a chamada antiga, mas não substitui `num_cliente` e `nc_cliente`. Não são necessários conta BIB, dados de cartão, `id_contrato_bcg`, `css_id`, `dthr_negociacao_lg`, `ult_atualizacao`, código ou data de encerramento. Chaves e controle de concorrência devem vir das consultas; o serviço define código 108, data e operador.

## Revisão da regra interna

1. Valida `NumCliente`, `NcCliente` e `CodOperadorEnc` com `FoiSetado`. Para operador, vale reforçar a validação de string vazia/espaços, pois preenchimento do wrapper não comprova conteúdo útil.
2. Monta TO de consulta com cliente, NC, Num2Cliente zero e pessoa física.
3. Consulta `ObterPropostaAtiva`. Atualmente converte qualquer `!OK` em sucesso com 691, conforme o escopo original. Isso mascara erros técnicos: recomenda-se distinguir falha de consulta de ausência de proposta, ajustando também o critério de aceite. A verificação atual de existência usa apenas `DthrNegociacaoLg.FoiSetado`, sem conferir `Contratado`, apesar do contrato da RN orientar essa conferência.
4. Lista cartão ativo (`CodProdCred = 3`, `SitProduto = C`). Retorna 938 quando a lista está vazia.
5. Altera o primeiro produto retornado com tipo R, código 108, situação E, data e operador. Confirmar no ambiente a premissa de unicidade do cartão rotativo; o filtro atual não informa `TipoProdCred`, mas a alteração sobrescreve esse campo com R.
6. Lista os produtos ativos restantes e encerra a concessão apenas se não houver nenhum. As alterações exigem `UltAtualizacao`, que é preservado nos TOs consultados. Não substituí-lo por uma data arbitrária enviada no XML.
7. Efetiva a transação somente após concluir as operações. Não há chamada BSS nessa classe. Falhas de listagem e alteração são propagadas.

Esses pontos de revisão não são evidência de que causaram a exceção reportada: o stack apresentado está em outro WebMethod.

## Testes e limitações

- O gerador `GerarXmlExemplo_EncerramentoDeLimites` não atribui `CodOperadorEnc`; corrigir esse exemplo. O XML da imagem já contém o campo e, portanto, essa omissão não explica o erro dele.
- Os testes de negócio existentes utilizam CPFs de exemplo com TODO para preparar massa de banco. Não demonstram que a integração publicada funciona.
- As dependências do framework PWX e seu gerador (`C:\soft\pwx\bin`) não estão disponíveis neste ambiente. O projeto referencia DLLs externas; a versão publicada pode divergir dos fontes locais. Não foi possível executar o fluxo nem confirmar o serializador PWX.
- Antes de publicar, validar o novo WebMethod com o XML de exemplo adaptado à massa: entrada inválida, ausência de proposta (691), proposta sem cartão ativo (938), encerramento com outros produtos ativos, encerramento do último produto e falha com rollback. Confirmar os registros de banco e a preservação de 691/938 no chamador.
- Conferir no serviço publicado a existência do novo método e o nome exato do parâmetro. O XML isoladamente não corrige a rota atual.
