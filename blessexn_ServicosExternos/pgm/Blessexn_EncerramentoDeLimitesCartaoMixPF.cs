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
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Blessexn
{
    /// <summary>
    /// Encerramento do produto cartao de credito em um limite PF sem atualizacao no canal.
    /// </summary>
    public class EncerramentoDeLimitesCartaoMixPF : AplicacaoRegraNegocio
    {
        /// <summary>
        /// Encerra o produto cartao de credito de uma concessao sem acionar o BSS.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados da concessao.</param>
        /// <param name="listaProdutos">Lista de produtos utilizada como retorno auxiliar.</param>
        /// <returns>Resultado do processamento.</returns>
        public virtual Retorno<Int32> EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(
            TOLimiteNegociado toLimiteNegociado,
            List<TOProdutoLimNegoc> listaProdutos)
        {
            try
            {
                Retorno<Int32> retCampos = this.ValidarCamposObrigatorios(toLimiteNegociado);
                if (!retCampos.OK)
                {
                    return retCampos;
                }

                TOLimiteNegociado toConsulta = this.PopularConsultaPropostaAtiva(toLimiteNegociado);

                LimiteNegociadoGerenciar rnGerenciar = this.Infra.InstanciarRN<LimiteNegociadoGerenciar>();
                Retorno<TOLimiteNegociado> retPropostaAtiva = rnGerenciar.ObterPropostaAtiva(toConsulta);

                if (!retPropostaAtiva.OK || retPropostaAtiva.Dados == null || !"S".Equals(retPropostaAtiva.Dados.Contratado.ToString()))
                {
                    return this.Infra.RetornarSucesso<Int32>(
                        1,
                        new Bergs.Ble.Blesmsxn.pgm.Mensagem(this.Infra, 691, this.FormatarCpf(toLimiteNegociado)));
                }

                TOLimiteNegociado toPropostaAtiva = retPropostaAtiva.Dados;
                ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<ProdutoLimNegoc>();

                TOProdutoLimNegoc toConsultaProduto = this.PopularConsultaProdutoCartaoAtivo(toPropostaAtiva);
                Retorno<List<TOProdutoLimNegoc>> retListarProdutos = rnProdutoLimNegoc.Listar(toConsultaProduto, new TOPaginacao());
                if (!retListarProdutos.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retListarProdutos.Mensagem);
                }

                if (retListarProdutos.Dados == null || retListarProdutos.Dados.Count == 0)
                {
                    return this.Infra.RetornarSucesso<Int32>(
                        1,
                        this.CriarMensagemRetorno(938, "Cliente nao possui limite de Cartao de Credito Ativo."));
                }

                this.AtualizarListaProdutos(listaProdutos, retListarProdutos.Dados);

                TOProdutoLimNegoc toProdutoAtivo = retListarProdutos.Dados[0];
                this.PrepararProdutoParaEncerramento(toProdutoAtivo, toLimiteNegociado);

                Retorno<Int32> retAlterarProduto = rnProdutoLimNegoc.Alterar(toProdutoAtivo);
                if (!retAlterarProduto.OK)
                {
                    return retAlterarProduto;
                }

                Retorno<List<TOProdutoLimNegoc>> retListarProdutosAtivos = rnProdutoLimNegoc.Listar(
                    this.PopularConsultaProdutosAtivos(toPropostaAtiva),
                    new TOPaginacao());
                if (!retListarProdutosAtivos.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retListarProdutosAtivos.Mensagem);
                }

                this.AtualizarListaProdutos(listaProdutos, retListarProdutosAtivos.Dados);

                if (retListarProdutosAtivos.Dados == null || retListarProdutosAtivos.Dados.Count == 0)
                {
                    LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();
                    this.PrepararConcessaoParaEncerramento(toPropostaAtiva, toLimiteNegociado);

                    Retorno<Int32> retEncerrarConcessao = rnLimiteNegociado.Alterar(toPropostaAtiva);
                    if (!retEncerrarConcessao.OK)
                    {
                        return retEncerrarConcessao;
                    }
                }

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem("Encerramento do produto cartao realizado."));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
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
            toConsulta.TipoPessoa = toPropostaAtiva.TipoPessoa.LerConteudoOuPadrao();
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
            toConsulta.TipoPessoa = toPropostaAtiva.TipoPessoa.LerConteudoOuPadrao();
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
            toProduto.TipoProdCred = "R";
            toProduto.CodProdCred = 3;
            toProduto.CodEncerramento = 108;
            toProduto.CodOperadorEnc = toEntrada.CodOperadorEnc.LerConteudoOuPadrao();
            toProduto.DtEncerramento = DateTime.Today;
            toProduto.SitProduto = "X";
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
        /// Atualiza a lista auxiliar de produtos.
        /// </summary>
        /// <param name="listaProdutos">Lista de saida.</param>
        /// <param name="produtos">Produtos retornados.</param>
        private void AtualizarListaProdutos(List<TOProdutoLimNegoc> listaProdutos, List<TOProdutoLimNegoc> produtos)
        {
            if (listaProdutos == null)
            {
                return;
            }

            listaProdutos.Clear();

            if (produtos != null)
            {
                listaProdutos.AddRange(produtos);
            }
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
        /// Cria mensagem dinamica ou local de fallback.
        /// </summary>
        /// <param name="identificador">Codigo da mensagem.</param>
        /// <param name="textoPadrao">Texto padrao quando nao houver cadastro.</param>
        /// <returns>Mensagem pronta para retorno.</returns>
        private Mensagem CriarMensagemRetorno(Int16 identificador, String textoPadrao)
        {
            Bergs.Ble.Blesmsxn.pgm.Mensagem mensagem = new Bergs.Ble.Blesmsxn.pgm.Mensagem(this.Infra, identificador);

            if (!"Mensagem nao definida.".Equals(mensagem.ParaOperador, StringComparison.Ordinal))
            {
                return mensagem;
            }

            return new MensagemIdentificada(identificador, textoPadrao);
        }

        /// <summary>
        /// Mensagem simples com identificador explicito.
        /// </summary>
        private sealed class MensagemIdentificada : Mensagem
        {
            private readonly String identificador;
            private readonly String texto;

            public MensagemIdentificada(Int16 identificador, String texto)
            {
                this.identificador = identificador.ToString();
                this.texto = texto;
            }

            public override string Identificador
            {
                get { return this.identificador; }
            }

            public override string ParaOperador
            {
                get { return this.texto; }
            }

            public override string ParaUsuario
            {
                get { return this.texto; }
            }
        }
    }
}
