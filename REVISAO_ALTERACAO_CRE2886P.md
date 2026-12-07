# Alteração de limite de cartão — CRE2886P

## Escopo desta entrega

Revisão e implementação dos itens 1 a 14 da história enviada em 10/09/2026. O item 15 está em outra branch e não foi implementado nem chamado. O serviço de encerramento que já funcionou no ambiente foi preservado nesta entrega.

## Comparação com o código anterior

| Item | Situação encontrada | Implementação atual |
| --- | --- | --- |
| 1–2: serviço e entrada | Método existente; referência de comunicação sem namespace explícito; valores recebidos apenas no formato legado | Comunicação explicitamente Blesexxn; aceita CodCliente ou NumCliente/NcCliente consistentes; pessoa física; conta mãe fixa 32100081; uma data para nova proposta/processo; operador de encerramento usa CodOperadorEnc ou CodOperador da entrada |
| 3–5: proposta e cartão ativos | Consulta separada da proposta e ListarContratados; validade conferia somente data | Confere Contratado=S e data; mantém retorno 691 nos casos previstos pela história; cartão precisa ter código 3 e situação C |
| 6: BYA opcional | Contagem, inclusão, produto/campos já implementados; retorno BYA podia sobrescrever perfil/risco da entrada; campos obrigatórios podiam ser omitidos pela reflexão | Contagem antes de buscar nome; dados da entrada preservados; retorno nulo de processo e ausência de campo obrigatório geram falha; conta mãe fixa no tradutor |
| 7: Mix | Componente ausente ou consulta com falha podiam retornar lista vazia | Falha explícita; TOListarProdMix obrigatório; mapeamento prioriza CodTpPerfilMix/ClassifRiscoMix quando disponíveis |
| 8: produtos clonados | Fallback silencioso para taxa antiga; amortização priorizava produto antigo; valor do cartão sobrescrevia três campos | Consulta de taxa deve funcionar, inclusive taxa zero válida; usa amortização do primeiro Mix; ajusta VlrNegociado e LimiteContratado conforme descrito abaixo; clones preservam originais; produto usa TipoPessoa="F" e IndValidaSaldo="N" |
| 9: novo limite calculado | Obter, clonar e Incluir existentes | Mantidos; conversões dinâmicas agora rejeitam campos obrigatórios incompatíveis |
| 10: nova proposta | Clonagem e inclusões existentes; limpeza usava wrapper padrão | Quatro campos opcionais explicitamente nulos; NumUnicoCredito conforme concatenação da história; dados recebidos preservados |
| 11: divisões | Ignorava a etapa se não encontrasse Blesdlxn | Componente ausente interrompe o fluxo; listar/clonar/incluir mantidos |
| 12: produtos | Inclusão da lista existente | Mantida, usando os clones corrigidos do item 8 |
| 13: encerrar anterior | Ausente | Novo: altera cada produto e depois a proposta anterior, com código 108, operador, data e UltAtualizacao original |
| 14.1–14.3: ativação | Ausente | Novo: Obter proposta nova e Alterar situação 2; para cada produto P, Obter e Alterar para C com UltAtualizacao recém-consultada |
| 14.4: BSS | Ausente | Novo: chamada BssAlteraLimiteAutomatico, CPF de 11 dígitos, crédito da proposta anterior, NovoLimite=0, canal M, calculadora=false, demanda específica 27 |
| 15: finalizar processo BYA | Fora desta entrega | Não implementado nem chamado |

## Decisões de compatibilidade e pontos funcionais

- O fonte local de `ListarContratados` faz `toLimiteNegociado = retPropostaAtiva.Dados` sem `ref`: isso não substitui a referência do chamador. Por esse motivo foi mantida a consulta explícita a `ObterPropostaAtiva` para obter os dados da proposta, ao contrário da observação da história que presume atualização do TO passado. Essa diferença deve ser reconferida na versão da branch CRE2886P.
- `CodCliente` aceita CPF numérico de até 11 dígitos ou 14 com prefixo 000. Se também forem enviados NumCliente/NcCliente, eles devem ser consistentes. O contrato legado com esses dois campos continua aceito.
- O valor novo usa `VlrNegociado` quando o TO do ambiente expõe esse campo preenchido; caso contrário, usa `LimGlobalNegoc`, como o código legado. O fonte local de TOLimiteNegociado não contém todos os campos das DLLs reais, portanto a presença desse campo é verificada por reflexão.
- O item 8.3.2 traz uma dúvida entre parênteses, mas instrui usar o limite da proposta: foi aplicado `LimiteContratado` da proposta ativa ao novo cartão. `VlrContratado` permanece clonado. Essa escolha precisa de validação funcional, assim como os códigos de campos BYA que a história marca com interrogação.
- `CodOperadorEnc` é usado quando informado. Se ausente, recebe `CodOperador`, que é obrigatório no item 2. Os identificadores de operador continuam sendo validados antes das alterações.
- EspContaCorr/CtaContaCorr e AgenciaOperador continuam obrigatórios no contrato local, pois a inclusão da nova proposta os utiliza. A história pergunta sobre os dois primeiros, mas também manda copiá-los no item 10. Não foram removidos sem definição funcional.
- O tradutor existente foi mantido em `Blessexn`, onde está o seu projeto nesta workspace. A história o nomeia em `Blesexxn`, cujo projeto/fonte não está disponível aqui. Não foi criado um projeto fictício nem movida uma classe para uma DLL inexistente. Ao integrar a outra branch, alinhar esse componente/contrato do tradutor com Blesexxn. A comunicação já aponta explicitamente para Blesexxn.
- Conforme os critérios, CodProcesso do processo é 12 e CodProcesso dos campos BYA é 10. Essa diferença foi preservada e deve ser confirmada na homologação.
- A ausência/falha de proposta/lista continua retornando 691 conforme o item 4. Essa regra pode esconder erro técnico retornado como falha comum; exceções do framework continuam tratadas pelo catch.
- Apesar do nome `SemAtualizacaoNoCanal`, o item 14.4 exige BSS: a chamada está implementada e não depende de habilitar o BYA. Não existe chamada ao método FinalizarProcesso (item 15).

## Arquivos de implementação

- `blessexn_ServicosExternos/pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF.cs`: fluxo até 14, correções de entrada/Mix/taxas/clonagem e reflexão.
- `blessexn_ServicosExternos/pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF_Ativacao.cs`: segunda parte da mesma classe (`partial`), itens 13 e 14. Deve ser incluída no projeto do ambiente junto à classe principal.
- `blessexn_ServicosExternos/pgm/Blessexn_TradutorBya.cs`: conta mãe e campos BYA.
- `blessexn_ServicosExternos/Blessexn.csproj`: inclusão do novo arquivo, referência Blesplxn e System.Core.

## Verificação realizada

Comando local, sem pacotes externos:

```powershell
dotnet run --project verificacao-alteracao/Verificacao.csproj --configfile verificacao-alteracao/NuGet.Config
```

Passaram os sete grupos de verificações:

1. Sintaxe C# 7.3 de todos os fontes alterados e execução dos helpers reais de conversão/reflexão: número para wrapper, pessoa F, campo ausente e seleção de sobrecarga.
2. Cálculo e clonagem reais com consulta de taxa simulada: novo valor do cartão, limite da proposta, amortização Mix, preservação dos originais, estados P/N e compatibilidade do valor legado.
3. Item 13 com RNs simuladas: produtos antes da proposta, chaves antigas, operador, código 108, pessoa F e versões preservadas.
4. Falha no produto interrompe encerramento; ausência de versão não permite alterar.
5. Item 14 com RNs simuladas: Obter antes de Alterar, versão do banco em cada atualização e ativação somente dos produtos P.
6. Falha/ausência de versão na consulta de ativação interrompe o fluxo.
7. BSS com comunicação simulada: CPF, crédito anterior, valores dos campos, chamada mesmo sem BYA, dependência fornecida e falhas propagadas.

Esses testes compilam o arquivo real de ativação e extraem métodos reais de cálculo/conversão. Os tipos de domínio, a infraestrutura e as dependências remotas são simulados. Eles não compilam o Blessexn completo contra as DLLs bancárias nem executam transações DB2/BYA/BSS.

## Validação ainda necessária no banco

- Compilar o projeto com Blebtoxn/Blesexxn/Blespcxn/Blesl1xn/Blesdlxn e PWX reais. Os fontes dessas integrações não estão completos nesta workspace; a reflexão agora acusa incompatibilidade em vez de ignorar campos.
- Validar assinaturas/campos reais de `TOListarProdMix`, `TOBtpCalculoDados`, retorno de taxas e `TOBssLimiteCartao`. Os aliases de taxa herdados do código devem corresponder ao retorno do ambiente.
- Executar ponta a ponta com e sem BYA, processo já em andamento, sem proposta, sem cartão, vários produtos e falha de cada dependência. Conferir registros antigos encerrados e novos ativos.
- As operações locais permanecem em um único EscopoTransacional, com commit somente após BSS OK. Não está comprovado que BSS/BYA participam da mesma transação distribuída. Confirmar atomicidade, reexecução e tratamento de falha de commit após resposta externa antes da liberação.
- O processo BYA fica sem a finalização/histórico do item 15 até a integração posterior explicitamente solicitada pelo usuário.
