/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/blesplxn_produtolimnegoc/pgm/Blesplxn_ProdutoLimNegoc.cs $
* Revisao        - $Revision: 15246 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleqplxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Relatorios;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bergs.Ble.Blesplxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela PRODUTO_LIM_NEGOC da base de dados BLE.</summary>
    public class ProdutoLimNegoc : AplicacaoRegraNegocio
    {
        #region METODOS PUBLICOS
        /// <summary>Altera registro da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Alterar(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int32> alteracaoProdutoLimNegoc;

                #region CAMPOS OBRIGATORIOS
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.TipoProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                //Valida que o campo que mantém o controle de acessos concorrentes foi informado
                if (!toProdutoLimNegoc.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    alteracaoProdutoLimNegoc = bdProdutoLimNegoc.Alterar(toProdutoLimNegoc);
                    if (!alteracaoProdutoLimNegoc.OK)
                    {
                        return alteracaoProdutoLimNegoc;
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(alteracaoProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem("Alteração"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int64> Contar(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int64> contagemProdutoLimNegoc;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                contagemProdutoLimNegoc = bdProdutoLimNegoc.Contar(toProdutoLimNegoc);
                if (!contagemProdutoLimNegoc.OK)
                {
                    return contagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(contagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int64>(ex);
            }
        }

        /// <summary>Exclui registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Excluir(Blebtoxn.TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int32> exclusaoProdutoLimNegoc;

                #region CAMPOS OBRIGATORIOS
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toProdutoLimNegoc.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.TipoProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    exclusaoProdutoLimNegoc = bdProdutoLimNegoc.Excluir(toProdutoLimNegoc);
                    if (!exclusaoProdutoLimNegoc.OK)
                    {
                        return exclusaoProdutoLimNegoc;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(exclusaoProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem("Exclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Inclui registro na tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> Incluir(Blebtoxn.TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int32> inclusaoDados;

                #region CAMPOS OBRIGATORIOS
                //Valida que os CAMPOS OBRIGATORIOS foram informados
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.TipoProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.LimiteProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.PercUtilizDistr.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("PERC_UTILIZ_DISTR"));
                }
                if (!toProdutoLimNegoc.SitProduto.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("SIT_PRODUTO"));
                }
                if (!toProdutoLimNegoc.IndStatusBya.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("IND_STATUS_BYA"));
                }
                if (!toProdutoLimNegoc.LimiteDeferido.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_DEFERIDO"));
                }
                if (!toProdutoLimNegoc.LimiteContratado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("LIMITE_CONTRATADO"));
                }
                if (!toProdutoLimNegoc.VlrNegociado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_NEGOCIADO"));
                }
                if (!toProdutoLimNegoc.VlrDeferido.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_DEFERIDO"));
                }
                if (!toProdutoLimNegoc.VlrContratado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_CONTRATADO"));
                }
                if (!toProdutoLimNegoc.CodLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_LG"));
                }
                if (!toProdutoLimNegoc.VlrUtilizado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_UTLIZADO"));
                }
                if (!toProdutoLimNegoc.VlrRegistrado.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("VLR_REGISTRADO"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    inclusaoDados = bdProdutoLimNegoc.Incluir(toProdutoLimNegoc);
                    if (!inclusaoDados.OK)
                    {
                        return inclusaoDados;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(inclusaoDados.Dados, new OperacaoRealizadaMensagem("Inclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOProdutoLimNegoc>> Listar(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {

                #region Validar Campos Obrigatorios
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                #endregion

                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<List<TOProdutoLimNegoc>> listagemProdutoLimNegoc;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                listagemProdutoLimNegoc = bdProdutoLimNegoc.Listar(toProdutoLimNegoc, toPaginacao);
                if (!listagemProdutoLimNegoc.OK)
                {
                    return listagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(listagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOProdutoLimNegoc>> ListarProdutos(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {

                #region Validar Campos Obrigatorios
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                #endregion

                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<List<TOProdutoLimNegoc>> listagemProdutoLimNegoc;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                listagemProdutoLimNegoc = bdProdutoLimNegoc.ListarProdutos(toProdutoLimNegoc, toPaginacao);
                if (!listagemProdutoLimNegoc.OK)
                {
                    return listagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(listagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Método listar referente à tabela PRODUTO_LIM_NEGOC por ORDER BY PRO.COD_LG, TIP.ORDEM_PRIORIDADE, PRO.ORDEM_PRIORIDADE</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOProdutoLimNegoc>> ListarProdutosPrioridades(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {
                #region Validar Campos Obrigatorios
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                #endregion

                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<List<TOProdutoLimNegoc>> listagemProdutoLimNegoc;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                listagemProdutoLimNegoc = bdProdutoLimNegoc.ListarProdutosPrioridades(toProdutoLimNegoc, toPaginacao);
                if (!listagemProdutoLimNegoc.OK)
                {
                    return listagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(listagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Obtém registro da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOProdutoLimNegoc> Obter(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<TOProdutoLimNegoc> obtencaoProdutoLimNegoc;

                #region Validação de campos
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.TipoProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("TIPO_PROD_CRED"));
                }
                if (!toProdutoLimNegoc.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                obtencaoProdutoLimNegoc = bdProdutoLimNegoc.Obter(toProdutoLimNegoc);
                if (!obtencaoProdutoLimNegoc.OK)
                {
                    return obtencaoProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(obtencaoProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOProdutoLimNegoc>(ex);
            }
        }

        /// <summary>Obtém registro da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOProdutoLimNegoc> ObterProduto(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<TOProdutoLimNegoc> obtencaoProdutoLimNegoc;

                #region Validação de campos
                //Valida que os campos que fazem parte da chave primária foram informados
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toProdutoLimNegoc.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                if (!toProdutoLimNegoc.CodProdCred.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOProdutoLimNegoc>(new CampoObrigatorioMensagem("COD_PROD_CRED"));
                }
                #endregion

                //TODO: Inserir aqui a validação de regras de negócio, caso existam
                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();
                obtencaoProdutoLimNegoc = bdProdutoLimNegoc.Obter(toProdutoLimNegoc);
                if (!obtencaoProdutoLimNegoc.OK)
                {
                    return obtencaoProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(obtencaoProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOProdutoLimNegoc>(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int64> ContarContratosEncerrados(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {
                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int64> contagemProdutoLimNegoc;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                contagemProdutoLimNegoc = bdProdutoLimNegoc.ContarContratosEncerrados(toProdutoLimNegoc);
                if (!contagemProdutoLimNegoc.OK)
                {
                    return contagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(contagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int64>(ex);
            }
        }

        /// <summary>Lista registros da tabela PRODUTO_LIM_NEGOC.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOProdutoLimNegoc>> ListarContratosEncerrados(TOProdutoLimNegoc toProdutoLimNegoc, TOPaginacao toPaginacao)
        {
            try
            {

                #region VALIDAR CAMPOS OBRIGATORIOS
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                #endregion

                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<List<TOProdutoLimNegoc>> listagemProdutoLimNegoc;

                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                listagemProdutoLimNegoc = bdProdutoLimNegoc.ListarContratosEncerrados(toProdutoLimNegoc, toPaginacao);
                if (!listagemProdutoLimNegoc.OK)
                {
                    return listagemProdutoLimNegoc;
                }

                return this.Infra.RetornarSucesso(listagemProdutoLimNegoc.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }

        /// <summary>Altera situação do produto para cancelado.</summary>
        /// <param name="toProdutoLimNegoc">Transfer Object de entrada referente à tabela PRODUTO_LIM_NEGOC.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> CancelarProdutos(TOProdutoLimNegoc toProdutoLimNegoc)
        {
            try
            {

                #region CAMPOS OBRIGATORIOS
                if (!toProdutoLimNegoc.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toProdutoLimNegoc.DthrNegociacaoLg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("DTHR_NEGOCIACAO_LG"));
                }
                #endregion

                Bleqplxn.ProdutoLimNegoc bdProdutoLimNegoc;
                Retorno<Int32> retCancelarProdutos;

                //TODO: Inserir aqui a validação de regras de negócio, caso existam
                bdProdutoLimNegoc = this.Infra.InstanciarBD<Bleqplxn.ProdutoLimNegoc>();

                toProdutoLimNegoc.CodOperadorEnc = this.Infra.Usuario.Matricula;
                toProdutoLimNegoc.DtEncerramento = DateTime.Today;
                toProdutoLimNegoc.CodEncerramento = 91;
                toProdutoLimNegoc.SitProduto = "X";
                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    retCancelarProdutos = bdProdutoLimNegoc.AlterarProdutos(toProdutoLimNegoc);
                    if (!retCancelarProdutos.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retCancelarProdutos.Mensagem);
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(retCancelarProdutos.Dados, new OperacaoRealizadaMensagem("Produtos Cancelados"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }
        #endregion
    }
}