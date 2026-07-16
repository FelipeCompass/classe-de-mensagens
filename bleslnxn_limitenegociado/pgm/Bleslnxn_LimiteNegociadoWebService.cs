/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/bleslnxn_limitenegociado/pgm/Bleslnxn_LimiteNegociadoWebService.cs $
* Revisao        - $Revision: 15706 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blespoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;

namespace Bergs.Ble.Bleslnxn
{
    /// <summary>Classe que expõe para outros sistemas e para o legado os métodos de acesso à tabela LIMITE_NEGOCIADO da base de dados BLE.</summary>
    [WebService(Namespace = "Bergs.Ble.Bleslnxn")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class LimiteNegociadoWebService : AplicacaoWebService
    {
        #region METODOS PUBLICOS

        #region CHAMADAS LIMITE NEGOCIADO
        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Alterar(String xmlLimiteNegociado)
        {
            try
            {
                Retorno<Int32> alteracaoLimiteNegociado = null;
                IList<TOLimiteNegociado> listaTOLimiteNegociado;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                listaTOLimiteNegociado = Conversor.Deserializar<TOLimiteNegociado>(xmlLimiteNegociado);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    foreach (TOLimiteNegociado toLimiteNegociado in listaTOLimiteNegociado)
                    {
                        alteracaoLimiteNegociado = rnLimiteNegociado.Alterar(toLimiteNegociado);
                        if (!alteracaoLimiteNegociado.OK)
                        {
                            return this.Infra.Retornar(alteracaoLimiteNegociado);
                        }
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.Retornar(alteracaoLimiteNegociado);
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Conta quantidade de registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Contar(String xmlLimiteNegociado)
        {
            try
            {
                TOLimiteNegociado toLimiteNegociado;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlLimiteNegociado);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();
                Retorno<Int64> contagemLimiteNegociado = rnLimiteNegociado.Contar(toLimiteNegociado);
                if (!contagemLimiteNegociado.OK)
                {
                    return this.Infra.Retornar(contagemLimiteNegociado);
                }
                return this.Infra.Retornar(contagemLimiteNegociado);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Exclui um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Excluir(String xmlLimiteNegociado)
        {
            try
            {
                Retorno<Int32> exclusaoLimiteNegociado = null;
                IList<TOLimiteNegociado> listaTOLimiteNegociado;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                listaTOLimiteNegociado = Conversor.Deserializar<TOLimiteNegociado>(xmlLimiteNegociado);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    foreach (TOLimiteNegociado toLimiteNegociado in listaTOLimiteNegociado)
                    {
                        exclusaoLimiteNegociado = rnLimiteNegociado.Excluir(toLimiteNegociado);
                        if (!exclusaoLimiteNegociado.OK)
                        {
                            return this.Infra.Retornar(exclusaoLimiteNegociado);
                        }
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.Retornar(exclusaoLimiteNegociado);
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Inclui um ou mais registros na tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Incluir(String xmlLimiteNegociado)
        {
            try
            {
                Retorno<Int32> inclusaoLimiteNegociado = null;
                IList<TOLimiteNegociado> listaTOLimiteNegociado;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                listaTOLimiteNegociado = Conversor.Deserializar<TOLimiteNegociado>(xmlLimiteNegociado);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();

                //Cria escopo transacional para garantir atomicidade
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    foreach (TOLimiteNegociado toLimiteNegociado in listaTOLimiteNegociado)
                    {
                        inclusaoLimiteNegociado = rnLimiteNegociado.Incluir(toLimiteNegociado);
                        if (!inclusaoLimiteNegociado.OK)
                        {
                            return this.Infra.Retornar(inclusaoLimiteNegociado);
                        }
                    }
                    escopo.EfetivarTransacao();
                    return this.Infra.Retornar(inclusaoLimiteNegociado);
                }
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Lista registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <param name="xmlPaginacao">Classe da infra-estrutura contendo as informações de paginação.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Listar(String xmlLimiteNegociado, String xmlPaginacao)
        {
            try
            {
                Retorno<List<TOLimiteNegociado>> listagemLimiteNegociado = null;
                TOLimiteNegociado toLimiteNegociado;
                TOPaginacao toPaginacao;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlLimiteNegociado);
                toPaginacao = Conversor.DeserializarParaTO<TOPaginacao>(xmlPaginacao);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();

                listagemLimiteNegociado = rnLimiteNegociado.Listar(toLimiteNegociado, toPaginacao);
                if (!listagemLimiteNegociado.OK)
                {
                    return this.Infra.Retornar(listagemLimiteNegociado);
                }
                return this.Infra.Retornar(listagemLimiteNegociado);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlLimiteNegociado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument Obter(String xmlLimiteNegociado)
        {
            try
            {
                Retorno<TOLimiteNegociado> obtencaoLimiteNegociado = null;
                TOLimiteNegociado toLimiteNegociado;
                LimiteNegociado rnLimiteNegociado;

                //Obtém os dados da operação a partir do xml recebido
                toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlLimiteNegociado);

                rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();

                obtencaoLimiteNegociado = rnLimiteNegociado.Obter(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    return this.Infra.Retornar(obtencaoLimiteNegociado);
                }
                return this.Infra.Retornar(obtencaoLimiteNegociado);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS DIVERSAS
        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlExtratoConsolidado">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument DadosExtratoConsolidado(String xmlExtratoConsolidado)
        {
            String chaveLog = "WS_Bleslnxn_Extrato_Consolidado";
            String nomeRotina = "DadosExtratoConsolidado";
            String gravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                gravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Inicio=" + xmlExtratoConsolidado, gravaPonto);

                TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado();
                toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlExtratoConsolidado);

                Retorno<TOLimiteNegociado> dadosLimiteNegociado = rnRotinasGenericas.ObterNegociacaoAtiva(toLimiteNegociado);
                if (!dadosLimiteNegociado.OK)
                {
                    gravaPonto = "10";
                    rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Falha ao chamar Blesrgxn.ObterNegociacaoAtiva. Motivo=" + dadosLimiteNegociado.Mensagem.ParaUsuario, gravaPonto);
                    return this.Infra.Retornar(dadosLimiteNegociado);
                }
                gravaPonto = "20";
                xmlExtratoConsolidado = Conversor.Serializar<TOLimiteNegociado>(dadosLimiteNegociado.Dados);
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Retorno Blesrgxn.ObterNegociacaoAtiva=" + xmlExtratoConsolidado, gravaPonto);
                return this.Infra.Retornar(dadosLimiteNegociado);
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "StackTrace=" + ex.StackTrace + ", InnerException=" + ex.InnerException, gravaPonto);
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obtem registro da tabela PARECER_OPERADOR.</summary>
        /// <param name="xmlParecerOperador">XML de entrada referente à tabela PARECER_OPERADOR.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ParecerOperador(String xmlParecerOperador)
        {
            try
            {
                Retorno<TOParecerOperador> retParecerOperador = null;
                TOParecerOperador toParecerOperador;

                //Obtém os dados da operação a partir do xml recebido
                toParecerOperador = Conversor.DeserializarParaTO<TOParecerOperador>(xmlParecerOperador);

                ParecerOperador rnParecerOperador = this.Infra.InstanciarRN<ParecerOperador>();
                retParecerOperador = rnParecerOperador.Obter(toParecerOperador);
                if (!retParecerOperador.OK)
                {
                    return this.Infra.Retornar(retParecerOperador);
                }
                return this.Infra.Retornar(retParecerOperador);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obtem registro da tabela PARECER_OPERADOR.</summary>
        /// <param name="xmlParecerOperador">XML de entrada referente à tabela PARECER_OPERADOR.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ParecerOperadorListar(String xmlParecerOperador)
        {
            try
            {
                Retorno<List<TOParecerOperador>> retParecerOperador = null;
                TOParecerOperador toParecerOperador;

                //Obtém os dados da operação a partir do xml recebido
                toParecerOperador = Conversor.DeserializarParaTO<TOParecerOperador>(xmlParecerOperador);

                ParecerOperador rnParecerOperador = this.Infra.InstanciarRN<ParecerOperador>();
                retParecerOperador = rnParecerOperador.Listar(toParecerOperador, null);
                if (!retParecerOperador.OK)
                {
                    return this.Infra.Retornar(retParecerOperador);
                }
                return this.Infra.Retornar(retParecerOperador);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Acessa registros da tabela BLE.CONTROLE_CLIENTE.</summary>
        /// <param name="xmlControleCliente">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ControleClienteContar(String xmlControleCliente)
        {
            try
            {
                TOControleCliente toControleCliente = new TOControleCliente();
                toControleCliente = Conversor.DeserializarParaTO<TOControleCliente>(xmlControleCliente);

                Ble.Blesccxn.ControleCliente rnControleCliente = this.Infra.InstanciarRN<Ble.Blesccxn.ControleCliente>();
                Retorno<Int64> retContar = rnControleCliente.Contar(toControleCliente);
                if (!retContar.OK)
                {
                    return this.Infra.Retornar(retContar);
                }
                return this.Infra.Retornar(retContar);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Acessa registros da tabela BLE.CONTROLE_CLIENTE.</summary>
        /// <param name="xmlControleCliente">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ControleClienteObter(String xmlControleCliente)
        {
            try
            {
                TOControleCliente toControleCliente = new TOControleCliente();
                toControleCliente = Conversor.DeserializarParaTO<TOControleCliente>(xmlControleCliente);

                Ble.Blesccxn.ControleCliente rnControleCliente = this.Infra.InstanciarRN<Ble.Blesccxn.ControleCliente>();
                Retorno<TOControleCliente> retObter = rnControleCliente.Obter(toControleCliente);
                if (!retObter.OK)
                {
                    return this.Infra.Retornar(retObter);
                }
                return this.Infra.Retornar(retObter);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Acessa registros da tabela BLE.CONTROLE_CLIENTE.</summary>
        /// <param name="xmlDesmarcarContratacaoMobile">XML de entrada referente à tabela CONTROLE_CLIENTE.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument DesmarcarContratacaoMobile(String xmlDesmarcarContratacaoMobile)
        {
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String chaveLog = "WS_Bleslnx_Desmarcar_Mobile";
            String nomeRotina = "DesmarcarContratacaoMobile";
            String gravaPonto = String.Empty;
            try
            {
                gravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Inicio=" + xmlDesmarcarContratacaoMobile, gravaPonto);

                Blebtoxn.TOControleCliente toEncerramento = new Blebtoxn.TOControleCliente();
                toEncerramento = Conversor.DeserializarParaTO<Blebtoxn.TOControleCliente>(xmlDesmarcarContratacaoMobile);

                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();

                gravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Chamada da rotina Bleslnxn.DesmarcarContratacaoMobile=" + xmlDesmarcarContratacaoMobile, gravaPonto);
                Retorno<Int32> retDesmarcar = rnLimiteNegociado.DesmarcarContratacaoMobile(toEncerramento);
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Retorno da rotina Bleslnxn.DesmarcarContratacaoMobile", gravaPonto);
                if (!retDesmarcar.OK)
                {
                    gravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Erro da rotina Bleslnxn.DesmarcarContratacaoMobile=" + retDesmarcar.Mensagem.ParaUsuario.ToString(), gravaPonto);
                    return this.Infra.Retornar(retDesmarcar);
                }
                gravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Fim", gravaPonto);
                return this.Infra.Retornar(retDesmarcar);
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace, gravaPonto);
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Acessa registros da tabela BLE.CONTROLE_CLIENTE.</summary>
        /// <param name="xmlControleClienteValidar">XML de entrada referente à tabela CONTROLE_CLIENTE.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ControleClienteValidar(String xmlControleClienteValidar)
        {
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String chaveLog = "WS_Bleslnx_ControleCliente_Validar";
            String nomeRotina = "ControleClienteValidar";
            String gravaPonto = String.Empty;
            String gravaLogHTT = "NAO";
            try
            {
                gravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Inicio=" + xmlControleClienteValidar, gravaPonto);

                Blebtoxn.TOControleCliente toValidar = new Blebtoxn.TOControleCliente();
                toValidar = Conversor.DeserializarParaTO<Blebtoxn.TOControleCliente>(xmlControleClienteValidar);
                if (toValidar.GravaLogHTT.FoiSetado)
                {
                    gravaLogHTT = toValidar.GravaLogHTT;
                    if (gravaLogHTT == "SIM")
                    {
                        nomeRotina = nomeRotina + "|" + gravaLogHTT;
                    }
                }

                Blesccxn.ControleCliente rnControleCliente = this.Infra.InstanciarRN<Blesccxn.ControleCliente>();

                gravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Chamada da rotina Blesccxn.ValidarInclusao=" + xmlControleClienteValidar, gravaPonto);
                Retorno<Int32> retInclusao = rnControleCliente.ValidarInclusao(toValidar);
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Retorno da rotina Blesccxn.ValidarInclusao", gravaPonto);
                if (!retInclusao.OK)
                {
                    gravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Erro da rotina Blesccxn.ValidarInclusao=" + retInclusao.Mensagem.ParaUsuario.ToString(), gravaPonto);
                    return this.Infra.Retornar(retInclusao);
                }
                gravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "Fim", gravaPonto);
                return this.Infra.Retornar(retInclusao);
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(chaveLog, nomeRotina, "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace, gravaPonto);
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Acessa registros da tabela BLE.CONTROLE_CLIENTE.</summary>
        /// <param name="xmlDados">XML de entrada referente à tabela CONTROLE_CLIENTE.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public virtual XmlDocument AppRetornoAssinatura(String xmlDados)
        {
            String gravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                gravaPonto = "00";
                rnGenericas.GravaLogBle("Bleslnxn_WS_App_Retorno_Assinatura", "AppRetornoAssinatura", "Inicio", gravaPonto);

                TOByaAssinaturaDigital toByaAssinaturaDigital = new TOByaAssinaturaDigital();
                toByaAssinaturaDigital = Conversor.DeserializarParaTO<TOByaAssinaturaDigital>(xmlDados);
                Ble.Bleslnxn.LimiteNegociadoRotinas rnRotinas = this.Infra.InstanciarRN<Ble.Bleslnxn.LimiteNegociadoRotinas>();

                gravaPonto = "10";
                rnGenericas.GravaLogBle("Bleslnxn_WS_App_Retorno_Assinatura", "AppRetornoAssinatura", "Chamada da rotina Bleslnxn.AppRetornoAssinatura=" + xmlDados, gravaPonto);
                Retorno<TOByaAssinaturaDigital> retAppRetornoAssinatura = rnRotinas.AppRetornoAssinatura(toByaAssinaturaDigital);
                if (!retAppRetornoAssinatura.OK)
                {
                    gravaPonto = "20";
                    rnGenericas.GravaLogBle("Bleslnxn_WS_App_Retorno_Assinatura", "AppRetornoAssinatura", "Erro da rotina Bleslnxn.AppRetornoAssinatura. Motivo=" + retAppRetornoAssinatura.Mensagem.ParaUsuario, gravaPonto);
                    return this.Infra.Retornar(retAppRetornoAssinatura);
                }
                gravaPonto = "30";
                rnGenericas.GravaLogBle("Bleslnxn_WS_App_Retorno_Assinatura", "AppRetornoAssinatura", "Fim" + Conversor.Serializar<TOByaAssinaturaDigital>(retAppRetornoAssinatura.Dados), gravaPonto);
                return this.Infra.Retornar(retAppRetornoAssinatura);
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle("Bleslnxn_WS_App_Retorno_Assinatura", "AppRetornoAssinatura", "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", gravaPonto);
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS BJP
        /// <summary>Imprimir contrato do Termo de Adesão dos Produtos PF</summary>
        /// <param name="xmlBjpImprimirTermo">XML de entrada com nomes das TAGs do BJP.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BjpImprimirContrato(String xmlBjpImprimirTermo)
        {
            try
            {
                TOBjpContrato toBjpContrato = Conversor.DeserializarParaTO<TOBjpContrato>(xmlBjpImprimirTermo);
                Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                Retorno<String> bjpImprimirContrato = rnRotinasGenericas.BjpImprimirContrato(toBjpContrato);
                if (!bjpImprimirContrato.OK)
                {
                    return this.Infra.Retornar(bjpImprimirContrato);
                }
                return this.Infra.Retornar(bjpImprimirContrato);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Imprimir contrato do Termo de Adesão dos Produtos PF</summary>
        /// <param name="xmlBjpImprimirTermo">XML de entrada com nomes das TAGs do BJP.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BjpImprimirEncerramento(String xmlBjpImprimirTermo)
        {
            try
            {
                TOBjpContrato toBjpContrato = Conversor.DeserializarParaTO<TOBjpContrato>(xmlBjpImprimirTermo);
                Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                Retorno<String> imprimirTermo = rnRotinasGenericas.BjpImprimirEncerramento(toBjpContrato);
                if (!imprimirTermo.OK)
                {
                    return this.Infra.Retornar(imprimirTermo);
                }
                return this.Infra.Retornar(imprimirTermo);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS BPV
        /// <summary>Altera ou Inclui registros da tabela do BVP através das rotinas BVPS01I ou BVPS03I.</summary>
        /// <param name="xmlBpvAlteraLimites">XML de entrada referente à comunicação com o SISTEMA BVP.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BpvAlteraLimitesPF(String xmlBpvAlteraLimites)
        {
            try
            {
                TOBpvContrataProdutos toBpvContrataProdutos = new TOBpvContrataProdutos();
                toBpvContrataProdutos = Conversor.DeserializarParaTO<TOBpvContrataProdutos>(xmlBpvAlteraLimites);

                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                Retorno<Int32> retBpvAlteraLimites = rnComunicacao.BpvAlteraLimitesPF(toBpvContrataProdutos);
                if (!retBpvAlteraLimites.OK)
                {
                    return this.Infra.Retornar(retBpvAlteraLimites);
                }
                return this.Infra.Retornar(retBpvAlteraLimites);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera ou Inclui registros da tabela do BVP através das rotinas BVPS01I ou BVPS03I.</summary>
        /// <param name="xmlBpvContrataProdutos">XML de entrada referente à comunicação com o SISTEMA BVP.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BpvContrataProdutosPF(String xmlBpvContrataProdutos)
        {
            try
            {
                TOBpvContrataProdutos toBpvContrataProdutos = new TOBpvContrataProdutos();
                toBpvContrataProdutos = Conversor.DeserializarParaTO<TOBpvContrataProdutos>(xmlBpvContrataProdutos);

                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                Retorno<Int32> retBpvContrataProdutos = rnComunicacao.BpvContrataProdutosPF(toBpvContrataProdutos);
                if (!retBpvContrataProdutos.OK)
                {
                    return this.Infra.Retornar(retBpvContrataProdutos);
                }
                return this.Infra.Retornar(retBpvContrataProdutos);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS BWA
        /// <summary>Conta registros da tabela BLE.HIST_CONCESSAO.</summary>
        /// <param name="xmlHistConcessao">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument HistConcessaoContar(String xmlHistConcessao)
        {
            try
            {
                TOHistConcessao toHistConcessao = new TOHistConcessao();
                toHistConcessao = Conversor.DeserializarParaTO<TOHistConcessao>(xmlHistConcessao);

                Ble.Bleshcxn.HistConcessao rnHistConcessao = this.Infra.InstanciarRN<Ble.Bleshcxn.HistConcessao>();
                Retorno<Int64> retContar = rnHistConcessao.Contar(toHistConcessao);
                if (!retContar.OK)
                {
                    return this.Infra.Retornar(retContar);
                }
                return this.Infra.Retornar(retContar);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Conta registros da tabela BLE.HIST_CONCESSAO.</summary>
        /// <param name="xmlHistConcessao">XML de entrada referente à tabela LIMITE_NEGOCIADO.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument HistConcessaoObterBwa(String xmlHistConcessao)
        {
            try
            {
                TOHistConcessao toHistConcessao = new TOHistConcessao();
                toHistConcessao = Conversor.DeserializarParaTO<TOHistConcessao>(xmlHistConcessao);

                Ble.Bleshcxn.HistConcessao rnHistConcessao = this.Infra.InstanciarRN<Ble.Bleshcxn.HistConcessao>();
                Retorno<TOHistConcessao> retObterBwa = rnHistConcessao.ObterBwa(toHistConcessao);
                if (!retObterBwa.OK)
                {
                    return this.Infra.Retornar(retObterBwa);
                }
                return this.Infra.Retornar(retObterBwa);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlBwaCalcularAlcada">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BwaAlcadaCalcular(String xmlBwaCalcularAlcada)
        {
            try
            {
                TOBwaPropostaCalculo toBwaPropostaCalculo = new TOBwaPropostaCalculo();
                toBwaPropostaCalculo = Conversor.DeserializarParaTO<TOBwaPropostaCalculo>(xmlBwaCalcularAlcada);

                Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
                Retorno<TOBwaPropostaCalculo> retCalcularAlcada = rnRotinasGenericas.BwaAlcadaCalcular(toBwaPropostaCalculo);
                if (!retCalcularAlcada.OK)
                {
                    return this.Infra.Retornar(retCalcularAlcada);
                }
                return this.Infra.Retornar(retCalcularAlcada);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlBwaIncluirPropostaProduto">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BwaIncluirPropostaProduto(String xmlBwaIncluirPropostaProduto)
        {
            try
            {
                TOBwaProposta toBwaProposta = new TOBwaProposta();
                toBwaProposta = Conversor.DeserializarParaTO<TOBwaProposta>(xmlBwaIncluirPropostaProduto);

                Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
                Retorno<Decimal> retIncluirPropostaProduto = rnRotinasGenericas.BwaIncluirPropostaProduto(toBwaProposta);
                if (!retIncluirPropostaProduto.OK)
                {
                    return this.Infra.Retornar(retIncluirPropostaProduto);
                }
                return this.Infra.Retornar(retIncluirPropostaProduto);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlBwaObterPropostaBle">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BwaObterPropostaBle(String xmlBwaObterPropostaBle)
        {
            try
            {
                TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado();
                toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlBwaObterPropostaBle);

                Ble.Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Ble.Bleslnxn.LimiteNegociado>();
                Retorno<TOLimiteNegociado> retBwaObterPropostaBle = rnLimiteNegociado.BwaObterPropostaBle(toLimiteNegociado);
                if (!retBwaObterPropostaBle.OK)
                {
                    return this.Infra.Retornar(retBwaObterPropostaBle);
                }
                return this.Infra.Retornar(retBwaObterPropostaBle);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlBwaRegistrarProposta">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BwaRegistrarProposta(String xmlBwaRegistrarProposta)
        {
            try
            {
                TOBwaProposta toBwaProposta = new TOBwaProposta();
                toBwaProposta = Conversor.DeserializarParaTO<TOBwaProposta>(xmlBwaRegistrarProposta);

                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                Retorno<Int32> retBwaRegistrarProposta = rnComunicacao.BwaRegistrarProposta(toBwaProposta);
                if (!retBwaRegistrarProposta.OK)
                {
                    return this.Infra.Retornar(retBwaRegistrarProposta);
                }
                return this.Infra.Retornar(retBwaRegistrarProposta);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Comunicação de Retorno do BWA para a Origem.</summary>
        /// <param name="xmlDados">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument FinalizarDeferimento(String xmlDados)
        {
            try
            {
                TOBwaDeferimento toBwaDeferimento = new TOBwaDeferimento();
                toBwaDeferimento = Conversor.DeserializarParaTO<TOBwaDeferimento>(xmlDados);

                Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
                Retorno<Int32> retFinalizarDeferimento = rnRotinasGenericas.BwaFinalizarDeferimentoPF(toBwaDeferimento);
                if (!retFinalizarDeferimento.OK)
                {
                    return this.Infra.Retornar(retFinalizarDeferimento);
                }
                return this.Infra.Retornar(retFinalizarDeferimento);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera um ou mais registros da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="xmlBwaCancelarProposta">XML de entrada referente à comunicação com o SISTEMA BWA.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument BwaCancelarProposta(String xmlBwaCancelarProposta)
        {
            try
            {
                TOBwaProposta toBwaProposta = new TOBwaProposta();
                toBwaProposta = Conversor.DeserializarParaTO<TOBwaProposta>(xmlBwaCancelarProposta);

                Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
                Retorno<Int32> retCancelarProposta = rnRotinasGenericas.BwaCancelarProposta(toBwaProposta);
                if (!retCancelarProposta.OK)
                {
                    return this.Infra.Retornar(retCancelarProposta);
                }
                return this.Infra.Retornar(retCancelarProposta);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS BBL
        /// <summary>Imprimir contrato do Termo de Adesão dos Produtos PF</summary>
        /// <param name="xmlAtualizarTermoBjpApp">XML de entrada com nomes das TAGs do BJP.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument AtualizarTermoBjpApp(String xmlAtualizarTermoBjpApp)
        {
            try
            {
                TOLimiteNegociado toBjpContrato = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlAtualizarTermoBjpApp);
                Bleslnxn.LimiteNegociadoRotinas rnLimNegocRotinas = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociadoRotinas>();
                Retorno<TOLimiteNegociado> atualizarIdContratoBjp = rnLimNegocRotinas.AppAtualizarTermoBjpPF(toBjpContrato);
                if (!atualizarIdContratoBjp.OK)
                {
                    return this.Infra.Retornar(atualizarIdContratoBjp);
                }
                return this.Infra.Retornar(atualizarIdContratoBjp);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region CHAMADAS BYA
        /// <summary>Reativar Processo através de uma lista de processos suspensos.</summary>
        /// <param name="xmlByaCancelarAssinatura">XML de entrada com os processos suspensos.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ByaCancelarAssinatura(String xmlByaCancelarAssinatura)
        {
            try
            {
                TOByaAssinaturaDigital toAssinaturaDigital = new TOByaAssinaturaDigital();
                toAssinaturaDigital = Conversor.DeserializarParaTO<TOByaAssinaturaDigital>(xmlByaCancelarAssinatura);

                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                Retorno<TOByaAssinaturaDigital> retByaReativarProcessoLista = rnComunicacao.ByaCancelarAssinatura(toAssinaturaDigital);

                return this.Infra.Retornar(retByaReativarProcessoLista);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Reativar Processo através de uma lista de processos suspensos.</summary>
        /// <param name="xmlByaReativarProcessoPF">XML de entrada com os processos suspensos.</param>
        /// <returns>XML de retorno contendo as informações de resposta ou as informações de erro.</returns>
        [WebMethod()]
        public XmlDocument ByaReativarProcessoPF(String xmlByaReativarProcessoPF)
        {
            try
            {
                TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
                toClienteProcBya = Conversor.DeserializarParaTO<TOClienteProcBya>(xmlByaReativarProcessoPF);

                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                Retorno<TOClienteProcBya> retByaReativarProcessoLista = rnComunicacao.ByaReativarProcessoPF(toClienteProcBya);

                return this.Infra.Retornar(retByaReativarProcessoLista);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #endregion
    }
}