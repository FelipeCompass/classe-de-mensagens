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

namespace Bergs.Ble.Blessexn
{
    /// <summary>
    /// Encerramento do produto cartao de credito em um limite PF sem atualizacao no canal.
    /// </summary>
    public class EncerramentoDeLimitesCartaoMixPF : AplicacaoRegraNegocio
    {
        // TOProdutoLimNegoc espera o codigo de uma letra, nao o nome do enum.
        private const String TIPO_PESSOA_FISICA_PRODUTO = "F";
        /// <summary>
        /// Encerra o produto cartao de credito de uma concessao sem acionar o BSS.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados da concessao.</param>
        /// <returns>Resultado do processamento.</returns>
        public virtual Retorno<Int32> EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(TOLimiteNegociado toLimiteNegociado)
        {
            String etapa = "ValidarCamposObrigatorios";
            String correlacao = Guid.NewGuid().ToString("N");
            try
            {
                Retorno<Int32> retCampos = this.ValidarCamposObrigatorios(toLimiteNegociado);
                if (!retCampos.OK)
                {
                    this.LogarEtapaEncerramento(correlacao, etapa, "OK=false; " + retCampos.Mensagem.ParaOperador);
                    return retCampos;
                }

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    etapa = "PopularConsultaPropostaAtiva";
                    TOLimiteNegociado toConsulta = this.PopularConsultaPropostaAtiva(toLimiteNegociado);

                    LimiteNegociadoGerenciar rnGerenciar = this.Infra.InstanciarRN<LimiteNegociadoGerenciar>();
                    etapa = "ObterPropostaAtiva";
                    Retorno<TOLimiteNegociado> retPropostaAtiva = rnGerenciar.ObterPropostaAtiva(toConsulta);
                    this.LogarEtapaEncerramento(correlacao, etapa, "OK=" + retPropostaAtiva.OK + "; " +
                        (retPropostaAtiva.Mensagem == null ? String.Empty : retPropostaAtiva.Mensagem.ParaOperador));

                    if (!retPropostaAtiva.OK || !this.TemPropostaAtiva(retPropostaAtiva.Dados))
                    {
                        return this.Infra.RetornarSucesso<Int32>(
                            1,
                            new Bergs.Ble.Blesmsxn.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado)));
                    }

                    TOLimiteNegociado toPropostaAtiva = retPropostaAtiva.Dados;
                    ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<ProdutoLimNegoc>();

                    etapa = "PopularConsultaProdutoCartaoAtivo";
                    TOProdutoLimNegoc toConsultaProduto = this.PopularConsultaProdutoCartaoAtivo(toPropostaAtiva);
                    etapa = "ListarCartaoAtivo";
                    this.LogarEtapaEncerramento(correlacao, etapa,
                        "TipoPessoaProposta=" + toPropostaAtiva.TipoPessoa.LerConteudoOuPadrao().ToString() +
                        "; " + this.DescreverTipoPessoaProduto(toConsultaProduto));
                    Retorno<List<TOProdutoLimNegoc>> retListarProdutos = rnProdutoLimNegoc.Listar(toConsultaProduto, new TOPaginacao());
                    this.LogarEtapaEncerramento(correlacao, etapa, "OK=" + retListarProdutos.OK + "; " +
                        (retListarProdutos.Mensagem == null ? String.Empty : retListarProdutos.Mensagem.ParaOperador));
                    if (!retListarProdutos.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retListarProdutos.Mensagem);
                    }

                    if (retListarProdutos.Dados == null || retListarProdutos.Dados.Count == 0)
                    {
                        return this.Infra.RetornarSucesso<Int32>(
                            1,
                            new Bergs.Ble.Blesmsxn.Mensagem(this.Infra, 938));
                    }

                    etapa = "PrepararProdutoParaEncerramento";
                    TOProdutoLimNegoc toProdutoAtivo = retListarProdutos.Dados[0];
                    this.PrepararProdutoParaEncerramento(toProdutoAtivo, toLimiteNegociado);

                    etapa = "AlterarProduto";
                    this.LogarEtapaEncerramento(correlacao, etapa,
                        "FoiSetado: NUM_CLIENTE=" + toProdutoAtivo.NumCliente.FoiSetado +
                        "; NUM2_CLIENTE=" + toProdutoAtivo.Num2Cliente.FoiSetado +
                        "; TIPO_PESSOA=" + toProdutoAtivo.TipoPessoa.FoiSetado +
                        "; DTHR_NEGOCIACAO_LG=" + toProdutoAtivo.DthrNegociacaoLg.FoiSetado +
                        "; TIPO_PROD_CRED=" + toProdutoAtivo.TipoProdCred.FoiSetado +
                        "; COD_PROD_CRED=" + toProdutoAtivo.CodProdCred.FoiSetado +
                        "; ULT_ATUALIZACAO=" + toProdutoAtivo.UltAtualizacao.FoiSetado +
                        "; " + this.DescreverTipoPessoaProduto(toProdutoAtivo));
                    Retorno<Int32> retAlterarProduto = rnProdutoLimNegoc.Alterar(toProdutoAtivo);
                    this.LogarEtapaEncerramento(correlacao, etapa, "OK=" + retAlterarProduto.OK + "; " +
                        (retAlterarProduto.Mensagem == null ? String.Empty : retAlterarProduto.Mensagem.ParaOperador));
                    if (!retAlterarProduto.OK)
                    {
                        return retAlterarProduto;
                    }

                    etapa = "ListarProdutosAtivosRestantes";
                    TOProdutoLimNegoc toConsultaProdutosAtivos = this.PopularConsultaProdutosAtivos(toPropostaAtiva);
                    this.LogarEtapaEncerramento(correlacao, etapa,
                        this.DescreverTipoPessoaProduto(toConsultaProdutosAtivos));
                    Retorno<List<TOProdutoLimNegoc>> retListarProdutosAtivos = rnProdutoLimNegoc.Listar(
                        toConsultaProdutosAtivos,
                        new TOPaginacao());
                    this.LogarEtapaEncerramento(correlacao, etapa, "OK=" + retListarProdutosAtivos.OK + "; " +
                        (retListarProdutosAtivos.Mensagem == null ? String.Empty : retListarProdutosAtivos.Mensagem.ParaOperador));
                    if (!retListarProdutosAtivos.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retListarProdutosAtivos.Mensagem);
                    }

                    if (retListarProdutosAtivos.Dados == null || retListarProdutosAtivos.Dados.Count == 0)
                    {
                        etapa = "PrepararConcessaoParaEncerramento";
                        LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();
                        this.PrepararConcessaoParaEncerramento(toPropostaAtiva, toLimiteNegociado);

                        etapa = "AlterarConcessao";
                        this.LogarEtapaEncerramento(correlacao, etapa,
                            "FoiSetado: NUM_CLIENTE=" + toPropostaAtiva.NumCliente.FoiSetado +
                            "; NUM2_CLIENTE=" + toPropostaAtiva.Num2Cliente.FoiSetado +
                            "; TIPO_PESSOA=" + toPropostaAtiva.TipoPessoa.FoiSetado +
                            "; DTHR_NEGOCIACAO_LG=" + toPropostaAtiva.DthrNegociacaoLg.FoiSetado +
                            "; ULT_ATUALIZACAO=" + toPropostaAtiva.UltAtualizacao.FoiSetado);
                        Retorno<Int32> retEncerrarConcessao = rnLimiteNegociado.Alterar(toPropostaAtiva);
                        this.LogarEtapaEncerramento(correlacao, etapa, "OK=" + retEncerrarConcessao.OK + "; " +
                            (retEncerrarConcessao.Mensagem == null ? String.Empty : retEncerrarConcessao.Mensagem.ParaOperador));
                        if (!retEncerrarConcessao.OK)
                        {
                            return retEncerrarConcessao;
                        }
                    }

                    etapa = "EfetivarTransacao";
                    escopo.EfetivarTransacao();
                }

                this.LogarEtapaEncerramento(correlacao, "Fim", "Encerramento concluido");
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem("Encerramento do produto cartao realizado."));
            }
            catch (Exception ex)
            {
                this.LogarEtapaEncerramento(correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Registra a etapa e os campos sem ler o Conteudo de wrappers nao preenchidos.</summary>
        private Retorno<Int32> LogarEtapaEncerramento(String correlacao, String etapa, String detalhe)
        {
            String mensagem = "Diagnostico=BLE-LIMITES-PF-20260910-02; CorrelacaoRN=" + correlacao +
                "; Etapa=" + etapa + "; " + detalhe;
            try
            {
                Blesrgxn.RotinasGenericas rn = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                rn.GravaLogBle("Blessexn_RN_EncerramentoCartao", "EncerrarProdutoCartao", mensagem, String.Empty);
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception erroLog)
            {
                // Encaminha a falha do log ao tratamento da Infra, sem escrita no console.
                return this.Infra.TratarExcecao<Int32>(erroLog);
            }
        }

        /// <summary>Registra o codigo efetivamente enviado no TO de produto.</summary>
        private String DescreverTipoPessoaProduto(TOProdutoLimNegoc produto)
        {
            String tipoPessoa = produto.TipoPessoa.LerConteudoOuPadrao();
            return "TIPO_PESSOA=[" + tipoPessoa + "]; Comprimento=" +
                (tipoPessoa == null ? 0 : tipoPessoa.Length);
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
            if (!toLimiteNegociado.CodOperadorEnc.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_OPERADOR_ENC"));
            }

            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        /// <summary>
        /// Monta o TO de consulta da proposta ativa.
        /// </summary>
        /// <param name="toEntrada">Entrada.</param>
        /// <returns>TO para consulta.</returns>
        private TOLimiteNegociado PopularConsultaPropostaAtiva(TOLimiteNegociado toEntrada)
        {
            TOLimiteNegociado toConsulta = new TOLimiteNegociado();
            toConsulta.NumCliente = toEntrada.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.NcCliente = toEntrada.NcCliente.LerConteudoOuPadrao();
            toConsulta.TipoPessoa = TiposPessoa.Fisica;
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
                   toPropostaAtiva.DthrNegociacaoLg.FoiSetado;
        }

        /// <summary>
        /// Monta o TO de consulta do produto cartao ativo.
        /// </summary>
        /// <param name="toPropostaAtiva">Proposta ativa.</param>
        /// <returns>TO de consulta.</returns>
        private TOProdutoLimNegoc PopularConsultaProdutoCartaoAtivo(TOLimiteNegociado toPropostaAtiva)
        {
            TOProdutoLimNegoc toConsulta = new TOProdutoLimNegoc();
            toConsulta.DthrNegociacaoLg = toPropostaAtiva.DthrNegociacaoLg.LerConteudoOuPadrao();
            toConsulta.NumCliente = toPropostaAtiva.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.TipoPessoa = TIPO_PESSOA_FISICA_PRODUTO;
            toConsulta.CodProdCred = 3;
            toConsulta.SitProduto = "C";
            return toConsulta;
        }

        /// <summary>
        /// Monta o TO de consulta dos produtos ativos apos o encerramento.
        /// </summary>
        /// <param name="toPropostaAtiva">Proposta ativa.</param>
        /// <returns>TO de consulta.</returns>
        private TOProdutoLimNegoc PopularConsultaProdutosAtivos(TOLimiteNegociado toPropostaAtiva)
        {
            TOProdutoLimNegoc toConsulta = new TOProdutoLimNegoc();
            toConsulta.DthrNegociacaoLg = toPropostaAtiva.DthrNegociacaoLg.LerConteudoOuPadrao();
            toConsulta.NumCliente = toPropostaAtiva.NumCliente.LerConteudoOuPadrao();
            toConsulta.Num2Cliente = 0;
            toConsulta.TipoPessoa = TIPO_PESSOA_FISICA_PRODUTO;
            toConsulta.SitProduto = "C";
            return toConsulta;
        }

        /// <summary>
        /// Prepara o produto para encerramento.
        /// </summary>
        /// <param name="toProduto">Produto a ser alterado.</param>
        /// <param name="toEntrada">Entrada do servico.</param>
        private void PrepararProdutoParaEncerramento(TOProdutoLimNegoc toProduto, TOLimiteNegociado toEntrada)
        {
            toProduto.TipoPessoa = TIPO_PESSOA_FISICA_PRODUTO;
            toProduto.TipoProdCred = "R";
            toProduto.CodProdCred = 3;
            toProduto.CodEncerramento = 108;
            toProduto.CodOperadorEnc = toEntrada.CodOperadorEnc.LerConteudoOuPadrao();
            toProduto.DtEncerramento = DateTime.Today;
            toProduto.SitProduto = "E";
        }

        /// <summary>
        /// Prepara a concessao para encerramento.
        /// </summary>
        /// <param name="toPropostaAtiva">Proposta ativa.</param>
        /// <param name="toEntrada">Entrada do servico.</param>
        private void PrepararConcessaoParaEncerramento(TOLimiteNegociado toPropostaAtiva, TOLimiteNegociado toEntrada)
        {
            toPropostaAtiva.CodOperadorEnc = toEntrada.CodOperadorEnc.LerConteudoOuPadrao();
            toPropostaAtiva.DtEncerramento = DateTime.Today;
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

    }
}
