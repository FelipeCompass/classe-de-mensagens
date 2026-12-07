using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blesplxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Blessexn
{
    public partial class AlteracaoDeLimitesCartaoMixPF
    {
        /// <summary>
        /// Item 13: encerra produtos e proposta anterior dentro da transacao do chamador.
        /// </summary>
        /// <param name="entrada">Dados de entrada da alteracao.</param>
        /// <param name="propostaAnterior">Proposta ativa que sera encerrada.</param>
        /// <param name="produtosAnteriores">Produtos da proposta anterior que serao encerrados.</param>
        /// <returns>Resultado do encerramento da proposta anterior.</returns>
        protected virtual Retorno<Int32> EncerrarPropostaAnterior(
            TOLimiteNegociado entrada,
            TOLimiteNegociado propostaAnterior,
            List<TOProdutoLimNegoc> produtosAnteriores)
        {
            ProdutoLimNegoc rnProduto = this.Infra.InstanciarRN<ProdutoLimNegoc>();
            foreach (TOProdutoLimNegoc produto in produtosAnteriores)
            {
                if (produto == null || !produto.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Produto anterior sem ULT_ATUALIZACAO para encerramento."));
                }

                if (!produto.TipoProdCred.FoiSetado || !produto.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Produto sem TIPO_PROD_CRED ou COD_PROD_CRED."));
                }

                TOProdutoLimNegoc alterar = this.MontarChaveProduto(
                    entrada, propostaAnterior.DthrNegociacaoLg.LerConteudoOuPadrao(), produto);
                alterar.UltAtualizacao = produto.UltAtualizacao.LerConteudoOuPadrao();
                alterar.SitProduto = "E";
                alterar.CodEncerramento = 108;
                alterar.DtEncerramento = DateTime.Now;
                alterar.CodOperadorEnc = entrada.CodOperadorEnc.LerConteudoOuPadrao();
                Retorno<Int32> retorno = rnProduto.Alterar(alterar);
                if (!retorno.OK)
                {
                    return retorno;
                }
            }

            if (!propostaAnterior.UltAtualizacao.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Proposta anterior sem ULT_ATUALIZACAO para encerramento."));
            }

            TOLimiteNegociado alterarProposta = this.MontarChaveProposta(
                entrada, propostaAnterior.DthrNegociacaoLg.LerConteudoOuPadrao());
            alterarProposta.UltAtualizacao = propostaAnterior.UltAtualizacao.LerConteudoOuPadrao();
            alterarProposta.DtEncerramento = DateTime.Now;
            alterarProposta.CodOperadorEnc = entrada.CodOperadorEnc.LerConteudoOuPadrao();
            return this.Infra.InstanciarRN<LimiteNegociado>().Alterar(alterarProposta);
        }

        /// <summary>
        /// Itens 14.1 a 14.3: consulta a versao persistida antes de cada ativacao.
        /// </summary>
        /// <param name="entrada">Dados de entrada da alteracao.</param>
        /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
        /// <param name="produtosNovos">Produtos da nova proposta que serao ativados.</param>
        /// <returns>Resultado da ativacao da nova proposta e seus produtos.</returns>
        protected virtual Retorno<Int32> AtivarNovaPropostaEProdutos(
            TOLimiteNegociado entrada,
            DateTime dthrNovaProposta,
            List<TOProdutoLimNegoc> produtosNovos)
        {
            LimiteNegociado rnLimite = this.Infra.InstanciarRN<LimiteNegociado>();
            Retorno<TOLimiteNegociado> obterProposta = rnLimite.Obter(
                this.MontarChaveProposta(entrada, dthrNovaProposta));
            if (!obterProposta.OK)
            {
                return this.Infra.RetornarFalha<Int32>(obterProposta.Mensagem);
            }
            if (obterProposta.Dados == null || !obterProposta.Dados.UltAtualizacao.FoiSetado)
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Nova proposta sem ULT_ATUALIZACAO apos Obter."));
            }

            TOLimiteNegociado ativarProposta = this.MontarChaveProposta(entrada, dthrNovaProposta);
            ativarProposta.UltAtualizacao = obterProposta.Dados.UltAtualizacao.LerConteudoOuPadrao();
            ativarProposta.SitNegociacao = 2;
            Retorno<Int32> retornoProposta = rnLimite.Alterar(ativarProposta);
            if (!retornoProposta.OK)
            {
                return retornoProposta;
            }

            ProdutoLimNegoc rnProduto = this.Infra.InstanciarRN<ProdutoLimNegoc>();
            foreach (TOProdutoLimNegoc produto in produtosNovos)
            {
                if (produto == null || !produto.SitProduto.FoiSetado ||
                    !"P".Equals(produto.SitProduto.LerConteudoOuPadrao(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!produto.TipoProdCred.FoiSetado || !produto.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Produto sem TIPO_PROD_CRED ou COD_PROD_CRED."));
                }

                Retorno<TOProdutoLimNegoc> obterProduto = rnProduto.Obter(
                    this.MontarChaveProduto(entrada, dthrNovaProposta, produto));
                if (!obterProduto.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(obterProduto.Mensagem);
                }
                if (obterProduto.Dados == null || !obterProduto.Dados.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Novo produto sem ULT_ATUALIZACAO apos Obter."));
                }

                TOProdutoLimNegoc ativarProduto = this.MontarChaveProduto(entrada, dthrNovaProposta, produto);
                ativarProduto.UltAtualizacao = obterProduto.Dados.UltAtualizacao.LerConteudoOuPadrao();
                ativarProduto.SitProduto = "C";
                Retorno<Int32> retornoProduto = rnProduto.Alterar(ativarProduto);
                if (!retornoProduto.OK)
                {
                    return retornoProduto;
                }
            }
            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }

        private TOLimiteNegociado MontarChaveProposta(TOLimiteNegociado entrada, DateTime negociacao)
        {
            TOLimiteNegociado chave = new TOLimiteNegociado();
            chave.NumCliente = entrada.NumCliente.LerConteudoOuPadrao();
            chave.Num2Cliente = 0;
            chave.NcCliente = entrada.NcCliente.LerConteudoOuPadrao();
            chave.TipoPessoa = TiposPessoa.Fisica;
            chave.DthrNegociacaoLg = negociacao;
            return chave;
        }

        private TOProdutoLimNegoc MontarChaveProduto(
            TOLimiteNegociado entrada, DateTime negociacao, TOProdutoLimNegoc produto)
        {
            TOProdutoLimNegoc chave = new TOProdutoLimNegoc();
            chave.NumCliente = entrada.NumCliente.LerConteudoOuPadrao();
            chave.Num2Cliente = 0;
            chave.TipoPessoa = "F";
            chave.DthrNegociacaoLg = negociacao;
            chave.TipoProdCred = produto.TipoProdCred.LerConteudoOuPadrao();
            chave.CodProdCred = produto.CodProdCred.LerConteudoOuPadrao();
            return chave;
        }

        /// <summary>
        /// Item 14.4, obrigatorio mesmo quando o fluxo opcional BYA estiver desabilitado.
        /// </summary>
        /// <param name="entrada">Dados de entrada da alteracao.</param>
        /// <param name="propostaAnterior">Proposta anterior usada para obter o numero unico do credito.</param>
        /// <param name="comunicacao">Componente opcional de comunicacao para chamada BSS.</param>
        /// <returns>Resultado da atualizacao do limite global no BSS.</returns>
        protected virtual Retorno<Int32> AtualizarLimiteGlobalBss(
            TOLimiteNegociado entrada, TOLimiteNegociado propostaAnterior, Bergs.Ble.Blesexxn.Comunicacao comunicacao)
        {
            if (!propostaAnterior.NumUnicoCredito.FoiSetado ||
                String.IsNullOrWhiteSpace(propostaAnterior.NumUnicoCredito.LerConteudoOuPadrao()))
            {
                return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("Proposta anterior sem NUM_UNICO_CREDITO para atualizar o BSS."));
            }

            TOBssLimiteCartao toBss = new TOBssLimiteCartao();
            toBss.CodCliente = Decimal.Parse(this.ObterCpfSemFormatacao(entrada), System.Globalization.CultureInfo.InvariantCulture);
            toBss.TipoPessoa = entrada.TipoPessoa.LerConteudoOuPadrao();
            toBss.NovoLimite = 0L;
            toBss.NumSistLimite = propostaAnterior.NumUnicoCredito.LerConteudoOuPadrao();
            toBss.CodCanalDemanda = EnumCodCanalDemanda.Mobile;
            toBss.AcessaCalculadoraBle = false;
            toBss.CodCanalDemandaEspecifica = (short)27;

            Bergs.Ble.Blesexxn.Comunicacao rn = comunicacao ?? this.Infra.InstanciarRN<Bergs.Ble.Blesexxn.Comunicacao>();
            var retorno = rn.BssAlteraLimiteAutomatico(toBss);
            if (retorno == null)
            {
                return this.Infra.RetornarFalha<Int32>(new OperacaoRealizadaMensagem("BssAlteraLimiteAutomatico retornou nulo."));
            }
            if (!retorno.OK)
            {
                return this.Infra.RetornarFalha<Int32>(retorno.Mensagem ??
                    new OperacaoRealizadaMensagem("Falha na atualizacao BSS sem mensagem detalhada."));
            }
            return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
        }
    }
}
