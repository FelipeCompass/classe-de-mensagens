using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesmmxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.IN;
using Bergs.Pwx.Pwxoiexn.IN.Controles;
using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;

namespace Bergs.Ble.Blewmmxn
{
    /// <summary>Classe responsável pela tela de Cadastro da transação.</summary>
    [WebService(Namespace = "Bergs.Ble.Blewmmxn")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class Cadastro : AplicacaoTelaCadastro
    {
        #region Métodos
        /// <summary>Salva alterações do item detalhado.</summary>
        /// <returns>Status da operação.</returns>
        [WebMethod()]
        public XmlDocument Alterar()
        {
            try
            {
                string erroEntrada;
                TOMensagemMassif toMensagemMassif = this.PopularTOMensagemMassif(out erroEntrada);
                if (toMensagemMassif == null)
                {
                    return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                }
                MensagemMassificada rnMensagemMassif = this.Infra.InstanciarRN<MensagemMassificada>();
                Retorno<Int32> alteracaoMensagemMassif = rnMensagemMassif.Alterar(toMensagemMassif);

                return this.Infra.Retornar(alteracaoMensagemMassif);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Inclui um registro.</summary>
        /// <returns>Status da operação.</returns>
        [WebMethod()]
        public XmlDocument Incluir()
        {
            try
            {
                string erroEntrada;
                TOMensagemMassif toMensagemMassif = EntradaMensagemMassif.Cadastro(
                    nome => nome == "txtCodMsgMassif" ? null : this.LerValorCliente(nome), out erroEntrada);
                if (toMensagemMassif == null)
                {
                    return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                }
                MensagemMassificada rnMensagemMassif = this.Infra.InstanciarRN<MensagemMassificada>();
                Retorno<TOMensagemMassif> inclusaoMensagemMassif = rnMensagemMassif.IncluirRetornandoRegistro(toMensagemMassif);

                return this.Infra.Retornar(inclusaoMensagemMassif);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Pesquisa dados referentes ao item detalhado.</summary>
        /// <returns>Informações obtidas na base de dados.</returns>
        [WebMethod()]
        public XmlDocument Excluir()
        {
            try
            {
                string erroEntrada;
                TOMensagemMassif toMensagemMassif = this.PopularTOMensagemMassif(out erroEntrada);
                if (toMensagemMassif == null)
                {
                    return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                }
                MensagemMassificada rnMensagemMassif = this.Infra.InstanciarRN<MensagemMassificada>();
                Retorno<int> obtencaoMensagemMassif = rnMensagemMassif.Excluir(toMensagemMassif);

                return this.Infra.Retornar(obtencaoMensagemMassif);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Pesquisa dados referentes ao item detalhado.</summary>
        /// <returns>Informações obtidas na base de dados.</returns>
        [WebMethod()]
        public XmlDocument Obter()
        {
            try
            {
                MensagemMassificada rnMensagemMassif = this.Infra.InstanciarRN<MensagemMassificada>();

                Retorno<TOMensagemMassif> obtencaoMensagemMassif;
                if (this.LerValorCliente("txtConsultarCodigo") == "S")
                {
                    obtencaoMensagemMassif = rnMensagemMassif.ConsultarCodigoDisponivel();
                }
                else
                {
                    string erroEntrada;
                    TOMensagemMassif entrada = this.PopularTOMensagemMassif(out erroEntrada);
                    if (entrada == null)
                    {
                        return this.Infra.TratarExcecao(new ArgumentException(erroEntrada));
                    }
                    obtencaoMensagemMassif = rnMensagemMassif.Obter(entrada);
                }

                return this.Infra.Retornar(obtencaoMensagemMassif);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        private TOMensagemMassif PopularTOMensagemMassif(out string erroEntrada)
        {
            // Obter/Excluir recebem somente chave e versao; campos editaveis sao opcionais no mapeamento.
            return EntradaMensagemMassif.Cadastro(nome => this.LerValorCliente(nome), out erroEntrada);
        }
        #endregion
    }
}
