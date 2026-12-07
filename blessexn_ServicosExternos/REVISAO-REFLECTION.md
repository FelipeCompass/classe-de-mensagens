# Revisao de reflection — 15/10/2026

Status: parcial. A regra EMM0228 ainda possui pontos pendentes; esta revisao nao representa aprovacao da Infra.

## Ajustes realizados

Em `pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF.cs`:

- Atribuicao direta `toNovoProduto.IndValidaSaldo = SimNao.Nao`, conforme o tipo `CampoOpcional<SimNao>` declarado em TOProdutoLimNegoc.
- Leitura direta de `CodCliente`, preservando FoiSetado e a validacao do CPF. Esse campo ja e acessado diretamente por ServicosExternos e ServicosExternosWebService.
- Remocao de LimparCampoOpcional, helper privado sem chamadas no projeto.
- Chamadas diretas a Comunicacao.ByaClienteProdutoIncluir e ByaClienteCampoIncluir, com retorno inferido por var e acesso direto a OK/Mensagem. Removido ExecutarByaInclusaoDinamica. Preservados o retorno de sucesso 1 e a propagacao das falhas, com tratamento de retorno nulo.

Em `pgm/Blessexn_AlteracaoDeLimitesCartaoMixPF_Ativacao.cs`:

- Criacao direta de TOBssLimiteCartao e atribuicao de seus campos, seguida da chamada direta a BssAlteraLimiteAutomatico. Nenhum helper de reflection e usado neste arquivo agora.
- O nome do metodo e o TO foram confirmados pelos prints. Os tipos das propriedades do TO BSS ainda precisam de validacao com a DLL corporativa; a verificacao local usa simulacoes.

## Inventario dos pontos restantes

Atualizacao de 21/10/2026: o usuario forneceu TOBssLimiteCartao, Blebtoxn_Enums e TOClienteProcBya (revisao 15184). O canal BSS usa EnumCodCanalDemanda.Mobile. Em TradutorBya, IndClienteBle, IndProcesso e TipoCalcLimite passaram a receber diretamente SimNao.Sim, AcoesProcesso.AceitaCancelar e (short)0. Foram removidos os helpers AtribuirPropriedadeObrigatoria e ConverterValorParaTipoDaPropriedade desse tradutor. A leitura dos campos adicionais do produto ainda depende da versao atual de TOProdutoLimNegoc.

| Arquivo | Uso encontrado | Informacao necessaria para substituir |
| --- | --- | --- |
| AlteracaoDeLimitesCartaoMixPF | ClonarTo ainda copia outros TOs por reflection | Declaracoes completas dos TOs LimiteCalculado e DivisaoLimNegoc, incluindo propriedades herdadas e extensoes da DLL utilizada. TOLimiteNegociado agora possui copia direta das 90 propriedades declaradas no contrato enviado |
| AlteracaoDeLimitesCartaoMixPF | Leitura opcional de VlrNegociado removida | Contrato recebido confirma ausencia desse campo em TOLimiteNegociado. Validacao e leitura usam LimGlobalNegoc diretamente |
| AlteracaoDeLimitesCartaoMixPF | Instanciacao de RN/TO e chamadas por nome | Assinaturas de Blespcxn.ProdCredito.BtpTaxasProdutos/ListarProdMix_MM4; Blesl1xn.LimiteCalculado.Obter/Incluir; Blesdlxn.DivisaoLimNegoc.Listar/Incluir; Blesrgxn.RotinasGenericas.NomeCliente; Blesmpxn.Rotinas.BmiClienteEspecial |
| AlteracaoDeLimitesCartaoMixPF | Finalizacao BYA por nome | FinalizarProcesso nao aparece na lista de Comunicacao enviada pelo usuario. Confirmar a operacao correta antes de substituir essa chamada |
| TradutorBya | Substituida a leitura dinamica por propriedades diretas, usando o arquivo enviado como base | Sem reflection no fonte. Compilacao corporativa pendente: TOProdutoLimNegoc precisa expor SitOrigemC1m, AgeContaBpv, EspContaBpv, CtaContaBpv, ExistePmtBpv e VlrLimite, com FoiSetado/LerConteudoOuPadrao. A versao local nao expoe esses campos. Testes com TOs simulados compararam os resultados com o original para produtos 1/2/3/31, campos ausentes de conteudo e culturas pt-BR/en-US. Nao simulam compatibilidade com uma DLL que nao tenha as propriedades |
| ServicosExternosWebService | Corrigido em 21/10/2026: removidas as consultas MVID e Assembly.FullName | Log mantem correlacao, metodo, etapa e detalhe; identifica componente e RevisaoDiagnostico=20261021-01 estaticamente. Essa revisao identifica o codigo de diagnostico, nao o binario unico da DLL |
| EncerramentoDeLimitesCartaoMixPF e ServicosExternos | Nenhum uso direto encontrado | Dependencias externas nao foram auditadas internamente |
| AssemblyInfo | Importacao System.Reflection para atributos do assembly | Nao e busca/invocacao dinamica de membros; manter atributos de versao |

Para os metodos externos, enviar tambem as declaracoes dos TOs de entrada/retorno. As assinaturas exibidas por F12/Object Browser sao suficientes; nao e necessario o codigo interno da Infra PWX.

Os fontes locais dos demais TOs sao incompletos em relacao ao que os servicos utilizam. Substituir sua clonagem apenas pelas propriedades locais pode perder campos da DLL do ambiente. A copia tipada de TOLimiteNegociado cobre as propriedades declaradas no contrato enviado; propriedades herdadas de TOTabela ainda nao foram auditadas com a DLL corporativa.

## Validacao

Executado `dotnet run --project verificacao-alteracao/Verificacao.csproj --configfile verificacao-alteracao/NuGet.Config` com sucesso apos os ajustes. A verificacao inclui sintaxe, calculo, clonagem, encerramento/ativacao, propagacao de falhas e payload BSS com simulacoes. Foram adicionados casos de CPF tipado, entrada legada sem CPF e CPF invalido.

Nao houve compilacao com as DLLs corporativas nem execucao do analisador de melhores praticas da Infra.

## Contrato TOLimiteNegociado recebido em partes

IncluirNovoLimiteNegociado passou a chamar ClonarLimiteNegociado. O metodo copia os wrappers diretamente, sem extrair seus valores, e retorna uma nova instancia vazia quando a origem e nula, como o helper anterior. CodClienteFormatado, que possui somente leitura, nao e copiado. Nenhuma alteracao foi feita ao fonte de producao do TO.

A verificacao local compara todas as 90 propriedades publicas com getter/setter do contrato enviado com as atribuicoes do clone, verificando correspondencia e ausencia de omissoes ou duplicatas. O contrato foi preservado como recorte em verificacao-alteracao/TOLimiteNegociadoContrato.cs.txt. A suite com simulacoes passou apos a mudanca; isso nao substitui compilacao e teste integrados no ambiente corporativo. Ainda existem usos de reflection na classe principal, conforme inventario acima.

## Correcao apos CS1061 no tradutor

O print confirmou ausencia de VlrLimite e AgeContaBpv na DLL. O TOProdutoLimNegoc local tambem nao declara SitOrigemC1m, EspContaBpv, CtaContaBpv e ExistePmtBpv. Removidos os acessos a essas seis propriedades e o helper sem chamadas. O campo BYA 20 usa VlrContratado, como o fallback original; preservados EctProduto, DiaVcto e IndValorBpv. Esta versao e destinada ao contrato local sem essas propriedades. A versao anterior com acessos diretos a elas foi substituida.

O teste comparativo agora usa TO simulado sem as seis propriedades, reproduzindo a ausencia no contrato e verificando equivalencia com o tradutor original que as ignorava via reflection. Testes locais passaram; compilacao corporativa permanece necessaria.

## Contrato TOProdutoLimNegoc revisao 16063

Recebido o TO completo. MontarProdutosNovaProposta agora utiliza ClonarProdutoLimNegoc, com atribuicoes diretas das 39 propriedades publicas com leitura e escrita. LgCtSolicitado e LgCtUtilizado sao somente leitura e continuam calculados pelo TO. Os wrappers sao copiados sem extrair valores e a lista CartoesCredito conserva sua referencia, como na copia anterior. Origem nula continua gerando um novo produto vazio. Propriedades herdadas de TOTabela ainda dependem da verificacao corporativa.

A suite passou com verificacao de cobertura contra o contrato enviado, preservacao de zero informado, nulo informado, campo nao informado, lista compartilhada e proposta anterior. Os testes usam tipos simulados; nao houve compilacao com as DLLs corporativas. O arquivo de producao do TO nao foi alterado.

ClonarTo permanece usado somente para TOLimiteCalculado e TODivisaoLimNegoc. Os demais helpers dinamicos e integracoes do inventario ainda usam reflection; esta entrega nao elimina todos os apontamentos da classe.
## TOLimiteCalculado recebido em 26/10/2026

Recebido o contrato revisao 8402. IncluirNovoLimiteCalculado passou a utilizar ClonarLimiteCalculado, que copia diretamente as 21 propriedades publicas declaradas com leitura e escrita, incluindo IndCommit, preservando os wrappers. A cobertura foi conferida contra o arquivo enviado. O TO de producao nao foi substituido. Propriedades herdadas de TOTabela nao foram auditadas com a DLL corporativa.

ClonarTo agora permanece usado somente para TODivisaoLimNegoc. As chamadas externas de LimiteCalculado.Obter/Incluir ainda utilizam os helpers dinamicos; o envio do TO nao confirma as assinaturas da RN. A suite local passou, mas nao houve compilacao com as DLLs corporativas nem validacao no analisador da Infra.
## TODivisaoLimNegoc recebido em 26/10/2026

Recebido o contrato revisao 15342. A copia da divisao agora utiliza ClonarDivisaoLimNegoc, com atribuicoes diretas das 14 propriedades publicas declaradas com leitura e escrita, incluindo VlrPmtContrato. O helper generico ClonarTo foi removido por nao possuir mais chamadas. Os quatro TOs copiados na classe possuem agora metodos tipados. Propriedades herdadas de TOTabela continuam dependendo da verificacao corporativa.

A suite local passou e confere a cobertura dos quatro contratos enviados. A compilacao do projeto corporativo nao foi executada. Ainda existem usos de reflection nas integracoes de taxas, Mix, limite calculado, divisao de limites, dados complementares do cliente e finalizacao BYA. Os contratos dos TOs nao confirmam as assinaturas dessas RNs.
## RN LimiteCalculado confirmada pelo fonte revisao 15456

O fonte enviado confirma Bergs.Ble.Blesl1xn.LimiteCalculado, Obter(TOLimiteCalculado) retornando Retorno<TOLimiteCalculado> e Incluir(TOLimiteCalculado) retornando Retorno<Int32>. IncluirNovoLimiteCalculado agora instancia a RN pela Infra e acessa os metodos, OK, Mensagem e Dados diretamente, sem helpers de reflection nesse trecho. Mantidas as falhas de retorno nulo e de ausencia do registro atual.

Adicionada referencia Blesl1xn no Blessexn.csproj com Private=False e HintPath seguindo a referencia vizinha Bleslnxn. A DLL precisa estar disponivel no ambiente corporativo. O fonte enviado foi utilizado para confirmar o contrato, sem copiar sua implementacao para o projeto S de servicos externos. A suite local e a verificacao de sintaxe passaram; ela nao compila essa integracao contra as DLLs corporativas.

Restam as integracoes DivisaoLimNegoc, taxas/Mix, dados complementares e finalizacao BYA. A confirmacao de LimiteCalculado substitui a pendencia anterior do inventario.
## RN DivisaoLimNegoc confirmada pelo fonte revisao 15503

Confirmadas as assinaturas de Bergs.Ble.Blesdlxn.DivisaoLimNegoc: Listar(TODivisaoLimNegoc, TOPaginacao) retorna Retorno<List<TODivisaoLimNegoc>> e Incluir(TODivisaoLimNegoc) retorna Retorno<Int32>. IncluirDivisoesNovaProposta e IncluirDivisoesRetornadas passaram a usar chamadas e retornos tipados, sem reflection nesses metodos. Mantido o parametro de paginacao nulo, o tratamento de lista de dados nula como vazia e a exclusao de itens nulos da iteracao. Falhas interrompem a inclusao, retornos nulos sao tratados e a copia preserva o registro anterior.

Adicionada referencia Blesdlxn no Blessexn.csproj, Private=False, com o mesmo diretorio de HintPath das referencias Blesl1xn/Bleslnxn. A DLL e suas dependencias precisam estar disponiveis no ambiente corporativo. Suite local e sintaxe passaram; a integracao nao foi compilada contra DLLs corporativas. Restam taxas/Mix (Blespcxn), NomeCliente (Blesrgxn), BmiClienteEspecial (Blesmpxn) e finalizacao BYA (Blesexxn).
## ProdCredito revisao 15244 recebido em duas partes

Confirmada a chamada BtpTaxasProdutos(TOBtpCalculoDados), com Retorno<List<TOBtpTaxasProdutos>>. ObterTaxaProdutoAtual passou a instanciar ProdCredito pela Infra e TOBtpCalculoDados diretamente; a invocacao, OK, Mensagem, Dados e enumeracao do retorno sao tipados. Adicionada referencia Blespcxn com Private=False. O preenchimento dos campos de entrada e a leitura dos campos de cada taxa ainda usam reflection: faltam as declaracoes de TOBtpCalculoDados e TOBtpTaxasProdutos para confirmar os tipos dos wrappers.

ListarProdMix_MM4 nao foi declarado nas partes recebidas. O metodo BtpTaxasProdutos chama ListarProdMix, com Retorno<List<TOListarProdMix>>, mas isso nao confirma equivalencia com ListarProdMix_MM4. Mantida a operacao original ate receber a declaracao correta, assim como o comportamento de falha do metodo de taxa que retorna Decimal. Necessarios TOListarProdMix e a declaracao da rotina Mix. A suite local e a sintaxe passaram; compilacao corporativa pendente.
## Contratos BTP revisao 14221

Recebidos TOBtpCalculoDados e TOBtpTaxasProdutos. O preenchimento da consulta agora usa diretamente CpfCnpjCliente (String), TipoPessoa (TiposPessoa), CodPerfil/CodTpPerfilMix (Decimal) e CodClasseRisco/ClassifRiscoMix (Int16). A selecao da taxa usa CodProdCred e TaxaProduto com FoiSetado/LerConteudoOuPadrao. Removidas as alternativas de nomes que nao existem no contrato confirmado.

Removidos os helpers sem outras chamadas EnumerarObjetos, ObterInt16 e LerValorCampoPorReflexao. A consulta BtpTaxasProdutos esta tipada de ponta a ponta neste fonte. Os testes locais simulados confirmaram produto correto, zero informado, taxa nao informada, item nulo e lista nula. Compilacao corporativa pendente. Permanecem reflection no Mix, dados complementares e finalizacao BYA. Ainda faltam TOListarProdMix e a declaracao de ListarProdMix_MM4.
## TOListarProdMix revisao 13414 confirmado

ListarProdutosMixPorPerfilERisco agora instancia ProdCredito pela Infra com tipo conhecido e cria TOListarProdMix diretamente. O preenchimento de CodContaMae (String), CodTpPerfil (Decimal) e ClassificRisco (Int16) e direto. Nenhum filtro foi adicionado ou removido.

A chamada ListarProdMix_MM4 e a normalizacao de seu retorno continuam dinamicas ate receber a assinatura do metodo e confirmar seu tipo de retorno. O TO enviado nao declara esse metodo. Nao foi substituido por ListarProdMix por falta de confirmacao de equivalencia. Suite local e sintaxe passaram; compilacao corporativa pendente.
## ListarProdMix_MM4 confirmado no envio em tres partes

Confirmado Retorno<List<TOListarProdMix>> ListarProdMix_MM4(TOListarProdMix). Mantida essa rotina, que define Mix e consulta prioridades, sem substituir pelo metodo ListarProdMix que utiliza legado. Chamada, normalizacao e mapeamento agora sao tipados. Preservadas prioridade de CodTpPerfilMix/ClassifRiscoMix, omissao de strings vazias e campos nao informados, lista nula como vazia e descarte de itens nulos. ClassifRiscoMix e Decimal no TO de origem; mantida conversao via representacao inteira para Int16, como anteriormente.

Removidos CopiarCampoSeDisponivel e TryLerCampoComoString, sem chamadas restantes. Testes simulados passaram para precedencia de perfil/risco, fallback, zero, campos ausentes, lista nula e propagacao de falha. Compilacao corporativa pendente. Reflection restante: dados complementares (NomeCliente/BmiClienteEspecial), finalizacao BYA e helpers compartilhados usados nessas operacoes.

## Assinaturas de RotinasGenericas recebidas em 26/10/2026

CarregarNomeCliente agora instancia Bergs.Ble.Blesrgxn.RotinasGenericas diretamente pela Infra. A assinatura recebida confirma Retorno<TOCliente> NomeCliente(TOCliente), mas nao informa o namespace nem as propriedades de TOCliente. A invocacao e extracao do resultado continuam dinamicas ate confirmar esse contrato. A conversao atual de Dados para String nao garante obter o nome do cliente; nao foi substituida por uma propriedade presumida.

Build e suite de verificacao local passaram, com tipos simulados. Nao houve compilacao contra DLLs corporativas. Permanecem pendentes TOCliente, BmiClienteEspecial e a operacao de finalizacao BYA.

## TOCliente de Blebtgxn confirmado em 26/10/2026

Confirmado Bergs.Ble.Blebtgxn.Gerenciador.TOCliente, com NumCliente Int32, Num2Cliente e NcCliente Int16, TipoPessoa de Bergs.Ble.Blebtgxn e NomeCliente CampoOpcional<String>. CarregarNomeCliente agora cria e preenche esse TO diretamente, chama RotinasGenericas.NomeCliente de forma tipada e le retorno.Dados.NomeCliente com verificacao de retorno nulo, falha, dados nulos e campo vazio. O helper ExtrairStringDoRetorno foi removido por nao possuir outras chamadas.

Adicionada referencia a Blebtgxn no projeto, com Private=False e HintPath no mesmo diretorio corporativo das referencias tipadas recentes. Build e suite local passaram; a chamada precisa ser compilada tambem no ambiente corporativo. Reflection restante nesta classe esta concentrada em BmiClienteEspecial, finalizacao BYA e nos helpers usados por essas duas integracoes.

## Eliminacao integral de reflection em 26/10/2026

BmiClienteEspecial agora instancia Bergs.Ble.Blesmpxn.Rotinas pela Infra, cria TOMixProdutosPF diretamente, preenche as quatro chaves tipadas e acessa OK/Dados sem introspeccao. Mantido o comportamento de considerar cliente nao especial quando a RN esta indisponivel, o retorno e nulo ou a operacao falha.

FinalizarProcessoBya chegou a ser preparado para uma chamada direta conforme a especificacao funcional, mas foi confirmado que Comunicacao.FinalizarProcesso(TOClienteProcBya) nao existe nem na Blesexxn utilizada nem na trunk. A chamada invalida foi removida. O metodo retorna falha explicita para impedir que a transacao seja efetivada sem executar uma finalizacao obrigatoria. A operacao correta precisa ser definida pelo contrato funcional ou implementada em Blesexxn.

Foram removidos System.Reflection e todos os helpers baseados em Type.GetType, GetType, GetMethod, GetMethods, GetProperty, MakeGenericMethod, Activator e Invoke. A verificacao local passou e agora contem uma regressao que falha se essas APIs reaparecerem na classe. BmiClienteEspecial permanece tipado; a finalizacao BYA aguarda um contrato real, pois Blesexxn nao expoe a operacao descrita na especificacao.

## FinalizarProcesso localizado em outra branch em 26/10/2026

Confirmada a assinatura Retorno<Int32> Blesexxn.Comunicacao.FinalizarProcesso(TOClienteProcBya). FinalizarProcessoBya voltou a chamar essa operacao diretamente, com tratamento de retorno nulo, propagacao da Mensagem em caso de falha e sucesso tipado. A DLL de Blesexxn utilizada para compilar e executar Blessexn precisa ser atualizada para a branch que contem esse metodo.

## Finalizacao incorporada ao Blessexn em 27/10/2026

Como a branch de Blesexxn que contem FinalizarProcesso nao pode ser compilada sem uma DLL corporativa indisponivel, a integracao confirmada foi incorporada diretamente em FinalizarProcessoBya. O metodo serializa TOClienteProcBya, envia xmlTOClienteProcesso para Byasrgxn_RotinasGenericasWebService.asmx/FinalizarProcessoBZT pela Infra e propaga Retorno<Int32>. Foram mantidos os pontos de log, com protecao para RN de log indisponivel, retorno nulo, falha externa e excecao.

Esta solucao usa apenas contratos publicos ja confirmados e elimina a necessidade de atualizar Blesexxn.dll para obter FinalizarProcesso. A Blesexxn.dll atual continua necessaria para as demais operacoes de Comunicacao utilizadas pelo fluxo.

## Restauracao da separacao arquitetural em 27/10/2026

A incorporacao direta de FinalizarProcessoBZT em AlteracaoDeLimitesCartaoMixPF foi usada apenas como alternativa de verificacao e removida por decisao arquitetural. A classe de alteracao voltou a apenas orquestrar a chamada tipada Retorno<Int32> de Blesexxn.Comunicacao.FinalizarProcesso(TOClienteProcBya), sem duplicar serializacao, endpoint ou logs do componente de comunicacao. Para a compilacao corporativa e necessaria uma Blesexxn.dll que contenha esse contrato.

Atualizacao: por solicitacao do usuario, a implementacao direta foi restaurada temporariamente para permitir a compilacao e os testes de melhores praticas sem a Blesexxn.dll atualizada. O trecho esta identificado no fonte como temporario e deve ser substituido pela chamada tipada ao componente antes da entrega definitiva.
