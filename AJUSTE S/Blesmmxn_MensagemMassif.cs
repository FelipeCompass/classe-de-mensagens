using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Blesmmxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela MENSAGEM_MASSIF da base de dados BLE.</summary>
    public class MensagemMassif : AplicacaoRegraNegocio
    {
        // Adaptacao da S funcional para TOMensagemMassif e Bleqmmxn.MensagemMassif.
        // A regra de principal unico e a auditoria BTR dependem da integracao posterior:
        // nao sao implementadas por esta adaptacao do CRUD de referencia.
        #region Métodos
        /// <summary>Altera registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Alterar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> alteracaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                if (!toMensagemMassif.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                // Alteracoes parciais continuam permitidas, mas nao uma descricao vazia.
                if (toMensagemMassif.DescrMensagem.FoiSetado &&
                    String.IsNullOrWhiteSpace(toMensagemMassif.DescrMensagem.ToString()))
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("DESCR_MENSAGEM"));
                }
                #endregion

                #region Validação de regras de negócio
                toMensagemMassif.CodOperador = this.Infra.Usuario.Matricula;

                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    alteracaoMensagemMassif = bdMensagemMassif.Alterar(toMensagemMassif);
                    if (!alteracaoMensagemMassif.OK)
                    {
                        return alteracaoMensagemMassif;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(alteracaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Alteração"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<long> Contar(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<long>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<long> contagemMensagemMassif;

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                contagemMensagemMassif = bdMensagemMassif.Contar(toMensagemMassif);
                if (!contagemMensagemMassif.OK)
                {
                    return contagemMensagemMassif;
                }

                return this.Infra.RetornarSucesso(contagemMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<long>(ex);
            }
        }

        /// <summary>Exclui registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Excluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> exclusaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                if (!toMensagemMassif.UltAtualizacao.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("ULT_ATUALIZACAO"));
                }
                #endregion

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    exclusaoMensagemMassif = bdMensagemMassif.Excluir(toMensagemMassif);
                    if (!exclusaoMensagemMassif.OK)
                    {
                        return exclusaoMensagemMassif;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(exclusaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Exclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Inclui registro na tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<int> Incluir(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<int> inclusaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                if (!toMensagemMassif.DescrMensagem.FoiSetado || String.IsNullOrWhiteSpace(toMensagemMassif.DescrMensagem.ToString()))
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("DESCR_MENSAGEM"));
                }
                if (!toMensagemMassif.CodBvkMsg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_BVK_MSG"));
                }
                // Obrigatoriedade conforme a classe fornecida pelo gerador.
                if (!toMensagemMassif.CodBvkSms.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("COD_BVK_SMS"));
                }
                if (!toMensagemMassif.IndPrincipal.FoiSetado)
                {
                    return this.Infra.RetornarFalha<int>(new CampoObrigatorioMensagem("IND_PRINCIPAL"));
                }
                #endregion

                #region Validação de regras de negócio
                toMensagemMassif.CodOperador = this.Infra.Usuario.Matricula;

                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    inclusaoMensagemMassif = bdMensagemMassif.Incluir(toMensagemMassif);
                    if (!inclusaoMensagemMassif.OK)
                    {
                        return inclusaoMensagemMassif;
                    }

                    escopo.EfetivarTransacao();
                    return this.Infra.RetornarSucesso(inclusaoMensagemMassif.Dados, new OperacaoRealizadaMensagem("Inclusão"));
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<int>(ex);
            }
        }

        /// <summary>Lista registros da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <param name="toPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOMensagemMassif>> Listar(TOMensagemMassif toMensagemMassif, TOPaginacao toPaginacao)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<List<TOMensagemMassif>>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<List<TOMensagemMassif>> listagemMensagemMassif;

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                listagemMensagemMassif = bdMensagemMassif.Listar(toMensagemMassif, toPaginacao);
                if (!listagemMensagemMassif.OK)
                {
                    return listagemMensagemMassif;
                }

                return this.Infra.RetornarSucesso(listagemMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TOMensagemMassif>>(ex);
            }
        }

        /// <summary>Obtém registro da tabela MENSAGEM_MASSIF.</summary>
        /// <param name="toMensagemMassif">Transfer Object de entrada referente à tabela MENSAGEM_MASSIF.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMensagemMassif> Obter(TOMensagemMassif toMensagemMassif)
        {
            try
            {
                if (toMensagemMassif == null)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new CampoObrigatorioMensagem("MENSAGEM_MASSIF"));
                }

                Bleqmmxn.MensagemMassif bdMensagemMassif;
                Retorno<TOMensagemMassif> obtencaoMensagemMassif;

                #region Validação de campos
                if (!toMensagemMassif.CodMsgMassif.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMensagemMassif>(new CampoObrigatorioMensagem("COD_MSG_MASSIF"));
                }
                #endregion

                #region Validação de regras de negócio
                #endregion

                bdMensagemMassif = this.Infra.InstanciarBD<Bleqmmxn.MensagemMassif>();

                obtencaoMensagemMassif = bdMensagemMassif.Obter(toMensagemMassif);
                if (!obtencaoMensagemMassif.OK)
                {
                    return obtencaoMensagemMassif;
                }

                return this.Infra.RetornarSucesso(obtencaoMensagemMassif.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMensagemMassif>(ex);
            }
        }
        #endregion
    }
}
