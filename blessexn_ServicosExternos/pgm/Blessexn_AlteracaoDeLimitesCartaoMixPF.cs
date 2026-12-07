/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - local
* Revisao        - local
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blesmsxn;
using Bergs.Ble.Blesplxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Bergs.Ble.Blessexn
{
    /// <summary>
    /// Alteracao do limite de cartao PF, incluindo a atualizacao BSS prevista no item 14.4.
    /// </summary>
    public partial class AlteracaoDeLimitesCartaoMixPF : AplicacaoRegraNegocio
    {
        /// <summary>
        /// Altera a concessao de cartao PF conforme os itens 1 a 14 da historia CRE2886P.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados da alteracao.</param>
        /// <param name="rnComunicacao">Dependencia opcional para acionamento do fluxo BYA.</param>
        /// <param name="rnTradutorBya">Dependencia opcional para traducao dos dados do fluxo BYA.</param>
        /// <returns>Resultado do processamento.</returns>
        public virtual Retorno<Int32> AlterarLimiteCartaoSemAtualizacaoNoCanal(
            TOLimiteNegociado toLimiteNegociado,
            Bergs.Ble.Blesexxn.Comunicacao rnComunicacao = null,
            TradutorBya rnTradutorBya = null)
        {
            try
            {
                if (toLimiteNegociado != null)
                {
                    Retorno<Int32> retIdentificacao = this.PrepararIdentificacaoEntrada(toLimiteNegociado);
                    if (!retIdentificacao.OK)
                    {
                        return retIdentificacao;
                    }
                    // Conta mae fixa do produto definido na historia.
                    toLimiteNegociado.CodContaMae = "32100081";
                    if (!toLimiteNegociado.CodOperadorEnc.FoiSetado && toLimiteNegociado.CodOperador.FoiSetado)
                    {
                        toLimiteNegociado.CodOperadorEnc = toLimiteNegociado.CodOperador.LerConteudoOuPadrao();
                    }
                }
                if ((rnComunicacao == null) != (rnTradutorBya == null))
                {
                    return this.Infra.RetornarFalha<Int32>(
                        new OperacaoRealizadaMensagem("As dependencias do fluxo BYA devem ser informadas em conjunto."));
                }
                Retorno<Int32> retCampos = this.ValidarCamposObrigatorios(toLimiteNegociado);
                if (!retCampos.OK)
                {
                    return retCampos;
                }

                toLimiteNegociado.TipoPessoa = TiposPessoa.Fisica;
                DateTime dthrProcessoBya = DateTime.Now;
                Boolean fluxoByaHabilitado = rnComunicacao != null && rnTradutorBya != null;
                TOClienteProcBya toClienteProcByaFinalizacao = null;

                using (EscopoTransacional escopo = this.CriarEscopoTransacionalAlteracao())
                {
                    TOLimiteNegociado toConsulta = this.PopularConsultaListarContratados(toLimiteNegociado);
                    LimiteNegociadoGerenciar rnGerenciar = this.Infra.InstanciarRN<LimiteNegociadoGerenciar>();

                    Retorno<TOLimiteNegociado> retPropostaAtiva = this.ObterPropostaAtivaAlteracao(rnGerenciar, toConsulta);
                    if (!retPropostaAtiva.OK || !this.TemPropostaAtiva(retPropostaAtiva.Dados))
                    {
                        return this.Infra.RetornarSucesso<Int32>(
                            1,
                            new Bergs.Ble.Blesmsxn.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado)));
                    }

                    Retorno<List<TOProdutoLimNegoc>> retListarContratados = this.ListarContratadosAlteracao(rnGerenciar, toConsulta);
                    if (!retListarContratados.OK)
                    {
                        return this.Infra.RetornarSucesso<Int32>(1,
                            new Bergs.Ble.Blesmsxn.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado)));
                    }

                    TOLimiteNegociado toPropostaAtiva = retPropostaAtiva.Dados;
                    List<TOProdutoLimNegoc> listaProdutosContratados = retListarContratados.Dados ?? new List<TOProdutoLimNegoc>();
                    TOProdutoLimNegoc toProdutoCartaoContratado = this.ObterProdutoCartaoContratado(listaProdutosContratados);
                    if (toProdutoCartaoContratado == null)
                    {
                        return this.Infra.RetornarSucesso<Int32>(
                            1,
                            new Bergs.Ble.Blesmsxn.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado)));
                    }

                    if (!toPropostaAtiva.NumUnicoCredito.FoiSetado ||
                        String.IsNullOrWhiteSpace(toPropostaAtiva.NumUnicoCredito.LerConteudoOuPadrao()))
                    {
                        return this.Infra.RetornarFalha<Int32>(
                            new OperacaoRealizadaMensagem("Proposta ativa sem NUM_UNICO_CREDITO exigido pelo item 14.4."));
                    }
                    foreach (TOProdutoLimNegoc produto in listaProdutosContratados)
                    {
                        if (produto == null || !produto.DthrNegociacaoLg.FoiSetado ||
                            produto.DthrNegociacaoLg.LerConteudoOuPadrao() != toPropostaAtiva.DthrNegociacaoLg.LerConteudoOuPadrao())
                        {
                            return this.Infra.RetornarFalha<Int32>(
                                new OperacaoRealizadaMensagem(
                                    "ListarContratados retornou produto de outra proposta ou sem chave. Consultar novamente antes de alterar."));
                        }
                    }

                    if (fluxoByaHabilitado)
                    {
                        Retorno<TOClienteProcBya> retTraduzirConsulta = rnTradutorBya.ConverterTOLimiteNegociadoParaTOClienteProcByaParaConsulta(toLimiteNegociado);
                        if (!retTraduzirConsulta.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retTraduzirConsulta.Mensagem);
                        }
                        TOClienteProcBya toClienteProcByaConsulta = retTraduzirConsulta.Dados;
                        Retorno<Int64> retContarProcBya = this.ContarProcessoBya(rnComunicacao, toClienteProcByaConsulta);
                        if (!retContarProcBya.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retContarProcBya.Mensagem);
                        }

                        if (retContarProcBya.Dados > 0)
                        {
                            return this.Infra.RetornarFalha<Int32>(
                                new MensagensBLE(MensagensBLE.IdsRN.FalhaProcessoEmAndamento));
                        }

                        Retorno<Int32> retDadosCliente = this.CarregarDadosComplementaresCliente(toLimiteNegociado);
                        if (!retDadosCliente.OK)
                        {
                            return retDadosCliente;
                        }
                        Retorno<TOClienteProcBya> retTraduzirInclusao =
                            rnTradutorBya.ConverterTOLimiteNegociadoParaTOClienteProcByaParaInclusao(
                                toLimiteNegociado,
                                dthrProcessoBya);

                        if (!retTraduzirInclusao.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retTraduzirInclusao.Mensagem);
                        }
                        TOClienteProcBya toClienteProcByaInclusao = retTraduzirInclusao.Dados;

                        Retorno<Int32> retIncluirProcBya =
                            this.IncluirProcessoBya(rnComunicacao, toClienteProcByaInclusao);
                        if (!retIncluirProcBya.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retIncluirProcBya.Mensagem);
                        }

                        Retorno<TOClienteProcBya> retObterProcBya =
                            this.ObterUltimoProcessoBya(rnComunicacao, toClienteProcByaInclusao);
                        if (!retObterProcBya.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retObterProcBya.Mensagem);
                        }

                        TOClienteProcBya toClienteProcByaRetorno = retObterProcBya.Dados;
                        toClienteProcByaFinalizacao = toClienteProcByaRetorno;
                        if (toClienteProcByaRetorno == null)
                        {
                            return this.Infra.RetornarFalha<Int32>(
                                new OperacaoRealizadaMensagem("BYA nao retornou o processo incluido."));
                        }
                        else
                        {
                            // Perfil, risco e conta da nova proposta permanecem os da entrada.

                            Retorno<Int32> retIncluirDadosBya = this.IncluirDadosProdutosBya(
                                toLimiteNegociado,
                                listaProdutosContratados,
                                toClienteProcByaRetorno,
                                rnComunicacao,
                                rnTradutorBya);
                            if (!retIncluirDadosBya.OK)
                            {
                                return retIncluirDadosBya;
                            }
                        }
                    }

                    Retorno<List<TOProdCredito>> retProdutosMix =
                        this.ListarProdutosMixPorPerfilERisco(toLimiteNegociado);
                    if (!retProdutosMix.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retProdutosMix.Mensagem);
                    }
                    List<TOProdCredito> listaProdutosMix = retProdutosMix.Dados ?? new List<TOProdCredito>();
                    TOProdCredito toProdutoMixPrincipal = this.ObterPrimeiroProdutoMix(listaProdutosMix);
                    if (toProdutoMixPrincipal == null || !toProdutoMixPrincipal.PercAmortizacao.FoiSetado)
                    {
                        return this.Infra.RetornarFalha<Int32>(
                            new OperacaoRealizadaMensagem("Mix sem produto ou percentual de amortizacao para a nova proposta."));
                    }
                    Retorno<List<TOProdutoLimNegoc>> retMontarProdutos = this.MontarProdutosNovaProposta(
                        toLimiteNegociado,
                        toPropostaAtiva,
                        listaProdutosContratados,
                        toProdutoMixPrincipal,
                        dthrProcessoBya);
                    if (!retMontarProdutos.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retMontarProdutos.Mensagem);
                    }
                    List<TOProdutoLimNegoc> listaProdutosNovaProposta =
                        retMontarProdutos.Dados ?? new List<TOProdutoLimNegoc>();

                    Retorno<TOLimiteCalculado> retNovoLimiteCalculado = this.IncluirNovoLimiteCalculado(
                        toLimiteNegociado,
                        toPropostaAtiva,
                        toProdutoMixPrincipal);
                    if (!retNovoLimiteCalculado.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retNovoLimiteCalculado.Mensagem);
                    }

                    Retorno<TOLimiteNegociado> retNovaProposta = this.IncluirNovoLimiteNegociado(
                        toLimiteNegociado,
                        toPropostaAtiva,
                        toProdutoMixPrincipal,
                        dthrProcessoBya);
                    if (!retNovaProposta.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retNovaProposta.Mensagem);
                    }

                    Retorno<Int32> retDivisoes = this.IncluirDivisoesNovaProposta(toPropostaAtiva, dthrProcessoBya);
                    if (!retDivisoes.OK)
                    {
                        return retDivisoes;
                    }

                    Retorno<Int32> retProdutos = this.IncluirProdutosNovaProposta(listaProdutosNovaProposta);
                    if (!retProdutos.OK)
                    {
                        return retProdutos;
                    }

                    Retorno<Int32> retEncerrarAtual = this.EncerrarPropostaAnterior(
                        toLimiteNegociado, toPropostaAtiva, listaProdutosContratados);
                    if (!retEncerrarAtual.OK)
                    {
                        return retEncerrarAtual;
                    }

                    Retorno<Int32> retAtivarNova = this.AtivarNovaPropostaEProdutos(
                        toLimiteNegociado, dthrProcessoBya, listaProdutosNovaProposta);
                    if (!retAtivarNova.OK)
                    {
                        return retAtivarNova;
                    }

                    Retorno<Int32> retBss = this.AtualizarLimiteGlobalBss(
                        toLimiteNegociado, toPropostaAtiva, rnComunicacao);
                    if (!retBss.OK)
                    {
                        return retBss;
                    }

                    if (fluxoByaHabilitado)
                    {
                        Retorno<Int32> retFinalizarProcessoBya =
                            rnComunicacao.FinalizarProcesso(toClienteProcByaFinalizacao);
                        if (retFinalizarProcessoBya == null)
                        {
                            return this.Infra.RetornarFalha<Int32>(
                                new OperacaoRealizadaMensagem("FinalizarProcesso BYA retornou nulo."));
                        }
                        if (!retFinalizarProcessoBya.OK)
                        {
                            return retFinalizarProcessoBya;
                        }
                    }

                    if (escopo != null)
                    {
                        escopo.EfetivarTransacao();
                    }
                }

                return this.Infra.RetornarSucesso<Int32>(
                    1,
                    new OperacaoRealizadaMensagem(
                        fluxoByaHabilitado
                            ? "Alteracao de limite concluida ate o item 15."
                            : "Alteracao de limite concluida ate o item 14, sem fluxo BYA."));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>
        /// Cria o escopo transacional usado pelo fluxo de alteracao.
        /// </summary>
        /// <returns>Escopo transacional criado.</returns>
        protected virtual EscopoTransacional CriarEscopoTransacionalAlteracao()
        {
            return this.Infra.CriarEscopoTransacional();
        }

        /// <summary>
        /// Obtem a proposta ativa para o fluxo de alteracao.
        /// </summary>
        /// <param name="rnGerenciar">RN de gerenciamento de limite negociado.</param>
        /// <param name="toConsulta">TO usado para consultar a proposta ativa.</param>
        /// <returns>Retorno contendo a proposta ativa encontrada.</returns>
        protected virtual Retorno<TOLimiteNegociado> ObterPropostaAtivaAlteracao(
            LimiteNegociadoGerenciar rnGerenciar,
            TOLimiteNegociado toConsulta)
        {
            return rnGerenciar.ObterPropostaAtiva(toConsulta);
        }

        /// <summary>
        /// Lista os produtos contratados da proposta ativa para o fluxo de alteracao.
        /// </summary>
        /// <param name="rnGerenciar">RN de gerenciamento de limite negociado.</param>
        /// <param name="toConsulta">TO usado para consultar os produtos contratados.</param>
        /// <returns>Retorno contendo os produtos contratados.</returns>
        protected virtual Retorno<List<TOProdutoLimNegoc>> ListarContratadosAlteracao(
            LimiteNegociadoGerenciar rnGerenciar,
            TOLimiteNegociado toConsulta)
        {
            return rnGerenciar.ListarContratados(toConsulta);
        }

        /// <summary>
        /// Conta processos BYA em andamento para o cliente.
        /// </summary>
        /// <param name="rnComunicacao">Componente de comunicacao com o BYA.</param>
        /// <param name="toClienteProcByaConsulta">TO com a chave de consulta do processo BYA.</param>
        /// <returns>Retorno contendo a quantidade de processos encontrados.</returns>
        protected virtual Retorno<Int64> ContarProcessoBya(
            Bergs.Ble.Blesexxn.Comunicacao rnComunicacao,
            TOClienteProcBya toClienteProcByaConsulta)
        {
            return rnComunicacao.ByaClienteProcessoContar(toClienteProcByaConsulta);
        }

        /// <summary>
        /// Inclui o processo BYA da alteracao de limite.
        /// </summary>
        /// <param name="rnComunicacao">Componente de comunicacao com o BYA.</param>
        /// <param name="toClienteProcByaInclusao">TO com os dados do processo BYA a incluir.</param>
        /// <returns>Resultado da inclusao do processo BYA.</returns>
        protected virtual Retorno<Int32> IncluirProcessoBya(
            Bergs.Ble.Blesexxn.Comunicacao rnComunicacao,
            TOClienteProcBya toClienteProcByaInclusao)
        {
            return rnComunicacao.ByaClienteProcessoIncluir(toClienteProcByaInclusao);
        }

        /// <summary>
        /// Obtem o ultimo processo BYA incluido para a alteracao.
        /// </summary>
        /// <param name="rnComunicacao">Componente de comunicacao com o BYA.</param>
        /// <param name="toClienteProcByaInclusao">TO usado como chave para obter o processo incluido.</param>
        /// <returns>Retorno contendo o processo BYA obtido.</returns>
        protected virtual Retorno<TOClienteProcBya> ObterUltimoProcessoBya(
            Bergs.Ble.Blesexxn.Comunicacao rnComunicacao,
            TOClienteProcBya toClienteProcByaInclusao)
        {
            return rnComunicacao.ByaClienteProcessoObterUltAtual(toClienteProcByaInclusao);
        }

        /// <summary>
        /// Valida campos obrigatorios da entrada.
        /// </summary>
        /// <param name="toLimiteNegociado">Entrada.</param>
        /// <returns>Resultado da validacao.</returns>
        private Retorno<Int32> ValidarCamposObrigatorios(TOLimiteNegociado toLimiteNegociado)
        {
            if (toLimiteNegociado == null)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TO_LIMITE_NEGOCIADO"));
            }
            if (!toLimiteNegociado.NumCliente.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
            }
            if (!toLimiteNegociado.NcCliente.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NC_CLIENTE"));
            }
            if (!toLimiteNegociado.LimiteGlobalCalc.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_GLOBAL_CALC"));
            }
            if (!toLimiteNegociado.LgCtSugerido.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LG_CT_SUGERIDO"));
            }
            if (!toLimiteNegociado.LimGlobalNegoc.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_NEGOCIADO (ou LIM_GLOBAL_NEGOC no TO legado)"));
            }
            if (!toLimiteNegociado.ClassificRisco.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("CLASSIFIC_RISCO"));
            }
            if (!toLimiteNegociado.CodTpPerfil.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_TP_PERFIL"));
            }
            if (!toLimiteNegociado.AgeContaCorr.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("AGE_CONTA_CORR"));
            }
            if (!toLimiteNegociado.DthrCalculoLg.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_CALCULO_LG"));
            }
            if (!toLimiteNegociado.SiglaSistemaOrig.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("SIGLA_SISTEMA_ORIG"));
            }
            if (!toLimiteNegociado.CodOperador.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_OPERADOR"));
            }
            if (!toLimiteNegociado.CodOperadorEnc.FoiSetado ||
                String.IsNullOrWhiteSpace(toLimiteNegociado.CodOperadorEnc.LerConteudoOuPadrao()))
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_OPERADOR_ENC"));
            }
            if (!toLimiteNegociado.CodContaMae.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_CONTA_MAE"));
            }
            if (!toLimiteNegociado.EspContaCorr.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ESP_CONTA_CORR"));
            }
            if (!toLimiteNegociado.CtaContaCorr.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("CTA_CONTA_CORR"));
            }
            if (!toLimiteNegociado.AgenciaOperador.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("AGENCIA_OPERADOR"));
            }

            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Monta o TO de consulta da proposta ativa e produtos contratados.
        /// </summary>
        /// <param name="toEntrada">Entrada.</param>
        /// <returns>TO para consulta.</returns>
        private TOLimiteNegociado PopularConsultaListarContratados(TOLimiteNegociado toEntrada)
        {
            TOLimiteNegociado toConsulta = new TOLimiteNegociado();
            toConsulta.NumCliente = toEntrada.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.TipoPessoa = TiposPessoa.Fisica;
            toConsulta.NcCliente = toEntrada.NcCliente.LerConteudoOuPadrao();
            return toConsulta;
        }

        /// <summary>
        /// Verifica se o retorno contem uma proposta ativa valida.
        /// </summary>
        /// <param name="toPropostaAtiva">Proposta retornada pela RN.</param>
        /// <returns>Indicador de proposta ativa encontrada.</returns>
        private Boolean TemPropostaAtiva(TOLimiteNegociado toPropostaAtiva)
        {
            return toPropostaAtiva != null &&
                   toPropostaAtiva.Contratado.FoiSetado &&
                   "S".Equals(Convert.ToString(toPropostaAtiva.Contratado.LerConteudoOuPadrao()), StringComparison.OrdinalIgnoreCase) &&
                   toPropostaAtiva.DthrNegociacaoLg.FoiSetado;
        }

        /// <summary>
        /// Formata o CPF a partir de numero e NC.
        /// </summary>
        /// <param name="toLimiteNegociado">Entrada.</param>
        /// <returns>CPF formatado.</returns>
        private String FormatarCpf(TOLimiteNegociado toLimiteNegociado)
        {
            String cpf = String.Concat(
                toLimiteNegociado.NumCliente.LerConteudoOuPadrao().ToString().PadLeft(9, '0'),
                toLimiteNegociado.NcCliente.LerConteudoOuPadrao().ToString().PadLeft(2, '0'));

            UInt64 cpfNumero = Convert.ToUInt64(cpf);
            return cpfNumero.ToString(@"000\.000\.000\-00");
        }

        /// <summary>
        /// Localiza o produto cartao contratado na lista de produtos da proposta ativa.
        /// </summary>
        /// <param name="listaProdutosContratados">Lista de produtos retornados pela RN.</param>
        /// <returns>Produto cartao contratado ou nulo quando nao encontrado.</returns>
        private TOProdutoLimNegoc ObterProdutoCartaoContratado(List<TOProdutoLimNegoc> listaProdutosContratados)
        {
            if (listaProdutosContratados == null || listaProdutosContratados.Count == 0)
            {
                return null;
            }

            foreach (TOProdutoLimNegoc toProduto in listaProdutosContratados)
            {
                if (toProduto != null &&
                    toProduto.CodProdCred.FoiSetado &&
                    toProduto.CodProdCred.LerConteudoOuPadrao() == 3 &&
                    toProduto.SitProduto.FoiSetado &&
                    "C".Equals(toProduto.SitProduto.LerConteudoOuPadrao(), StringComparison.OrdinalIgnoreCase))
                {
                    return toProduto;
                }
            }

            return null;
        }

        /// <summary>
        /// Obtém o primeiro produto do mix retornado para reutilizacao de perfil e risco mix.
        /// </summary>
        private TOProdCredito ObterPrimeiroProdutoMix(List<TOProdCredito> listaProdutosMix)
        {
            return listaProdutosMix == null || listaProdutosMix.Count == 0
                ? null
                : listaProdutosMix[0];
        }

        /// <summary>
        /// Monta a lista de produtos da nova proposta conforme os ajustes do escopo.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
        /// <param name="toPropostaAtiva">Proposta ativa usada como origem dos dados.</param>
        /// <param name="listaProdutosContratados">Produtos contratados da proposta ativa.</param>
        /// <param name="toProdutoMixPrincipal">Produto Mix principal usado nos calculos.</param>
        /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
        /// <returns>Lista de produtos montada para a nova proposta.</returns>
        protected virtual Retorno<List<TOProdutoLimNegoc>> MontarProdutosNovaProposta(
            TOLimiteNegociado toLimiteNegociado,
            TOLimiteNegociado toPropostaAtiva,
            List<TOProdutoLimNegoc> listaProdutosContratados,
            TOProdCredito toProdutoMixPrincipal,
            DateTime dthrNovaProposta)
        {
            List<TOProdutoLimNegoc> listaProdutosNovaProposta = new List<TOProdutoLimNegoc>();
            if (listaProdutosContratados == null || listaProdutosContratados.Count == 0)
            {
                return this.Infra.RetornarSucesso<List<TOProdutoLimNegoc>>(
                    listaProdutosNovaProposta,
                    new OperacaoRealizadaMensagem());
            }

            foreach (TOProdutoLimNegoc toProdutoAtual in listaProdutosContratados)
            {
                if (toProdutoAtual == null)
                {
                    continue;
                }

                TOProdutoLimNegoc toNovoProduto = this.ClonarProdutoLimNegoc(toProdutoAtual);
                toNovoProduto.TipoPessoa = "F";
                toNovoProduto.Num2Cliente = 0;
                toNovoProduto.DthrNegociacaoLg = dthrNovaProposta;
                toNovoProduto.UltAtualizacao = DateTime.Now;
                toNovoProduto.SitProduto =
                    toProdutoAtual.SitProduto.FoiSetado &&
                    "C".Equals(toProdutoAtual.SitProduto.LerConteudoOuPadrao(), StringComparison.OrdinalIgnoreCase)
                        ? "P"
                        : "N";

                if (!toNovoProduto.IndStatusBya.FoiSetado)
                {
                    toNovoProduto.IndStatusBya = "S";
                }

                if (toProdutoAtual.SitProduto.FoiSetado &&
                    "C".Equals(toProdutoAtual.SitProduto.LerConteudoOuPadrao(), StringComparison.OrdinalIgnoreCase))
                {
                    Retorno<Decimal> retTaxaProduto = this.ObterTaxaProdutoAtual(
                        toLimiteNegociado,
                        toProdutoAtual,
                        toProdutoMixPrincipal);
                    if (!retTaxaProduto.OK)
                    {
                        return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(retTaxaProduto.Mensagem);
                    }
                    Decimal taxaProduto = retTaxaProduto.Dados;

                    Decimal percAmortizacao = toProdutoMixPrincipal.PercAmortizacao.LerConteudoOuPadrao();

                    Decimal valorUtilizado = toProdutoAtual.VlrUtilizado.FoiSetado
                        ? toProdutoAtual.VlrUtilizado.LerConteudoOuPadrao()
                        : 0m;

                    if (toNovoProduto.CodProdCred.FoiSetado &&
                        toNovoProduto.CodProdCred.LerConteudoOuPadrao() == 3)
                    {
                        toNovoProduto.VlrNegociado = this.ObterNovoValorCartao(toLimiteNegociado);
                        // Item 8.3.2: limite contratado do cartao vem da proposta ativa.
                        if (!toPropostaAtiva.LimiteContratado.FoiSetado)
                        {
                            return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(
                                new OperacaoRealizadaMensagem(
                                    "Proposta ativa sem LIMITE_CONTRATADO para o novo cartao."));
                        }
                        toNovoProduto.LimiteContratado = toPropostaAtiva.LimiteContratado.LerConteudoOuPadrao();
                    }

                    toNovoProduto.TaxaNegoc = taxaProduto;
                    toNovoProduto.LimiteProdCred = Math.Round(
                        valorUtilizado * ((taxaProduto / 100m) + (percAmortizacao / 100m)),
                        2);
                    toNovoProduto.VlrDeferido = 0;
                    toNovoProduto.LimiteDeferido = 0;
                    toNovoProduto.VlrRegistrado = 0;
                    toNovoProduto.IndValidaSaldo = SimNao.Nao;
                }

                listaProdutosNovaProposta.Add(toNovoProduto);
            }

            return this.Infra.RetornarSucesso<List<TOProdutoLimNegoc>>(
                listaProdutosNovaProposta,
                new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Obtem a taxa atual; falhas de consulta nao devem reutilizar silenciosamente uma taxa antiga.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
        /// <param name="toProdutoLimNegoc">Produto contratado que tera a taxa consultada.</param>
        /// <param name="toProdutoMixPrincipal">Produto Mix principal usado na consulta de taxa.</param>
        /// <returns>Taxa atual do produto.</returns>
        protected virtual Retorno<Decimal> ObterTaxaProdutoAtual(
            TOLimiteNegociado toLimiteNegociado,
            TOProdutoLimNegoc toProdutoLimNegoc,
            TOProdCredito toProdutoMixPrincipal)
        {
            Bergs.Ble.Blespcxn.ProdCredito rnProdCredito =
                this.Infra.InstanciarRN<Bergs.Ble.Blespcxn.ProdCredito>();
            TOBtpCalculoDados toBtpCalculoDados = new TOBtpCalculoDados();
            if (rnProdCredito == null)
            {
                return this.Infra.RetornarFalha<Decimal>(
                    new OperacaoRealizadaMensagem(
                        "Blespcxn.ProdCredito ou TOBtpCalculoDados indisponivel para consultar taxas."));
            }

            toBtpCalculoDados.CpfCnpjCliente = this.ObterCpfSemFormatacao(toLimiteNegociado);
            toBtpCalculoDados.TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao();
            toBtpCalculoDados.CodPerfil = toLimiteNegociado.CodTpPerfil.LerConteudoOuPadrao();
            toBtpCalculoDados.CodClasseRisco = toLimiteNegociado.ClassificRisco.LerConteudoOuPadrao();

            if (toProdutoMixPrincipal != null)
            {
                if (toProdutoMixPrincipal.CodTpPerfil.FoiSetado)
                {
                    toBtpCalculoDados.CodTpPerfilMix = toProdutoMixPrincipal.CodTpPerfil.LerConteudoOuPadrao();
                }

                if (toProdutoMixPrincipal.ClassificRisco.FoiSetado)
                {
                    toBtpCalculoDados.ClassifRiscoMix = toProdutoMixPrincipal.ClassificRisco.LerConteudoOuPadrao();
                }
            }

            Retorno<List<TOBtpTaxasProdutos>> retorno = rnProdCredito.BtpTaxasProdutos(toBtpCalculoDados);
            if (retorno == null)
            {
                return this.Infra.RetornarFalha<Decimal>(
                    new OperacaoRealizadaMensagem("BtpTaxasProdutos retornou nulo."));
            }
            if (!retorno.OK)
            {
                return this.Infra.RetornarFalha<Decimal>(
                    retorno.Mensagem ??
                    new OperacaoRealizadaMensagem("Falha em BtpTaxasProdutos sem mensagem detalhada."));
            }

            return this.ObterTaxaProdutoAtualRetorno(retorno, toProdutoLimNegoc);
        }

        private Retorno<Decimal> ObterTaxaProdutoAtualRetorno(
            Retorno<List<TOBtpTaxasProdutos>> retorno,
            TOProdutoLimNegoc toProdutoLimNegoc)
        {
            List<TOBtpTaxasProdutos> dados = retorno.Dados ?? new List<TOBtpTaxasProdutos>();
            foreach (TOBtpTaxasProdutos item in dados)
            {
                Int16 codProdCred = item != null && item.CodProdCred.FoiSetado
                    ? item.CodProdCred.LerConteudoOuPadrao()
                    : (Int16)0;
                if (codProdCred != toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao())
                {
                    continue;
                }

                if (item != null && item.TaxaProduto.FoiSetado)
                {
                    return this.Infra.RetornarSucesso<Decimal>(
                        item.TaxaProduto.LerConteudoOuPadrao(),
                        new OperacaoRealizadaMensagem());
                }
                return this.Infra.RetornarFalha<Decimal>(
                    new OperacaoRealizadaMensagem(
                        "Taxa nao preenchida para o produto " + codProdCred + "."));
            }

            return this.Infra.RetornarFalha<Decimal>(
                new OperacaoRealizadaMensagem(
                    "BtpTaxasProdutos nao retornou taxa para o produto " +
                    toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao() + "."));
        }

        /// <summary>
        /// Inclui o novo limite calculado da proposta.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
        /// <param name="toPropostaAtiva">Proposta ativa usada como origem do limite calculado.</param>
        /// <param name="toProdutoMixPrincipal">Produto Mix principal usado para complementar os dados.</param>
        /// <returns>Retorno contendo o novo limite calculado incluido.</returns>
        protected virtual Retorno<TOLimiteCalculado> IncluirNovoLimiteCalculado(
            TOLimiteNegociado toLimiteNegociado,
            TOLimiteNegociado toPropostaAtiva,
            TOProdCredito toProdutoMixPrincipal)
        {
            Bergs.Ble.Blesl1xn.LimiteCalculado rnLimiteCalculado =
                this.Infra.InstanciarRN<Bergs.Ble.Blesl1xn.LimiteCalculado>();
            if (rnLimiteCalculado == null)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(
                    new OperacaoRealizadaMensagem("Componente Blesl1xn.LimiteCalculado nao encontrado."));
            }

            TOLimiteCalculado toConsulta = new TOLimiteCalculado();
            toConsulta.NumCliente = toPropostaAtiva.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.TipoPessoa = this.ObterTipoPessoaSigla(toPropostaAtiva.TipoPessoa.LerConteudoOuPadrao());
            toConsulta.DthrCalculoLg = toPropostaAtiva.DthrCalculoLg.LerConteudoOuPadrao();

            Retorno<TOLimiteCalculado> retObter = rnLimiteCalculado.Obter(toConsulta);
            if (retObter == null)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(
                    new OperacaoRealizadaMensagem("LimiteCalculado.Obter retornou nulo."));
            }
            if (!retObter.OK)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(retObter.Mensagem);
            }

            TOLimiteCalculado toAtual = retObter.Dados;
            if (toAtual == null)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(
                    new OperacaoRealizadaMensagem("Limite calculado atual nao retornado."));
            }

            TOLimiteCalculado toNovo = this.ClonarLimiteCalculado(toAtual);
            toNovo.DthrCalculoLg = toLimiteNegociado.DthrCalculoLg.LerConteudoOuPadrao();
            toNovo.CodTpPerfil = toLimiteNegociado.CodTpPerfil.LerConteudoOuPadrao();
            toNovo.ClassificRisco = toLimiteNegociado.ClassificRisco.LerConteudoOuPadrao();
            toNovo.AgenciaOperador = toLimiteNegociado.AgenciaOperador.LerConteudoOuPadrao();
            toNovo.CodContaMae = toLimiteNegociado.CodContaMae.LerConteudoOuPadrao();
            toNovo.CodOperador = toLimiteNegociado.CodOperador.LerConteudoOuPadrao();
            toNovo.NcCliente = Convert.ToDecimal(toLimiteNegociado.NcCliente.LerConteudoOuPadrao());
            toNovo.UltAtualizacao = DateTime.Now;

            if (toProdutoMixPrincipal != null)
            {
                if (toProdutoMixPrincipal.CodTpPerfil.FoiSetado)
                {
                    toNovo.CodTpPerfilMix = toProdutoMixPrincipal.CodTpPerfil.LerConteudoOuPadrao();
                }

                if (toProdutoMixPrincipal.ClassificRisco.FoiSetado)
                {
                    toNovo.ClassifRiscoMix = toProdutoMixPrincipal.ClassificRisco.LerConteudoOuPadrao();
                }
            }

            Retorno<Int32> retIncluir = rnLimiteCalculado.Incluir(toNovo);
            if (retIncluir == null)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(
                    new OperacaoRealizadaMensagem("LimiteCalculado.Incluir retornou nulo."));
            }
            if (!retIncluir.OK)
            {
                return this.Infra.RetornarFalha<TOLimiteCalculado>(retIncluir.Mensagem);
            }

            return this.Infra.RetornarSucesso(toNovo, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Inclui a nova proposta de limite negociado.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
        /// <param name="toPropostaAtiva">Proposta ativa usada como origem dos dados.</param>
        /// <param name="toProdutoMixPrincipal">Produto Mix principal usado para complementar os dados.</param>
        /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
        /// <returns>Retorno contendo a nova proposta incluida.</returns>
        protected virtual Retorno<TOLimiteNegociado> IncluirNovoLimiteNegociado(
            TOLimiteNegociado toLimiteNegociado,
            TOLimiteNegociado toPropostaAtiva,
            TOProdCredito toProdutoMixPrincipal,
            DateTime dthrNovaProposta)
        {
            TOLimiteNegociado toNovaProposta = this.ClonarLimiteNegociado(toPropostaAtiva);
            toNovaProposta.DthrCalculoLg = toLimiteNegociado.DthrCalculoLg.LerConteudoOuPadrao();
            toNovaProposta.NumUnicoCredito = this.GerarNumUnicoCredito(dthrNovaProposta, toNovaProposta.NumCliente.LerConteudoOuPadrao());
            toNovaProposta.DthrNegociacaoLg = dthrNovaProposta;
            toNovaProposta.CodAlcada = 1;
            toNovaProposta.ClassificRisco = toLimiteNegociado.ClassificRisco.LerConteudoOuPadrao();
            toNovaProposta.LimiteGlobalCalc = toLimiteNegociado.LimiteGlobalCalc.LerConteudoOuPadrao();
            toNovaProposta.SitNegociacao = 1;
            toNovaProposta.SitDeferimento = "E";
            toNovaProposta.CodOperador = toLimiteNegociado.CodOperador.LerConteudoOuPadrao();
            toNovaProposta.AgenciaOperador = toLimiteNegociado.AgenciaOperador.LerConteudoOuPadrao();
            toNovaProposta.CodContrato = 0;
            toNovaProposta.NumuniBluSeq = 0;
            toNovaProposta.LimiteDeferido = 0;
            toNovaProposta.LgRegistrado = 0;
            toNovaProposta.AgeContaCorr = toLimiteNegociado.AgeContaCorr.LerConteudoOuPadrao();
            toNovaProposta.EspContaCorr = toLimiteNegociado.EspContaCorr.LerConteudoOuPadrao();
            toNovaProposta.CtaContaCorr = toLimiteNegociado.CtaContaCorr.LerConteudoOuPadrao();
            toNovaProposta.CodTpPerfil = toLimiteNegociado.CodTpPerfil.LerConteudoOuPadrao();
            toNovaProposta.SiglaSistemaOrig = toLimiteNegociado.SiglaSistemaOrig.LerConteudoOuPadrao();
            toNovaProposta.LgCtSugerido = toLimiteNegociado.LgCtSugerido.LerConteudoOuPadrao();
            toNovaProposta.LgCtRegistrado = 0;
            toNovaProposta.DtAssinatAdesao = DateTime.Now;
            toNovaProposta.DtDeferimento = Convert.ToDateTime("0001-01-01");
            toNovaProposta.DtUltImprAdesao = Convert.ToDateTime("0001-01-01");
            toNovaProposta.DtDistribuicao = DateTime.Today;
            toNovaProposta.IndCtrVoltaBya = "S";
            toNovaProposta.IndAssinaturaApp = "N";
            toNovaProposta.IndAssinatConjun = "N";
            toNovaProposta.UltAtualizacao = DateTime.Now;

            if (toLimiteNegociado.LimGlobalNegoc.FoiSetado)
            {
                toNovaProposta.LimGlobalNegoc = toLimiteNegociado.LimGlobalNegoc.LerConteudoOuPadrao();
            }
            if (toLimiteNegociado.LimiteContratado.FoiSetado)
            {
                toNovaProposta.LimiteContratado = toLimiteNegociado.LimiteContratado.LerConteudoOuPadrao();
            }
            if (toLimiteNegociado.LgCtMinSugerido.FoiSetado)
            {
                toNovaProposta.LgCtMinSugerido = toLimiteNegociado.LgCtMinSugerido.LerConteudoOuPadrao();
            }
            if (toLimiteNegociado.LgCtMaxSugerido.FoiSetado)
            {
                toNovaProposta.LgCtMaxSugerido = toLimiteNegociado.LgCtMaxSugerido.LerConteudoOuPadrao();
            }
            if (toLimiteNegociado.LgCtSolicitado.FoiSetado)
            {
                toNovaProposta.LgCtSolicitado = toLimiteNegociado.LgCtSolicitado.LerConteudoOuPadrao();
            }
            if (toLimiteNegociado.LgCtContratado.FoiSetado)
            {
                toNovaProposta.LgCtContratado = toLimiteNegociado.LgCtContratado.LerConteudoOuPadrao();
            }

            if (toProdutoMixPrincipal != null)
            {
                if (toProdutoMixPrincipal.CodTpPerfil.FoiSetado)
                {
                    toNovaProposta.CodTpPerfilMix = toProdutoMixPrincipal.CodTpPerfil.LerConteudoOuPadrao();
                }

                if (toProdutoMixPrincipal.ClassificRisco.FoiSetado)
                {
                    toNovaProposta.ClassifRiscoMix = toProdutoMixPrincipal.ClassificRisco.LerConteudoOuPadrao();
                }
            }

            toNovaProposta.IdPropostaCalc = new CampoOpcional<decimal>(null);
            toNovaProposta.IdContratoBjp = new CampoOpcional<string>(null);
            toNovaProposta.IdProcessoAssin = new CampoOpcional<decimal>(null);
            toNovaProposta.CodPoliticaBov = new CampoOpcional<decimal>(null);

            LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();
            Retorno<Int32> retIncluir = rnLimiteNegociado.Incluir(toNovaProposta);
            if (!retIncluir.OK)
            {
                return this.Infra.RetornarFalha<TOLimiteNegociado>(retIncluir.Mensagem);
            }

            return this.Infra.RetornarSucesso(toNovaProposta, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Inclui as divisões da nova proposta reaproveitando a estrutura da proposta atual.
        /// </summary>
        /// <param name="toPropostaAtiva">Proposta ativa usada como origem das divisoes.</param>
        /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
        /// <returns>Resultado da inclusao das divisoes da nova proposta.</returns>
        protected virtual Retorno<Int32> IncluirDivisoesNovaProposta(TOLimiteNegociado toPropostaAtiva, DateTime dthrNovaProposta)
        {
            Bergs.Ble.Blesdlxn.DivisaoLimNegoc rnDivisaoLimNegoc =
                this.Infra.InstanciarRN<Bergs.Ble.Blesdlxn.DivisaoLimNegoc>();
            if (rnDivisaoLimNegoc == null)
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("Componente Blesdlxn.DivisaoLimNegoc nao encontrado; divisao nao pode ser ignorada."));
            }

            TODivisaoLimNegoc toConsulta = new TODivisaoLimNegoc();
            toConsulta.NumCliente = toPropostaAtiva.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.TipoPessoa = this.ObterTipoPessoaSigla(toPropostaAtiva.TipoPessoa.LerConteudoOuPadrao());
            toConsulta.DthrNegociacaoLg = toPropostaAtiva.DthrNegociacaoLg.LerConteudoOuPadrao();

            Retorno<List<TODivisaoLimNegoc>> retListar = rnDivisaoLimNegoc.Listar(toConsulta, null);
            if (retListar == null)
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("DivisaoLimNegoc.Listar retornou nulo."));
            }
            if (!retListar.OK)
            {
                return this.Infra.RetornarFalha<Int32>(retListar.Mensagem);
            }

            return this.IncluirDivisoesRetornadas(rnDivisaoLimNegoc, retListar, dthrNovaProposta);
        }

        private Retorno<Int32> IncluirDivisoesRetornadas(
            Bergs.Ble.Blesdlxn.DivisaoLimNegoc rnDivisaoLimNegoc,
            Retorno<List<TODivisaoLimNegoc>> retListar,
            DateTime dthrNovaProposta)
        {
            List<TODivisaoLimNegoc> dados = retListar.Dados ?? new List<TODivisaoLimNegoc>();
            foreach (TODivisaoLimNegoc toDivisaoAtual in dados)
            {
                if (toDivisaoAtual == null)
                {
                    continue;
                }

                TODivisaoLimNegoc toNovaDivisao = this.ClonarDivisaoLimNegoc(toDivisaoAtual);
                toNovaDivisao.DthrNegociacaoLg = dthrNovaProposta;
                toNovaDivisao.UltAtualizacao = DateTime.Now;

                Retorno<Int32> retIncluir = rnDivisaoLimNegoc.Incluir(toNovaDivisao);
                if (retIncluir == null)
                {
                    return this.Infra.RetornarFalha<Int32>(
                        new OperacaoRealizadaMensagem("DivisaoLimNegoc.Incluir retornou nulo."));
                }
                if (!retIncluir.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retIncluir.Mensagem);
                }
            }

            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Inclui os produtos ajustados da nova proposta.
        /// </summary>
        /// <param name="listaProdutosNovaProposta">Produtos montados para a nova proposta.</param>
        /// <returns>Resultado da inclusao dos produtos da nova proposta.</returns>
        protected virtual Retorno<Int32> IncluirProdutosNovaProposta(List<TOProdutoLimNegoc> listaProdutosNovaProposta)
        {
            ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<ProdutoLimNegoc>();
            foreach (TOProdutoLimNegoc toProduto in listaProdutosNovaProposta)
            {
                Retorno<Int32> retIncluir = rnProdutoLimNegoc.Incluir(toProduto);
                if (!retIncluir.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retIncluir.Mensagem);
                }
            }

            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>Copia os campos de TOLimiteCalculado preservando os wrappers.</summary>
        private TOLimiteCalculado ClonarLimiteCalculado(TOLimiteCalculado origem)
        {
            TOLimiteCalculado destino = new TOLimiteCalculado();
            if (origem == null)
            {
                return destino;
            }
            destino.DthrCalculoLg = origem.DthrCalculoLg;
            destino.Num2Cliente = origem.Num2Cliente;
            destino.NumCliente = origem.NumCliente;
            destino.TipoPessoa = origem.TipoPessoa;
            destino.AgenciaOperador = origem.AgenciaOperador;
            destino.ClassificRisco = origem.ClassificRisco;
            destino.ClassifRiscoMix = origem.ClassifRiscoMix;
            destino.CodContaMae = origem.CodContaMae;
            destino.CodOperador = origem.CodOperador;
            destino.CodProcesso = origem.CodProcesso;
            destino.CodTpPerfil = origem.CodTpPerfil;
            destino.CodTpPerfilMix = origem.CodTpPerfilMix;
            destino.LimiteGlobalCalc = origem.LimiteGlobalCalc;
            destino.LimiteMaxCalc = origem.LimiteMaxCalc;
            destino.LimiteMinCalc = origem.LimiteMinCalc;
            destino.NcCliente = origem.NcCliente;
            destino.UltAtualizacao = origem.UltAtualizacao;
            destino.LgCtCalc = origem.LgCtCalc;
            destino.LgCtMaxCalc = origem.LgCtMaxCalc;
            destino.LgCtMinCalc = origem.LgCtMinCalc;
            destino.IndCommit = origem.IndCommit;
            return destino;
        }

        /// <summary>Copia os campos do produto preservando seus wrappers e referencias.</summary>
        private TOProdutoLimNegoc ClonarProdutoLimNegoc(TOProdutoLimNegoc origem)
        {
            TOProdutoLimNegoc destino = new TOProdutoLimNegoc();
            if (origem == null)
            {
                return destino;
            }
            destino.NumCliente = origem.NumCliente;
            destino.Num2Cliente = origem.Num2Cliente;
            destino.TipoPessoa = origem.TipoPessoa;
            destino.DthrNegociacaoLg = origem.DthrNegociacaoLg;
            destino.AuxDthrNegociacaoLg = origem.AuxDthrNegociacaoLg;
            destino.TipoProdCred = origem.TipoProdCred;
            destino.CodProdCred = origem.CodProdCred;
            destino.LimiteProdCred = origem.LimiteProdCred;
            destino.PercUtilizDistr = origem.PercUtilizDistr;
            destino.SitProduto = origem.SitProduto;
            destino.IndStatusBya = origem.IndStatusBya;
            destino.UltAtualizacao = origem.UltAtualizacao;
            destino.AuxUltAtualizacao = origem.AuxUltAtualizacao;
            destino.LimiteDeferido = origem.LimiteDeferido;
            destino.LimiteContratado = origem.LimiteContratado;
            destino.VlrNegociado = origem.VlrNegociado;
            destino.VlrDeferido = origem.VlrDeferido;
            destino.VlrContratado = origem.VlrContratado;
            destino.VlrUtilizado = origem.VlrUtilizado;
            destino.CodLg = origem.CodLg;
            destino.VlrRegistrado = origem.VlrRegistrado;
            destino.TaxaNegoc = origem.TaxaNegoc;
            destino.PercAmortNegoc = origem.PercAmortNegoc;
            destino.PrazoNegoc = origem.PrazoNegoc;
            destino.UnidadeNegoc = origem.UnidadeNegoc;
            destino.DtEncerramento = origem.DtEncerramento;
            destino.CodOperadorEnc = origem.CodOperadorEnc;
            destino.CodEncerramento = origem.CodEncerramento;
            destino.EctProduto = origem.EctProduto;
            destino.DiaVcto = origem.DiaVcto;
            destino.CodPlanoTarifa = origem.CodPlanoTarifa;
            destino.IdOperacaoBju = origem.IdOperacaoBju;
            destino.IndLimiteCanal = origem.IndLimiteCanal;
            destino.IndValorBpv = origem.IndValorBpv;
            destino.CartoesCredito = origem.CartoesCredito;
            destino.SitDeferimento = origem.SitDeferimento;
            destino.DescrEncerramento = origem.DescrEncerramento;
            destino.IndValidaSaldo = origem.IndValidaSaldo;
            destino.IndAutorizaBxf = origem.IndAutorizaBxf;
            return destino;
        }

        /// <summary>Copia os campos do contrato TOLimiteNegociado, preservando os wrappers.</summary>
        private TOLimiteNegociado ClonarLimiteNegociado(TOLimiteNegociado origem)
        {
            TOLimiteNegociado destino = new TOLimiteNegociado();
            if (origem == null)
            {
                return destino;
            }
            destino.DthrNegociacaoLg = origem.DthrNegociacaoLg;
            destino.Num2Cliente = origem.Num2Cliente;
            destino.NumCliente = origem.NumCliente;
            destino.TipoPessoa = origem.TipoPessoa;
            destino.AgenciaOperador = origem.AgenciaOperador;
            destino.AgeContaCorr = origem.AgeContaCorr;
            destino.ClassificRisco = origem.ClassificRisco;
            destino.ClassifRiscoMix = origem.ClassifRiscoMix;
            destino.CodAlcada = origem.CodAlcada;
            destino.CodContaMae = origem.CodContaMae;
            destino.CodContrato = origem.CodContrato;
            destino.CodOperador = origem.CodOperador;
            destino.CodTpPerfil = origem.CodTpPerfil;
            destino.CodTpPerfilMix = origem.CodTpPerfilMix;
            destino.CtaContaCorr = origem.CtaContaCorr;
            destino.DthrCalculoLg = origem.DthrCalculoLg;
            destino.DthrCalculoLgChar = origem.DthrCalculoLgChar;
            destino.DtUltImprAdesao = origem.DtUltImprAdesao;
            destino.EspContaCorr = origem.EspContaCorr;
            destino.IndCliEspecial = origem.IndCliEspecial;
            destino.IndCtrVoltaBya = origem.IndCtrVoltaBya;
            destino.IndPossuiStatus = origem.IndPossuiStatus;
            destino.LimiteContratado = origem.LimiteContratado;
            destino.LimiteDeferido = origem.LimiteDeferido;
            destino.LimiteGlobalCalc = origem.LimiteGlobalCalc;
            destino.LimiteMaxCalc = origem.LimiteMaxCalc;
            destino.LimiteMinCalc = origem.LimiteMinCalc;
            destino.LimGlobalNegoc = origem.LimGlobalNegoc;
            destino.NcCliente = origem.NcCliente;
            destino.NumuniBluSeq = origem.NumuniBluSeq;
            destino.SiglaSistemaOrig = origem.SiglaSistemaOrig;
            destino.SitDeferimento = origem.SitDeferimento;
            destino.SitNegociacao = origem.SitNegociacao;
            destino.TipoConcessao = origem.TipoConcessao;
            destino.TipoEnquadramento = origem.TipoEnquadramento;
            destino.UltAtualizacao = origem.UltAtualizacao;
            destino.LgCtMaxSugerido = origem.LgCtMaxSugerido;
            destino.LgCtMinSugerido = origem.LgCtMinSugerido;
            destino.LgCtSugerido = origem.LgCtSugerido;
            destino.LgCtSolicitado = origem.LgCtSolicitado;
            destino.LgCtDeferido = origem.LgCtDeferido;
            destino.LgCtContratado = origem.LgCtContratado;
            destino.LgCtRegistrado = origem.LgCtRegistrado;
            destino.LgRegistrado = origem.LgRegistrado;
            destino.CharDthrNegociacaoLg = origem.CharDthrNegociacaoLg;
            destino.CharUltAtualizacao = origem.CharUltAtualizacao;
            destino.CodOperadorEnc = origem.CodOperadorEnc;
            destino.DtAssinatAdesao = origem.DtAssinatAdesao;
            destino.DtDeferimento = origem.DtDeferimento;
            destino.DtDistribuicao = origem.DtDistribuicao;
            destino.DtEncerramento = origem.DtEncerramento;
            destino.PercVariacaoLg = origem.PercVariacaoLg;
            destino.AgeConcessao = origem.AgeConcessao;
            destino.EspConcessao = origem.EspConcessao;
            destino.CtaConcessao = origem.CtaConcessao;
            destino.IdPropostaCalc = origem.IdPropostaCalc;
            destino.IdDeferimento = origem.IdDeferimento;
            destino.IdContratoBjp = origem.IdContratoBjp;
            destino.OrigemChamada = origem.OrigemChamada;
            destino.IndLgCartao = origem.IndLgCartao;
            destino.CodOperadorAssin = origem.CodOperadorAssin;
            destino.CodOperadorReg = origem.CodOperadorReg;
            destino.DthrRegAutomatic = origem.DthrRegAutomatic;
            destino.CodCliente = origem.CodCliente;
            destino.IdPropostaBle = origem.IdPropostaBle;
            destino.Contratado = origem.Contratado;
            destino.ListaCartoesPlasticos = origem.ListaCartoesPlasticos;
            destino.NumSistLimite = origem.NumSistLimite;
            destino.NumUnicoCredito = origem.NumUnicoCredito;
            destino.IndAssinaturaApp = origem.IndAssinaturaApp;
            destino.IdProcessoAssin = origem.IdProcessoAssin;
            destino.IndAssinatConjun = origem.IndAssinatConjun;
            destino.SistemaOrigem = origem.SistemaOrigem;
            destino.GravaLogHTT = origem.GravaLogHTT;
            destino.IdContratoBxf = origem.IdContratoBxf;
            destino.CodPoliticaBov = origem.CodPoliticaBov;
            destino.DataConcessao = origem.DataConcessao;
            destino.DataEncerramento = origem.DataEncerramento;
            destino.DtEncerramentoString = origem.DtEncerramentoString;
            destino.DataPesquisaIni = origem.DataPesquisaIni;
            destino.DataPesquisaFim = origem.DataPesquisaFim;
            destino.NomeCliente = origem.NomeCliente;
            destino.CodProcessoBya = origem.CodProcessoBya;
            destino.TipoPesquisaSituacaoNegociacao = origem.TipoPesquisaSituacaoNegociacao;
            destino.TipoPesquisaOrigem = origem.TipoPesquisaOrigem;
            destino.IndObterClienteProcBya = origem.IndObterClienteProcBya;
            destino.ClienteProcBya = origem.ClienteProcBya;
            destino.AssinaturaDigital = origem.AssinaturaDigital;
            destino.IdContratoBcg = origem.IdContratoBcg;
            destino.CssId = origem.CssId;
            return destino;
        }

        /// <summary>Copia os campos de TODivisaoLimNegoc preservando os wrappers.</summary>
        private TODivisaoLimNegoc ClonarDivisaoLimNegoc(TODivisaoLimNegoc origem)
        {
            TODivisaoLimNegoc destino = new TODivisaoLimNegoc();
            if (origem == null)
            {
                return destino;
            }
            destino.DthrNegociacaoLg = origem.DthrNegociacaoLg;
            destino.Num2Cliente = origem.Num2Cliente;
            destino.NumCliente = origem.NumCliente;
            destino.TipoPessoa = origem.TipoPessoa;
            destino.TipoProdCred = origem.TipoProdCred;
            destino.ClassificRisco = origem.ClassificRisco;
            destino.CodContaMae = origem.CodContaMae;
            destino.LimiteContratado = origem.LimiteContratado;
            destino.LimiteDeferido = origem.LimiteDeferido;
            destino.LimiteDivisaoLg = origem.LimiteDivisaoLg;
            destino.PercUtilizDiv = origem.PercUtilizDiv;
            destino.UltAtualizacao = origem.UltAtualizacao;
            destino.CodLg = origem.CodLg;
            destino.VlrPmtContrato = origem.VlrPmtContrato;
            return destino;
        }

        /// <summary>
        /// Gera o numero unico de credito no padrao esperado pelo escopo.
        /// </summary>
        private String GerarNumUnicoCredito(DateTime dthrNovaProposta, Int32 numCliente)
        {
            return dthrNovaProposta.ToString("yyyyMMddHHmmss").Substring(0, 13) +
                   numCliente.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Obtém o CPF sem formatacao para chamadas de taxa.
        /// </summary>
        private String ObterCpfSemFormatacao(TOLimiteNegociado toLimiteNegociado)
        {
            return String.Concat(
                toLimiteNegociado.NumCliente.LerConteudoOuPadrao().ToString().PadLeft(9, '0'),
                toLimiteNegociado.NcCliente.LerConteudoOuPadrao().ToString().PadLeft(2, '0'));
        }

        /// <summary>Aceita COD_CLIENTE da historia e preserva a entrada legada NumCliente/NcCliente.</summary>
        private Retorno<Int32> PrepararIdentificacaoEntrada(TOLimiteNegociado entrada)
        {
            if (entrada == null || !entrada.CodCliente.FoiSetado)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            object valor = entrada.CodCliente.LerConteudoOuPadrao();
            if (valor == null)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            String cpf = Convert.ToString(valor, CultureInfo.InvariantCulture).Trim();
            if (cpf.Length == 14 && cpf.StartsWith("000", StringComparison.Ordinal))
            {
                cpf = cpf.Substring(3);
            }
            if (cpf.Length == 0 || cpf.Length > 11 || cpf.Any(c => c < '0' || c > '9'))
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem(
                        "COD_CLIENTE deve conter CPF numerico de ate 11 digitos ou 14 com prefixo 000."));
            }
            cpf = cpf.PadLeft(11, '0');
            Int32 numero = Int32.Parse(cpf.Substring(0, 9), CultureInfo.InvariantCulture);
            Int16 nc = Int16.Parse(cpf.Substring(9, 2), CultureInfo.InvariantCulture);
            if ((entrada.NumCliente.FoiSetado && entrada.NumCliente.LerConteudoOuPadrao() != numero) ||
                (entrada.NcCliente.FoiSetado && entrada.NcCliente.LerConteudoOuPadrao() != nc))
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("COD_CLIENTE diverge de NUM_CLIENTE/NC_CLIENTE."));
            }
            entrada.NumCliente = numero;
            entrada.NcCliente = nc;
            entrada.Num2Cliente = 0;
            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        private Decimal ObterNovoValorCartao(TOLimiteNegociado entrada)
        {
            // O contrato TOLimiteNegociado recebido expoe LimGlobalNegoc, nao VlrNegociado.
            return entrada.LimGlobalNegoc.LerConteudoOuPadrao();
        }

        /// <summary>
        /// Converte o enum de tipo de pessoa para a sigla persistida na base.
        /// </summary>
        private String ObterTipoPessoaSigla(TiposPessoa tipoPessoa)
        {
            return tipoPessoa == TiposPessoa.Fisica ? "F" : "J";
        }

        /// <summary>
        /// Atualiza os dados do processo BYA retornado para reaproveitamento no restante do fluxo.
        /// </summary>
        /// <param name="toLimiteNegociado">Entrada original do servico.</param>
        /// <param name="toClienteProcBya">Processo retornado pela inclusao no BYA.</param>
        private void AtualizarDadosProcessoByaRetornado(TOLimiteNegociado toLimiteNegociado, TOClienteProcBya toClienteProcBya)
        {
            if (toClienteProcBya.DthrInicioProc.FoiSetado)
            {
                toLimiteNegociado.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc.LerConteudoOuPadrao();
            }

            if (toClienteProcBya.NomeCliente.FoiSetado)
            {
                toLimiteNegociado.NomeCliente = toClienteProcBya.NomeCliente.LerConteudoOuPadrao();
            }

            if (toClienteProcBya.CodTpPerfil.FoiSetado)
            {
                toLimiteNegociado.CodTpPerfil = toClienteProcBya.CodTpPerfil.LerConteudoOuPadrao();
            }

            if (toClienteProcBya.ClassificRisco.FoiSetado)
            {
                toLimiteNegociado.ClassificRisco = toClienteProcBya.ClassificRisco.LerConteudoOuPadrao();
            }
        }

        /// <summary>
        /// Inclui os dados de produtos e campos no processo BYA.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados gerais da proposta.</param>
        /// <param name="listaProdutosContratados">Produtos contratados retornados pela proposta ativa.</param>
        /// <param name="toClienteProcBya">Processo BYA retornado apos a inclusao.</param>
        /// <param name="rnComunicacao">Componente de comunicacao com o BYA.</param>
        /// <param name="rnTradutorBya">Tradutor do fluxo para objetos BYA.</param>
        /// <returns>Resultado da inclusao dos dados do BYA.</returns>
        protected virtual Retorno<Int32> IncluirDadosProdutosBya(
            TOLimiteNegociado toLimiteNegociado,
            List<TOProdutoLimNegoc> listaProdutosContratados,
            TOClienteProcBya toClienteProcBya,
            Bergs.Ble.Blesexxn.Comunicacao rnComunicacao,
            TradutorBya rnTradutorBya)
        {
            if (listaProdutosContratados == null || listaProdutosContratados.Count == 0)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            Int16 sequenciaProdCred = 1;
            foreach (TOProdutoLimNegoc toProdutoLimNegoc in listaProdutosContratados)
            {
                if (!this.ProdutoDeveSerEnviadoParaBya(toProdutoLimNegoc))
                {
                    continue;
                }

                Retorno<TOClienteProdBya> retTraduzirProduto =
                    rnTradutorBya.ConverterTOProdutoLimNegocParaTOClienteProdBya(
                        toLimiteNegociado,
                        toClienteProcBya,
                        toProdutoLimNegoc,
                        sequenciaProdCred);

                if (!retTraduzirProduto.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retTraduzirProduto.Mensagem);
                }
                TOClienteProdBya toClienteProdBya = retTraduzirProduto.Dados;

                var retIncluirProduto = rnComunicacao.ByaClienteProdutoIncluir(toClienteProdBya);
                if (retIncluirProduto == null)
                {
                    return this.Infra.RetornarFalha<Int32>(
                        new OperacaoRealizadaMensagem("ByaClienteProdutoIncluir retornou nulo."));
                }
                if (!retIncluirProduto.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retIncluirProduto.Mensagem ??
                        new OperacaoRealizadaMensagem("Falha na inclusao BYA sem mensagem detalhada."));
                }

                Retorno<List<TOClienteCampoBya>> retTraduzirCampos =
                    rnTradutorBya.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(
                        toLimiteNegociado,
                        toProdutoLimNegoc);

                if (!retTraduzirCampos.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retTraduzirCampos.Mensagem);
                }
                List<TOClienteCampoBya> listaCampos = retTraduzirCampos.Dados;

                foreach (TOClienteCampoBya toClienteCampoBya in listaCampos)
                {
                    var retIncluirCampo = rnComunicacao.ByaClienteCampoIncluir(toClienteCampoBya);
                    if (retIncluirCampo == null)
                    {
                        return this.Infra.RetornarFalha<Int32>(
                            new OperacaoRealizadaMensagem("ByaClienteCampoIncluir retornou nulo."));
                    }
                    if (!retIncluirCampo.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retIncluirCampo.Mensagem ??
                            new OperacaoRealizadaMensagem("Falha na inclusao BYA sem mensagem detalhada."));
                    }
                }

                sequenciaProdCred++;
            }

            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Verifica se o produto deve ser enviado ao BYA conforme o escopo da alteracao.
        /// </summary>
        /// <param name="toProdutoLimNegoc">Produto da proposta ativa.</param>
        /// <returns>Indicador de envio do produto para o BYA.</returns>
        private Boolean ProdutoDeveSerEnviadoParaBya(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            if (toProdutoLimNegoc == null || !toProdutoLimNegoc.CodProdCred.FoiSetado)
            {
                return false;
            }

            Int16 codProdCred = toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao();
            return codProdCred == 1 || codProdCred == 2 || codProdCred == 3 || codProdCred == 31;
        }

        /// <summary>
        /// Carrega nome do cliente e indicador de cliente especial para o fluxo BYA.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados da alteracao que receberao os complementos do cliente.</param>
        protected virtual Retorno<Int32> CarregarDadosComplementaresCliente(TOLimiteNegociado toLimiteNegociado)
        {
            Retorno<Int32> retNomeCliente = this.CarregarNomeCliente(toLimiteNegociado);
            if (!retNomeCliente.OK)
            {
                return retNomeCliente;
            }
            this.CarregarIndicadorClienteEspecial(toLimiteNegociado);
            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Busca o nome do cliente no componente de rotinas genericas, quando disponivel no ambiente.
        /// </summary>
        private Retorno<Int32> CarregarNomeCliente(TOLimiteNegociado toLimiteNegociado)
        {
            if (toLimiteNegociado.NomeCliente.FoiSetado)
            {
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            Bergs.Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas =
                this.Infra.InstanciarRN<Bergs.Ble.Blesrgxn.RotinasGenericas>();
            if (rnRotinasGenericas == null)
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("RotinasGenericas indisponivel para obter NomeCliente."));
            }

            Bergs.Ble.Blebtgxn.Gerenciador.TOCliente toCliente =
                new Bergs.Ble.Blebtgxn.Gerenciador.TOCliente();
            toCliente.NumCliente = Convert.ToInt32(toLimiteNegociado.NumCliente.LerConteudoOuPadrao());
            toCliente.Num2Cliente = (Int16)0;
            toCliente.TipoPessoa = Bergs.Ble.Blebtgxn.TiposPessoa.Fisica;
            toCliente.NcCliente = Convert.ToInt16(toLimiteNegociado.NcCliente.LerConteudoOuPadrao());

            Retorno<Bergs.Ble.Blebtgxn.Gerenciador.TOCliente> retorno =
                rnRotinasGenericas.NomeCliente(toCliente);
            if (retorno == null)
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("NomeCliente retornou nulo."));
            }
            if (!retorno.OK)
            {
                return this.Infra.RetornarFalha<Int32>(
                    retorno.Mensagem ??
                    new OperacaoRealizadaMensagem("NomeCliente retornou falha sem mensagem detalhada."));
            }
            if (retorno.Dados != null &&
                retorno.Dados.NomeCliente.FoiSetado &&
                retorno.Dados.NomeCliente.TemConteudo)
            {
                toLimiteNegociado.NomeCliente = retorno.Dados.NomeCliente.LerConteudoOuPadrao();
            }
            else
            {
                return this.Infra.RetornarFalha<Int32>(
                    new OperacaoRealizadaMensagem("NomeCliente nao retornou nome."));
            }
            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Busca o indicador de cliente especial no componente de rotinas BRM, quando disponivel no ambiente.
        /// </summary>
        private void CarregarIndicadorClienteEspecial(TOLimiteNegociado toLimiteNegociado)
        {
            if (toLimiteNegociado.IndCliEspecial.FoiSetado)
            {
                return;
            }

            Bergs.Ble.Blesmpxn.Rotinas rnRotinas =
                this.Infra.InstanciarRN<Bergs.Ble.Blesmpxn.Rotinas>();
            if (rnRotinas == null)
            {
                toLimiteNegociado.IndCliEspecial = "N";
                return;
            }

            TOMixProdutosPF toMixProdutosPf = new TOMixProdutosPF();
            toMixProdutosPf.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
            toMixProdutosPf.Num2Cliente = (Int16)0;
            toMixProdutosPf.TipoPessoa = TiposPessoa.Fisica;
            toMixProdutosPf.NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao();

            var retorno = rnRotinas.BmiClienteEspecial(toMixProdutosPf);
            if (retorno == null || !retorno.OK)
            {
                toLimiteNegociado.IndCliEspecial = "N";
                return;
            }

            Int64 quantidade = Convert.ToInt64(retorno.Dados);
            toLimiteNegociado.IndCliEspecial = quantidade > 0 ? "S" : "N";
        }

        /// <summary>
        /// Consulta os produtos do Mix conforme perfil e risco para uso no restante do fluxo.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada usados como filtro da consulta Mix.</param>
        /// <returns>Lista de produtos Mix encontrados para perfil e risco.</returns>
        protected virtual Retorno<List<TOProdCredito>> ListarProdutosMixPorPerfilERisco(
            TOLimiteNegociado toLimiteNegociado)
        {
            Bergs.Ble.Blespcxn.ProdCredito rnProdCredito =
                this.Infra.InstanciarRN<Bergs.Ble.Blespcxn.ProdCredito>();
            if (rnProdCredito == null)
            {
                return this.Infra.RetornarFalha<List<TOProdCredito>>(
                    new OperacaoRealizadaMensagem(
                        "Componente Blespcxn.ProdCredito nao encontrado para consultar Mix."));
            }

            TOListarProdMix toListarProdMix = new TOListarProdMix();
            toListarProdMix.CodContaMae = toLimiteNegociado.CodContaMae.LerConteudoOuPadrao();
            toListarProdMix.CodTpPerfil = toLimiteNegociado.CodTpPerfil.LerConteudoOuPadrao();
            toListarProdMix.ClassificRisco = toLimiteNegociado.ClassificRisco.LerConteudoOuPadrao();

            Retorno<List<TOListarProdMix>> retorno = rnProdCredito.ListarProdMix_MM4(toListarProdMix);
            return this.NormalizarProdutosMix(retorno);
        }

        /// <summary>
        /// Atualiza os produtos contratados com dados do Mix quando encontrados.
        /// </summary>
        private void AtualizarProdutosComDadosMix(
            List<TOProdutoLimNegoc> listaProdutosContratados,
            List<TOProdCredito> listaProdutosMix)
        {
            if (listaProdutosContratados == null || listaProdutosMix == null || listaProdutosMix.Count == 0)
            {
                return;
            }

            Dictionary<Int16, TOProdCredito> mixPorProduto = listaProdutosMix
                .Where(item => item != null && item.CodProdCred.FoiSetado)
                .GroupBy(item => Convert.ToInt16(item.CodProdCred.LerConteudoOuPadrao()))
                .ToDictionary(item => item.Key, item => item.First());

            foreach (TOProdutoLimNegoc toProduto in listaProdutosContratados)
            {
                if (toProduto == null || !toProduto.CodProdCred.FoiSetado)
                {
                    continue;
                }

                Int16 codProdCred = toProduto.CodProdCred.LerConteudoOuPadrao();
                if (!mixPorProduto.ContainsKey(codProdCred))
                {
                    continue;
                }

                TOProdCredito toProdMix = mixPorProduto[codProdCred];
                if (!toProduto.PercAmortNegoc.FoiSetado && toProdMix.PercAmortizacao.FoiSetado)
                {
                    toProduto.PercAmortNegoc = toProdMix.PercAmortizacao.LerConteudoOuPadrao();
                }

                if (!toProduto.PrazoNegoc.FoiSetado && toProdMix.PrazoPadrao.FoiSetado)
                {
                    toProduto.PrazoNegoc = toProdMix.PrazoPadrao.LerConteudoOuPadrao();
                }

                if (!toProduto.UnidadeNegoc.FoiSetado && toProdMix.UnidadePrazo.FoiSetado)
                {
                    toProduto.UnidadeNegoc = toProdMix.UnidadePrazo.LerConteudoOuPadrao();
                }
            }
        }

        /// <summary>
        /// Normaliza o retorno tipado do metodo ListarProdMix_MM4 para TOProdCredito.
        /// </summary>
        private Retorno<List<TOProdCredito>> NormalizarProdutosMix(
            Retorno<List<TOListarProdMix>> retorno)
        {
            List<TOProdCredito> lista = new List<TOProdCredito>();
            if (retorno == null || !retorno.OK)
            {
                return this.Infra.RetornarFalha<List<TOProdCredito>>(
                    retorno == null || retorno.Mensagem == null
                        ? new OperacaoRealizadaMensagem("Falha em ListarProdMix_MM4 sem mensagem detalhada.")
                        : retorno.Mensagem);
            }

            List<TOListarProdMix> itens = retorno.Dados;
            if (itens == null)
            {
                return this.Infra.RetornarSucesso<List<TOProdCredito>>(
                    lista,
                    new OperacaoRealizadaMensagem());
            }

            foreach (TOListarProdMix item in itens)
            {
                TOProdCredito toProdCredito = this.MapearParaTOProdCredito(item);
                if (toProdCredito != null)
                {
                    lista.Add(toProdCredito);
                }
            }

            return this.Infra.RetornarSucesso<List<TOProdCredito>>(
                lista,
                new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Mapeia um item tipado retornado pelo Mix para o TO local de produto de credito.
        /// </summary>
        private TOProdCredito MapearParaTOProdCredito(TOListarProdMix origem)
        {
            if (origem == null)
            {
                return null;
            }

            TOProdCredito destino = new TOProdCredito();
            if (origem.CodProdCred.FoiSetado)
            {
                destino.CodProdCred = origem.CodProdCred.LerConteudoOuPadrao();
            }
            if (origem.CodContaMae.FoiSetado && !String.IsNullOrEmpty(origem.CodContaMae.LerConteudoOuPadrao()))
            {
                destino.CodContaMae = origem.CodContaMae.LerConteudoOuPadrao();
            }
            if (origem.CodTpPerfil.FoiSetado)
            {
                destino.CodTpPerfil = origem.CodTpPerfil.LerConteudoOuPadrao();
            }
            if (origem.ClassificRisco.FoiSetado)
            {
                destino.ClassificRisco = origem.ClassificRisco.LerConteudoOuPadrao();
            }
            // Os nomes Mix do retorno prevalecem sobre os campos de perfil/risco de entrada.
            if (origem.CodTpPerfilMix.FoiSetado)
            {
                destino.CodTpPerfil = origem.CodTpPerfilMix.LerConteudoOuPadrao();
            }
            if (origem.ClassifRiscoMix.FoiSetado)
            {
                destino.ClassificRisco = Convert.ToInt16(origem.ClassifRiscoMix.LerConteudoOuPadrao().ToString(CultureInfo.InvariantCulture));
            }
            if (origem.TipoProdCred.FoiSetado && !String.IsNullOrEmpty(origem.TipoProdCred.LerConteudoOuPadrao()))
            {
                destino.TipoProdCred = origem.TipoProdCred.LerConteudoOuPadrao();
            }
            if (origem.PercAmortizacao.FoiSetado)
            {
                destino.PercAmortizacao = origem.PercAmortizacao.LerConteudoOuPadrao();
            }
            if (origem.PrazoPadrao.FoiSetado)
            {
                destino.PrazoPadrao = origem.PrazoPadrao.LerConteudoOuPadrao();
            }
            if (origem.UnidadePrazo.FoiSetado && !String.IsNullOrEmpty(origem.UnidadePrazo.LerConteudoOuPadrao()))
            {
                destino.UnidadePrazo = origem.UnidadePrazo.LerConteudoOuPadrao();
            }
            return destino;
        }
    }
}



