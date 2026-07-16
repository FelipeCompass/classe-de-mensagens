/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/blesplxn_produtolimnegoc/pgm/Blesplxn_ProdutoLimNegocWebService.cs $
* Revisao        - $Revision: 11898 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;

namespace Bergs.Ble.Blesplxn
{
    /// <summary>Classe que expõe para outros sistemas e para o legado os métodos de acesso à tabela PRODUTO_LIM_NEGOC da base de dados BLE.</summary>
    [WebService(Namespace = "Bergs.Ble.Blesplxn")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ProdutoLimNegocWebService : AplicacaoWebService
    {
        #region METODOS PUBLICOS

        #region CHAMADAS PRODUTO_LIM_NEGOC
        /// <summary>Altera situação do produto para cancelado.</summary>
        /// <param name="xmlCancelarProdutos">XML de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument CancelarProdutos(String xmlCancelarProdutos)
        {
            try
            {
                //Obtêm os dados da operação a partir do xml recebido
                TOProdutoLimNegoc toProdutoLimNegoc = Conversor.DeserializarParaTO<TOProdutoLimNegoc>(xmlCancelarProdutos);

                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Retorno<Int32> retCancelarProdutos = rnProdutoLimNegoc.CancelarProdutos(toProdutoLimNegoc);

                return this.Infra.Retornar(retCancelarProdutos);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="xmlProdutoLimNegoc">XML de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="xmlPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ListarProdutos(String xmlProdutoLimNegoc, String xmlPaginacao)
        {
            try
            {
                //Obtêm os dados da operação a partir do xml recebido
                TOProdutoLimNegoc toProdutoLimNegoc = Conversor.DeserializarParaTO<TOProdutoLimNegoc>(xmlProdutoLimNegoc);
                TOPaginacao toPaginacao = Conversor.DeserializarParaTO<TOPaginacao>(xmlPaginacao);

                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Retorno<List<TOProdutoLimNegoc>> listagemLimiteNegociado = rnProdutoLimNegoc.ListarProdutos(toProdutoLimNegoc, toPaginacao);

                return this.Infra.Retornar(listagemLimiteNegociado);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera situação do produto para cancelado.</summary>
        /// <param name="xmlContarComprometimentoCartao">XML de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ContarComprometimentoCartao(String xmlContarComprometimentoCartao)
        {
            try
            {
                //Obtêm os dados da operação a partir do xml recebido
                TOProdutoLimNegoc toProdutoLimNegoc = Conversor.DeserializarParaTO<TOProdutoLimNegoc>(xmlContarComprometimentoCartao);

                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Retorno<Int64> retCancelarProdutos = rnProdutoLimNegoc.Contar(toProdutoLimNegoc);

                return this.Infra.Retornar(retCancelarProdutos);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="xmlProdutoLimNegoc">XML de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument AlterarProduto(String xmlProdutoLimNegoc)
        {
            try
            {
                //Obtêm os dados da operação a partir do xml recebido
                TOProdutoLimNegoc toProdutoLimNegoc = Conversor.DeserializarParaTO<TOProdutoLimNegoc>(xmlProdutoLimNegoc);

                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Retorno<Int32> obterLimiteNegociado = rnProdutoLimNegoc.Alterar(toProdutoLimNegoc);
                return this.Infra.Retornar(obterLimiteNegociado);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="xmlProdutoLimNegoc">XML de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ObterProduto(String xmlProdutoLimNegoc)
        {
            Blesrgxn.RotinasGenericas rnBle = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                rnBle.GravaLogBle("WS_Blesplxn_Obter_Produto", "ObterProduto", "Inicio Obter Produto", "00");
                TOProdutoLimNegoc toProdutoLimNegoc = Conversor.DeserializarParaTO<TOProdutoLimNegoc>(xmlProdutoLimNegoc);
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                rnBle.GravaLogBle("WS_Blesplxn_Obter_Produto", "ObterProduto", "Chamada da rotina Blesplxn.ObterProduto=" + xmlProdutoLimNegoc, "10");
                Retorno<TOProdutoLimNegoc> retObterProduto = rnProdutoLimNegoc.ObterProduto(toProdutoLimNegoc);
                rnBle.GravaLogBle("WS_Blesplxn_Obter_Produto", "ObterProduto", "Retorno da rotina Blesplxn.ObterProduto=" + retObterProduto.Mensagem.ParaUsuario, "20");
                return this.Infra.Retornar(retObterProduto);
            }
            catch (Exception ex)
            {
                rnBle.GravaLogBle("WS_Blesplxn_Obter_Produto", "ObterProduto", "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, String.Empty);
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #endregion
    }
}