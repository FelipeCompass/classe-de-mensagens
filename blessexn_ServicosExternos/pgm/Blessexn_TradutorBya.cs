/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - local
* Revisao        - local
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Blessexn
{
    /// <summary>
    /// Tradutor de objetos do fluxo BLE para o processo BYA.
    /// </summary>
    public class TradutorBya : AplicacaoRegraNegocio
    {
        /// <summary>
        /// Converte o limite negociado para consulta de processo BYA em andamento.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada do fluxo.</param>
        /// <returns>TO para consulta no BYA.</returns>
        public virtual Retorno<TOClienteProcBya> ConverterTOLimiteNegociadoParaTOClienteProcByaParaConsulta(TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
                toClienteProcBya.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
                toClienteProcBya.Num2Cliente = 0;
                toClienteProcBya.NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao();
                toClienteProcBya.TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao();
                return this.Infra.RetornarSucesso<TOClienteProcBya>(toClienteProcBya, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOClienteProcBya>(ex);
            }
        }

        /// <summary>
        /// Converte o limite negociado para inclusao de processo no BYA.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada do fluxo.</param>
        /// <param name="dthrProcesso">Data base da nova proposta/processo.</param>
        /// <returns>TO para inclusao no BYA.</returns>
        public virtual Retorno<TOClienteProcBya> ConverterTOLimiteNegociadoParaTOClienteProcByaParaInclusao(TOLimiteNegociado toLimiteNegociado, DateTime dthrProcesso)
        {
            try
            {
                TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
                toClienteProcBya.CodProcesso = 12;
                toClienteProcBya.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
                toClienteProcBya.Num2Cliente = 0;
                toClienteProcBya.NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao();
                toClienteProcBya.TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao();
                toClienteProcBya.DthrInicioProc = dthrProcesso;
                toClienteProcBya.InicioProcesso = dthrProcesso;
                toClienteProcBya.CodOperador = toLimiteNegociado.CodOperador.LerConteudoOuPadrao();
                toClienteProcBya.AgenciaOperador = toLimiteNegociado.AgeContaCorr.LerConteudoOuPadrao();
                toClienteProcBya.SitProcesso = SituacoesProcesso.Ativo;
                toClienteProcBya.ClassificRisco = toLimiteNegociado.ClassificRisco.LerConteudoOuPadrao();
                toClienteProcBya.CodContaMae = "32100081";
                toClienteProcBya.LimiteCalculado = 0;
                toClienteProcBya.LimiteMaxCalc = 0;
                toClienteProcBya.LimiteMinCalc = 0;
                toClienteProcBya.AgeContaCorr = toLimiteNegociado.AgeContaCorr.LerConteudoOuPadrao();
                if (toLimiteNegociado.EspContaCorr.FoiSetado)
                {
                    toClienteProcBya.EspContaCorr = toLimiteNegociado.EspContaCorr.LerConteudoOuPadrao();
                }
                if (toLimiteNegociado.CtaContaCorr.FoiSetado)
                {
                    toClienteProcBya.CtaContaCorr = toLimiteNegociado.CtaContaCorr.LerConteudoOuPadrao();
                }
                toClienteProcBya.DthrGravRisco = dthrProcesso;
                toClienteProcBya.IndValidacao = "0";
                toClienteProcBya.NroDias = 0;
                toClienteProcBya.SequenciaProc = 1;
                toClienteProcBya.SiglaSistemaOrig = toLimiteNegociado.SiglaSistemaOrig.LerConteudoOuPadrao();
                toClienteProcBya.CodTpPerfil = toLimiteNegociado.CodTpPerfil.LerConteudoOuPadrao();
                toClienteProcBya.IndClienteBle = SimNao.Sim;
                toClienteProcBya.IndProcesso = AcoesProcesso.AceitaCancelar;
                toClienteProcBya.TipoCalcLimite = (short)0;
                if (toLimiteNegociado.NomeCliente.FoiSetado)
                {
                    toClienteProcBya.NomeCliente = toLimiteNegociado.NomeCliente.LerConteudoOuPadrao();
                }
                if (toLimiteNegociado.IndCliEspecial.FoiSetado)
                {
                    toClienteProcBya.IndEspecialBrm = toLimiteNegociado.IndCliEspecial.LerConteudoOuPadrao();
                }
                return this.Infra.RetornarSucesso<TOClienteProcBya>(toClienteProcBya, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOClienteProcBya>(ex);
            }
        }

        /// <summary>
        /// Converte um produto contratado para inclusao na tabela BYA.CLIENTE_PRODUTO.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados gerais da proposta.</param>
        /// <param name="toClienteProcBya">Processo BYA previamente incluido.</param>
        /// <param name="toProdutoLimNegoc">Produto contratado da proposta ativa.</param>
        /// <param name="sequenciaProdCred">Sequencia do produto no processo.</param>
        /// <returns>TO para inclusao na tabela BYA.CLIENTE_PRODUTO.</returns>
        public virtual Retorno<TOClienteProdBya> ConverterTOProdutoLimNegocParaTOClienteProdBya(
            TOLimiteNegociado toLimiteNegociado,
            TOClienteProcBya toClienteProcBya,
            TOProdutoLimNegoc toProdutoLimNegoc,
            Int16 sequenciaProdCred)
        {
            try
            {
                TOClienteProdBya toClienteProdBya = new TOClienteProdBya();
                toClienteProdBya.CodProcesso = toClienteProcBya.CodProcesso.LerConteudoOuPadrao();
                toClienteProdBya.CodProdCred = toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao();
                toClienteProdBya.Num2Cliente = 0;
                toClienteProdBya.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
                toClienteProdBya.SeqProdCred = sequenciaProdCred;
                toClienteProdBya.TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao();
                toClienteProdBya.IndStatusProd = this.ObterStatusProdutoBya(toProdutoLimNegoc);
                toClienteProdBya.ProcessaBatch = "N";
                toClienteProdBya.UltAtualizacao = DateTime.Now;
                toClienteProdBya.SeqProcesso = toClienteProcBya.SequenciaProc.LerConteudoOuPadrao();
                toClienteProdBya.SeqProduto = 0;
                toClienteProdBya.NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao();
                return this.Infra.RetornarSucesso<TOClienteProdBya>(toClienteProdBya, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOClienteProdBya>(ex);
            }
        }

        /// <summary>
        /// Converte um produto contratado para os campos BYA correspondentes.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados gerais da proposta.</param>
        /// <param name="toProdutoLimNegoc">Produto contratado da proposta ativa.</param>
        /// <returns>Lista de campos para inclusao na tabela BYA.CLIENTE_CAMPO.</returns>
        public virtual Retorno<List<TOClienteCampoBya>> ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(
            TOLimiteNegociado toLimiteNegociado,
            TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                if (!toProdutoLimNegoc.VlrContratado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOClienteCampoBya>>(new CampoObrigatorioMensagem("VLR_CONTRATADO"));
                }
                List<TOClienteCampoBya> lista = new List<TOClienteCampoBya>();

                lista.Add(this.CriarClienteCampoBya(
                    toLimiteNegociado,
                    toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao(),
                    10,
                    toProdutoLimNegoc.VlrUtilizado.LerConteudoOuPadrao().ToString("0.00")));

                lista.Add(this.CriarClienteCampoBya(
                    toLimiteNegociado,
                    toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao(),
                    20,
                    this.ObterValorLimiteBya(toProdutoLimNegoc)));

                if (toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao() == 1 &&
                    toProdutoLimNegoc.EctProduto.FoiSetado)
                {
                    lista.Add(this.CriarClienteCampoBya(
                        toLimiteNegociado,
                        toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao(),
                        1,
                        toProdutoLimNegoc.EctProduto.LerConteudoOuPadrao().ToString()));
                }

                if ((toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao() == 2 ||
                     toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao() == 31) &&
                    toProdutoLimNegoc.DiaVcto.FoiSetado)
                {
                    lista.Add(this.CriarClienteCampoBya(
                        toLimiteNegociado,
                        toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao(),
                        1,
                        toProdutoLimNegoc.DiaVcto.LerConteudoOuPadrao().ToString()));
                }

                if (toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao() == 31 &&
                    toProdutoLimNegoc.IndValorBpv.FoiSetado)
                {
                    lista.Add(this.CriarClienteCampoBya(
                        toLimiteNegociado,
                        toProdutoLimNegoc.CodProdCred.LerConteudoOuPadrao(),
                        50,
                        toProdutoLimNegoc.IndValorBpv.LerConteudoOuPadrao()));
                }

                return this.Infra.RetornarSucesso<List<TOClienteCampoBya>>(lista, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOClienteCampoBya>>(ex);
            }
        }

        /// <summary>
        /// Cria um TO base da tabela BYA.CLIENTE_CAMPO.
        /// </summary>
        /// <param name="toLimiteNegociado">Dados de entrada do fluxo.</param>
        /// <param name="codProdCred">Codigo do produto BYA.</param>
        /// <param name="codSeqCampo">Codigo sequencial do campo.</param>
        /// <param name="conteudo">Conteudo do campo.</param>
        /// <returns>TO pronto para inclusao.</returns>
        private TOClienteCampoBya CriarClienteCampoBya(
            TOLimiteNegociado toLimiteNegociado,
            Int16 codProdCred,
            Int16 codSeqCampo,
            String conteudo)
        {
            TOClienteCampoBya toClienteCampoBya = new TOClienteCampoBya();
            toClienteCampoBya.CodProcesso = 10;
            toClienteCampoBya.CodProdCred = codProdCred;
            toClienteCampoBya.CodSeqCampo = codSeqCampo;
            toClienteCampoBya.Num2Cliente = 0;
            toClienteCampoBya.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
            toClienteCampoBya.NcCliente = Convert.ToInt16(toLimiteNegociado.NcCliente.LerConteudoOuPadrao());
            toClienteCampoBya.TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao();
            toClienteCampoBya.Conteudo = conteudo;
            toClienteCampoBya.UltAtualizacao = DateTime.Now;
            return toClienteCampoBya;
        }

        /// <summary>
        /// Traduz a situacao do produto BLE para o status esperado pelo BYA.
        /// </summary>
        /// <param name="toProdutoLimNegoc">Produto contratado.</param>
        /// <returns>Status para inclusao na tabela BYA.CLIENTE_PRODUTO.</returns>
        private StatusProduto ObterStatusProdutoBya(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            if (toProdutoLimNegoc.SitProduto.FoiSetado &&
                "C".Equals(toProdutoLimNegoc.SitProduto.LerConteudoOuPadrao(), StringComparison.OrdinalIgnoreCase))
            {
                return StatusProduto.Contratado;
            }

            return StatusProduto.PendenteDeContratacao;
        }

        private String ObterValorLimiteBya(TOProdutoLimNegoc produto)
        {
            // VlrContratado e o campo disponivel no contrato deste TO.
            return produto.VlrContratado.LerConteudoOuPadrao().ToString("0.00");
        }

    }
}
