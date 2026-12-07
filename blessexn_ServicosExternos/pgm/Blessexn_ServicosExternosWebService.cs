/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blessexn_ServicosExternos/pgm/Blessexn_ServicosExternosWebService.cs $
* Revisao        - $Revision: 15841 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesp3xn;
using Bergs.Ble.Blespexn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;

namespace Bergs.Ble.Blessexn
{
    /// <summary>Classe que expõe para outros sistemas e para o legado os métodos de acesso aos metodos das ROTINAS GENERICAS.</summary>
    [WebService(Namespace = "Bergs.Ble.Blessexn")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class ServicosExternosWebService : AplicacaoWebService
    {
        String sGravaLogHTT = "NAO";
        String sLogHTT = String.Empty;

        #region METODOS BLE.PARAMETROS_EXT
        /// <summary>Obter limites contratados referentes aos campos BIG.LIM_PROD_CLI_MES_BLE.</summary>
        /// <param name="xmlParametrosExt">XML de entrada para obter limites.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument Obter(String xmlParametrosExt)
        {
            String sChaveLog = "Blessexn_Servicos_Externos_WS_Obter";
            try
            {
                Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                TOParametrosExt toParametrosExt = new TOParametrosExt();
                toParametrosExt = Conversor.DeserializarParaTO<TOParametrosExt>(xmlParametrosExt);
                if (toParametrosExt.GravaLogHtt.FoiSetado)
                {
                    sGravaLogHTT = toParametrosExt.GravaLogHtt;
                }
                String sRotina = "Obter";
                String sUsuario = this.Infra.Usuario.Matricula;
                if (sUsuario == "W00032")
                {
                    sRotina = sRotina + "|" + sGravaLogHTT;
                }

                Blespexn.ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<Blespexn.ParametrosExt>();

                rnGenericas.GravaLogBle(sChaveLog, sRotina, "Chamada Blessexn.Obter=" + xmlParametrosExt, "10");
                Retorno<TOParametrosExt> retObter = rnParametrosExt.Obter(toParametrosExt);
                if (!retObter.OK)
                {
                    return this.Infra.Retornar(retObter);
                }
                xmlParametrosExt = Conversor.Serializar<TOLimiteNegociado>(retObter.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, "Retorno Blessexn.Obter=" + xmlParametrosExt, "20");
                return this.Infra.Retornar(retObter);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region METODOS EXTERNOS
        /// <summary>Rotina MM4 que substituirá a rotina BCCSB2VW.EXECUTA_PXUOMRXW (BYAS99VW.ALTERA_BCC).</summary>
        /// <param name="xmlBccAlterarDados">XML de entrada para calcular perfil/risco do cliente.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument BccAlterarDados(String xmlBccAlterarDados)
        {
            String sChaveLog = "Blessexn_Servicos_Externos_WS_BccAlterarDados";
            String sRotina = "BccAlterarDados";
            String sVersao = "CRE2505P-31/10/2024";
            String sLogHTT = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                TOClienteProcBya toEntrada = new TOClienteProcBya();
                toEntrada = Conversor.DeserializarParaTO<TOClienteProcBya>(xmlBccAlterarDados);

                #region DECLARACAO VARIAVEIS
                if (toEntrada.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toEntrada.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                Blescvxn.ComunicaBvp rnComunicaBvp = this.Infra.InstanciarRN<Blescvxn.ComunicaBvp>();
                sRotina = sRotina + "|" + sGravaLogHTT;
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Inicio. Versao='" + sVersao + "'", String.Empty);

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Chamada Blescvxn.AlterarDados=" + xmlBccAlterarDados, String.Empty);
                Retorno<Boolean> retAterarCadastro = rnComunicaBvp.AlterarDados(toEntrada);
                if (!retAterarCadastro.OK)
                {
                    return this.Infra.Retornar(retAterarCadastro);
                }
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blescvxn.AlterarDados", String.Empty);
                return this.Infra.Retornar(retAterarCadastro);
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sRotina,
                    sLogHTT + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obter Perfil/Risco do cliente BIG.LIM_PROD_CLI_MES_BLE.</summary>
        /// <param name="xmlCalculoPerfilRisco">XML de entrada para calcular perfil/risco do cliente.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument CalculoPerfilRisco(String xmlCalculoPerfilRisco)
        {
            String sChaveLog = "Blessexn_Servicos_Externos_WS_CalculoPerfilRisco";
            String sVersao = "CRE2344P-05/04/2024";
            String sLogHTT = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                TOCalculoPerfilRisco toCalculoPerfilRisco = new TOCalculoPerfilRisco();
                toCalculoPerfilRisco = Conversor.DeserializarParaTO<TOCalculoPerfilRisco>(xmlCalculoPerfilRisco);

                #region DECLARACAO VARIAVEIS
                if (toCalculoPerfilRisco.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toCalculoPerfilRisco.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                Blessexn.ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<Blessexn.ServicosExternos>();
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, "CalculoPerfilRisco", sLogHTT + "Inicio. Versao='" + sVersao + "'", String.Empty);

                rnGenericas.GravaLogBle(sChaveLog, "CalculoPerfilRisco",
                    sLogHTT + "Chamada Blessexn.CalculoPerfilRisco=" + xmlCalculoPerfilRisco, String.Empty);
                Retorno<TOCalculoPerfilRisco> retCalculoPerfilRisco = rnServicosExternos.CalculoPerfilRisco(toCalculoPerfilRisco);
                if (!retCalculoPerfilRisco.OK)
                {
                    return this.Infra.Retornar(retCalculoPerfilRisco);
                }
                xmlCalculoPerfilRisco = Conversor.Serializar<TOCalculoPerfilRisco>(retCalculoPerfilRisco.Dados);
                rnGenericas.GravaLogBle(sChaveLog, "CalculoPerfilRisco",
                    sLogHTT + "Retorno Blessexn.CalculoPerfilRisco" + xmlCalculoPerfilRisco, String.Empty);
                return this.Infra.Retornar(retCalculoPerfilRisco);
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, "CalculoPerfilRisco",
                    sLogHTT + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obter limites contratados referentes aos campos BIG.LIM_PROD_CLI_MES_BLE.</summary>
        /// <param name="xmlClienteContratado">XML de entrada para obter limites.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument ClienteContratado(String xmlClienteContratado)
        {
            String sVersao = "UDS045-03/10/2024";
            String sChaveLog = "Blessexn_Servicos_Externos_WS_ClienteContratado";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                rnGenericas.GravaLogBle(sChaveLog, "ClienteContratado", sLogHTT + "Inicio. Versao='" + sVersao + "', GravaLogHTT=" + sGravaLogHTT, "00");

                TOLimiteNegociado toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlClienteContratado);
                toLimiteNegociado.GravaLogHTT = sGravaLogHTT;
                String xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);

                Bleslnxn.LimiteNegociadoGerenciar rnGerenciar = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociadoGerenciar>();

                rnGenericas.GravaLogBle(sChaveLog, "ClienteContratado", sLogHTT +
                    "Chamada Bleslnxn.ObterPropostaAtiva=" + xmlDados, "10");
                Retorno<TOLimiteNegociado> retPropostaAtiva = rnGerenciar.ObterPropostaAtiva(toLimiteNegociado);
                if (!retPropostaAtiva.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, "ClienteContratado", sLogHTT +
                        "Falha Bleslnxn.ObterPropostaAtiva. Motivo=" + retPropostaAtiva.Mensagem.ParaOperador, "10");
                    return this.Infra.Retornar(retPropostaAtiva);
                }
                xmlClienteContratado = Conversor.Serializar<TOLimiteNegociado>(retPropostaAtiva.Dados);
                rnGenericas.GravaLogBle(sChaveLog, "ClienteContratado", sLogHTT + "Retorno Bleslnxn.ObterPropostaAtiva=" + xmlClienteContratado, "20");
                return this.Infra.Retornar(retPropostaAtiva);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obter dados do operador logado.</summary>
        /// <param name="xmlDadosOperador">XML de entrada para obter limites.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument DadosOperador(String xmlDadosOperador)
        {
            String sVersao = "UDS045-03/10/2024";
            String sChaveLog = "Blessexn_Servicos_Externos_WS_DadosOperador";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                rnGenericas.GravaLogBle(sChaveLog, "DadosOperador", sLogHTT + "Inicio. Versao='" + sVersao + "', GravaLogHTT=" + sGravaLogHTT, "00");

                Blesguxn.ComunicaBgu rnComunicaBGU = this.Infra.InstanciarRN<Blesguxn.ComunicaBgu>();

                rnGenericas.GravaLogBle(sChaveLog, "DadosOperador", sLogHTT +
                    "Chamada Blesguxn.DadosOperador=" + this.Infra.Usuario.Matricula, "10");
                Retorno<TOBguOperador> retDadosOperador = rnComunicaBGU.DadosOperador(sLogHTT, this.Infra.Usuario.Matricula);
                if (!retDadosOperador.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, "DadosOperador", sLogHTT +
                        "Falha Blesguxn.DadosOperador. Motivo=" + retDadosOperador.Mensagem.ParaOperador, "10");
                    return this.Infra.Retornar(retDadosOperador);
                }
                xmlDadosOperador = Conversor.Serializar<TOBguOperador>(retDadosOperador.Dados);
                rnGenericas.GravaLogBle(sChaveLog, "DadosOperador", sLogHTT + "Retorno Blesguxn.DadosOperador=" + xmlDadosOperador, "20");
                return this.Infra.Retornar(retDadosOperador);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Serviço para chamada do BVK comunicar que cliente visualizou proposta</summary>
        /// <param name="xmlDados">XML de entrada para registrar proposta.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument AtualizaProcessoReducao(String xmlDados)
        {
            String sVersao = "UDS045-03/10/2024";
            String sChaveLog = "Blessexn_Servicos_Externos_WS_AtualizaProcessoReducao";
            String sRotina = "Atualiza_Processo_Reducao";
            String sCodCliente = String.Empty;
            String sNumCliente = String.Empty;
            String sNcCliente = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GravaLogHTT=" + sGravaLogHTT, "00");

                Blesyaxn.InterfaceBYA rnInterfaceBYA = this.Infra.InstanciarRN<Blesyaxn.InterfaceBYA>();

                TOBvkAtualizaReducao toBvkAtualizaReducao = Conversor.DeserializarParaTO<TOBvkAtualizaReducao>(xmlDados);
                if (!toBvkAtualizaReducao.GravaLogHTT.FoiSetado)
                {
                    toBvkAtualizaReducao.GravaLogHTT = sGravaLogHTT;
                }
                if (toBvkAtualizaReducao.CodigoCliente.FoiSetado)
                {
                    sCodCliente = toBvkAtualizaReducao.CodigoCliente;
                }

                TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
                if (sCodCliente != String.Empty)
                {
                    sCodCliente = sCodCliente.PadLeft(14, '0');
                    sNumCliente = sCodCliente.Substring(3, 9);
                    sNcCliente = sCodCliente.Substring(12, 2);

                    toClienteProcBya.NumCliente = Convert.ToInt32(sNumCliente);
                    toClienteProcBya.Num2Cliente = 0;
                    toClienteProcBya.NcCliente = Convert.ToInt16(sNcCliente);
                }

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada Blesyaxn.BvkReativarProcessoPF=" + xmlDados, "10");
                Retorno<TOClienteProcBya> retReativar = rnInterfaceBYA.BvkReativarProcessoPF(toClienteProcBya);
                if (!retReativar.OK)
                {
                    return this.Infra.Retornar(retReativar);
                }
                xmlDados = Conversor.Serializar<TOClienteProcBya>(retReativar.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Retorno Blesyaxn.BvkReativarProcessoPF=" + xmlDados, "20");
                return this.Infra.Retornar(retReativar);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Listar historico de concessoes para chamada do BRM.</summary>
        /// <param name="xmlHistoricoConcessoes">XML de entrada para obter concessoes.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument HistoricoConcessoes(String xmlHistoricoConcessoes)
        {
            String sChaveLog = "Blessexn_Servicos_Externos_WS_HistoricoConcessoes";
            String sVersao = "UEIC2060P-03/10/2024";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region DECLARACAO VARIAVEIS
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                rnGenericas.GravaLogBle(sChaveLog, "HistoricoConcessoes", sLogHTT + "Inicio. Versao='" + sVersao + "', GravaLogHTT=" + sGravaLogHTT, "00");
                #endregion

                TOLimiteNegociado toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlHistoricoConcessoes);
                toLimiteNegociado.GravaLogHTT = sGravaLogHTT;
                String xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);

                Blessexn.ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<Blessexn.ServicosExternos>();

                rnGenericas.GravaLogBle(sChaveLog, "HistoricoConcessoes", sLogHTT +
                    "Chamada Blessexn.HistoricoConcessoes=" + xmlDados, "10");
                Retorno<List<TOLimiteNegociado>> retHistConcessoes = rnServicosExternos.HistoricoConcessoes(toLimiteNegociado);
                if (!retHistConcessoes.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, "HistoricoConcessoes", sLogHTT +
                        "Falha Blessexn.HistoricoConcessoes. Motivo=" + retHistConcessoes.Mensagem.ParaOperador, "10");
                    return this.Infra.Retornar(retHistConcessoes);
                }
                xmlHistoricoConcessoes = Conversor.Serializar<List<TOLimiteNegociado>>(retHistConcessoes.Dados);
                rnGenericas.GravaLogBle(sChaveLog, "HistoricoConcessoes", sLogHTT +
                    "Retorno Blessexn.HistoricoConcessoes=" + xmlHistoricoConcessoes, "20");
                return this.Infra.Retornar(retHistConcessoes);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obtém os indicadores BLE.</summary>
        /// <param name="xmlParametros">XML de entrada para obter concessoes.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument ObterIndicadoresBle(String xmlParametros)
        {
            String sVersao = "UAS2428P-22/09/2025";
            String sChaveLog = "Blessexn_Servicos_Externos_WS_ObterIndicadoresBle";
            String sRotina = "ObterIndicadoresBle";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Inicio Blessexn_ServicosExternosWebService/" + sRotina + ". Versao='" + sVersao + "'", "10");

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada Blessexn.ObterIndicadoresBle=" + xmlParametros, "10");
                TOIndicadoresBle toIndicadoresBle = Conversor.DeserializarParaTO<TOIndicadoresBle>(xmlParametros);
                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();
                var retorno = rnServicosExternos.ObterIndicadoresBle(toIndicadoresBle);
                if (!retorno.OK)
                {
                    return this.Infra.Retornar(retorno);
                }
                String xmlRetorno = Conversor.Serializar<TOIndicadoresBle>(retorno.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Retorno Blessexn.ObterIndicadoresBle=" + xmlRetorno, "20");
                return this.Infra.Retornar(retorno);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Encerra o produto cartao de uma concessao PF sem atualizar o canal/BSS.</summary>
        /// <param name="xmlTOLimiteNegociado">XML com NumCliente, NcCliente e CodOperadorEnc.</param>
        /// <returns>XML com o retorno da regra de encerramento, incluindo as mensagens 691 e 938.</returns>
        [WebMethod()]
        public XmlDocument EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(String xmlTOLimiteNegociado)
        {
            String etapa = "Entrada";
            String correlacao = Guid.NewGuid().ToString("N");
            const String ROTINA = "EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal";
            try
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, "Inicio");
                etapa = "DeserializarParaTO";
                TOLimiteNegociado toLimiteNegociado =
                    Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlTOLimiteNegociado);

                etapa = "CamposEntrada";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa,
                    this.DescreverCamposLimites(toLimiteNegociado));

                etapa = "InstanciarRN.EncerramentoDeLimitesCartaoMixPF";
                EncerramentoDeLimitesCartaoMixPF rnEncerramento =
                    this.Infra.InstanciarRN<EncerramentoDeLimitesCartaoMixPF>();

                etapa = "ExecutarRN.EncerramentoDeLimitesCartaoMixPF";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, "Inicio RN");
                Retorno<Int32> retorno =
                    rnEncerramento.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(toLimiteNegociado);

                etapa = "RetornoRN";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa,
                    "OK=" + retorno.OK + "; Mensagem=" +
                    (retorno.Mensagem == null ? String.Empty : retorno.Mensagem.ParaOperador));
                etapa = "SerializarRetorno";
                return this.Infra.Retornar(retorno);
            }
            catch (Exception ex)
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Altera o limite de cartao PF, incluindo o fluxo BYA e a atualizacao BSS previstos na regra.</summary>
        /// <param name="xmlTOLimiteNegociado">XML com os dados da alteracao do limite negociado.</param>
        /// <returns>XML com o retorno da regra de alteracao.</returns>
        [WebMethod()]
        public XmlDocument AlterarLimiteCartaoSemAtualizacaoNoCanal(String xmlTOLimiteNegociado)
        {
            String etapa = "Entrada";
            String correlacao = Guid.NewGuid().ToString("N");
            const String ROTINA = "AlterarLimiteCartaoSemAtualizacaoNoCanal";
            try
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, "Inicio");
                etapa = "DeserializarParaTO";
                TOLimiteNegociado toLimiteNegociado =
                    Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlTOLimiteNegociado);

                etapa = "CamposEntrada";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa,
                    this.DescreverCamposLimites(toLimiteNegociado));

                etapa = "InstanciarRN.AlteracaoDeLimitesCartaoMixPF";
                AlteracaoDeLimitesCartaoMixPF rnAlteracao =
                    this.Infra.InstanciarRN<AlteracaoDeLimitesCartaoMixPF>();

                etapa = "InstanciarRN.Comunicacao";
                Bergs.Ble.Blesexxn.Comunicacao rnComunicacao =
                    this.Infra.InstanciarRN<Bergs.Ble.Blesexxn.Comunicacao>();
                TradutorBya rnTradutorBya = this.Infra.InstanciarRN<TradutorBya>();

                etapa = "ExecutarRN.AlteracaoDeLimitesCartaoMixPF";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, "Inicio RN");
                Retorno<Int32> retorno =
                    rnAlteracao.AlterarLimiteCartaoSemAtualizacaoNoCanal(
                        toLimiteNegociado, rnComunicacao, rnTradutorBya);

                etapa = "RetornoRN";
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa,
                    "OK=" + retorno.OK + "; Mensagem=" +
                    (retorno.Mensagem == null ? String.Empty : retorno.Mensagem.ParaOperador));
                etapa = "SerializarRetorno";
                return this.Infra.Retornar(retorno);
            }
            catch (Exception ex)
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Consulta os limites contratados e retorna o valor total consolidado para o BUX.</summary>
        /// <param name="xmlTOConsultaLimiteContratadoConsolidado">XML com CPF, agencia, especie e conta.</param>
        /// <returns>XML com os valores individuais e o total consolidado.</returns>
        [WebMethod()]
        public XmlDocument ConsultarLimiteContratadoConsolidado(
            String xmlTOConsultaLimiteContratadoConsolidado)
        {
            String etapa = "Entrada";
            String correlacao = Guid.NewGuid().ToString("N");
            const String ROTINA = "ConsultarLimiteContratadoConsolidado";
            try
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, "Inicio");

                etapa = "DeserializarParaTO";
                TOConsultaLimiteContratadoConsolidado entrada =
                    Conversor.DeserializarParaTO<TOConsultaLimiteContratadoConsolidado>(
                        xmlTOConsultaLimiteContratadoConsolidado);

                etapa = "InstanciarRN.ConsultaLimiteContratadoConsolidado";
                ConsultaLimiteContratadoConsolidado rnConsulta =
                    this.Infra.InstanciarRN<ConsultaLimiteContratadoConsolidado>();

                etapa = "ExecutarRN.ConsultaLimiteContratadoConsolidado";
                Retorno<TOConsultaLimiteContratadoConsolidado> retorno =
                    rnConsulta.Consultar(entrada);

                etapa = "RetornoRN";
                this.LogarDiagnosticoLimites(
                    ROTINA,
                    correlacao,
                    etapa,
                    "OK=" + retorno.OK + "; Mensagem=" +
                    (retorno.Mensagem == null ? String.Empty : retorno.Mensagem.ParaOperador));

                return this.Infra.Retornar(retorno);
            }
            catch (Exception ex)
            {
                this.LogarDiagnosticoLimites(ROTINA, correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Reativa o processo para PF..</summary>
        /// <param name="xmlTOLimiteNegociado">XML de entrada para obter concessoes.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument FinalizarProcesso(String xmlTOLimiteNegociado)
        {
            String etapa = "Entrada";
            String correlacao = Guid.NewGuid().ToString("N");
            String sVersao = "UAS2428P-14/01/2026";
            String sChaveLog = "Blessexn_WS_FinalizarProcesso";
            String sRotina = "FinalizarProcesso";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                this.LogarDiagnosticoLimites(sRotina, correlacao, etapa,
                    "Rota BCG/BYA; este metodo nao encerra o cartao.");
                etapa = "ObterGravaLogHTT";
                if (sGravaLogHTT == "NAO")
                {
                    sGravaLogHTT = this.ObterGravaLogHTT("BCG", 2, "Blessexn_ServicosExternosWebService", sRotina);
                }

                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Inicio Blessexn_ServicosExternosWebService/" + sRotina + ". Versao='" + sVersao + "'", "10");

                Blessexn.ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<Blessexn.ServicosExternos>();

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada DeserializarParaTO=" + xmlTOLimiteNegociado, String.Empty);
                etapa = "DeserializarParaTO";
                TOLimiteNegociado toLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlTOLimiteNegociado);
                etapa = "ValidarCamposFinalizarProcesso";
                this.LogarDiagnosticoLimites(sRotina, correlacao, etapa,
                    this.DescreverCamposLimites(toLimiteNegociado));
                if (toLimiteNegociado == null)
                {
                    return this.Infra.Retornar(this.Infra.RetornarFalha<Int32>(
                        new Bergs.Pwx.Pwxoiexn.Mensagens.CampoObrigatorioMensagem("TO_LIMITE_NEGOCIADO em FinalizarProcesso")));
                }
                if (!toLimiteNegociado.CodCliente.FoiSetado)
                {
                    this.LogarDiagnosticoLimites(sRotina, correlacao, etapa, "Campo ausente: COD_CLIENTE");
                    return this.Infra.Retornar(this.Infra.RetornarFalha<Int32>(
                        new Bergs.Pwx.Pwxoiexn.Mensagens.CampoObrigatorioMensagem("COD_CLIENTE em FinalizarProcesso (rota BCG/BYA)")));
                }
                etapa = "CopiarCssIdParaIdContratoBcg";
                if (toLimiteNegociado.CssId.FoiSetado && !toLimiteNegociado.IdContratoBcg.FoiSetado)
                {
                    toLimiteNegociado.IdContratoBcg = toLimiteNegociado.CssId;
                }
                if (!toLimiteNegociado.IdContratoBcg.FoiSetado)
                {
                    this.LogarDiagnosticoLimites(sRotina, correlacao, etapa, "Campo ausente: ID_CONTRATO_BCG (CSS_ID tambem nao informado)");
                    return this.Infra.Retornar(this.Infra.RetornarFalha<Int32>(
                        new Bergs.Pwx.Pwxoiexn.Mensagens.CampoObrigatorioMensagem("ID_CONTRATO_BCG em FinalizarProcesso (rota BCG/BYA)")));
                }
                if (!toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    toLimiteNegociado.GravaLogHTT = sGravaLogHTT;
                }
                etapa = "SerializarEntradaFinalizarProcesso";
                String sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);

                etapa = "LerCodCliente";
                String codCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(14, '0');
                String numCliente = codCliente.Substring(3, 9);
                String ncCliente = codCliente.Substring(12, 2);
                String btrCliente = String.Concat(numCliente, ncCliente);
                etapa = "LogIdContratoBcg";
                String idContratoBcgLog = toLimiteNegociado.IdContratoBcg.FoiSetado
                    ? toLimiteNegociado.IdContratoBcg.LerConteudoOuPadrao()
                    : String.Empty;
                rnGenericas.GravaBTR(btrCliente, "BLE-MP002", sChaveLog, "Dados: GRAVA_LOG_HTT='" + sGravaLogHTT + "', CssId= '" + idContratoBcgLog + "'");

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "sXmlDados=" + sXmlDados, String.Empty);

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada Blessexn.FinalizarProcesso", String.Empty);
                etapa = "ExecutarRN.FinalizarProcesso";
                Retorno<Int32> retFinalizar = rnServicosExternos.FinalizarProcesso(toLimiteNegociado);
                if (!retFinalizar.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                        "Falha Blessexn.FinalizarProcesso. Motivo=" + retFinalizar.Mensagem.ParaOperador, "10");
                    return this.Infra.Retornar(retFinalizar);
                }
                return this.Infra.Retornar(retFinalizar);
            }
            catch (Exception ex)
            {
                this.LogarDiagnosticoLimites(sRotina, correlacao, etapa, ex.ToString());
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Registra apenas o preenchimento dos campos, sem converter wrappers em valores.</summary>
        private String DescreverCamposLimites(TOLimiteNegociado entrada)
        {
            if (entrada == null)
            {
                return "TO_LIMITE_NEGOCIADO=null";
            }
            return "FoiSetado: NUM_CLIENTE=" + entrada.NumCliente.FoiSetado +
                "; NUM2_CLIENTE=" + entrada.Num2Cliente.FoiSetado +
                "; NC_CLIENTE=" + entrada.NcCliente.FoiSetado +
                "; COD_OPERADOR_ENC=" + entrada.CodOperadorEnc.FoiSetado +
                "; TIPO_PESSOA=" + entrada.TipoPessoa.FoiSetado +
                "; COD_CLIENTE=" + entrada.CodCliente.FoiSetado +
                "; CSS_ID=" + entrada.CssId.FoiSetado +
                "; ID_CONTRATO_BCG=" + entrada.IdContratoBcg.FoiSetado +
                "; GRAVA_LOG_HTT=" + entrada.GravaLogHTT.FoiSetado;
        }

        /// <summary>Identifica a rota, a chamada e a revisao do diagnostico.</summary>
        /// <returns>Nulo quando o log e gravado; XML de tratamento quando ocorre falha no log.</returns>
        private XmlDocument LogarDiagnosticoLimites(String rotina, String correlacao, String etapa, String detalhe)
        {
            String mensagem = "Diagnostico=BLE-LIMITES-20260909-02; Correlacao=" + correlacao +
                "; Metodo=" + rotina + "; Etapa=" + etapa +
                "; Componente=Blessexn.ServicosExternosWebService; RevisaoDiagnostico=20261021-01" +
                "; " + detalhe;
            try
            {
                Blesrgxn.RotinasGenericas rn = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                rn.GravaLogBle("Blessexn_WS_DiagnosticoLimites", rotina, mensagem, String.Empty);
                return null;
            }
            catch (Exception erroLog)
            {
                return this.Infra.TratarExcecao(erroLog);
            }
        }

        /// <summary>Cancela 1 processo de PF.</summary>
        /// <param name="xmlTOLimiteNegociado">XML de entrada para cancelar uma concessao.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument CancelarProcessoPF(String xmlTOLimiteNegociado)
        {
            try
            {
                TOLimiteNegociado tOLimiteNegociado = Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlTOLimiteNegociado);
                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();
                Retorno<TOClienteProcBya> retCancelarProcessoPF = rnServicosExternos.CancelarProcessoPF(tOLimiteNegociado);
                if (!retCancelarProcessoPF.OK)
                {
                    return this.Infra.Retornar(retCancelarProcessoPF);
                }
                return this.Infra.Retornar(retCancelarProcessoPF);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Prepara a concessao Mix PF para o Termo Unico sem emitir o PDF no BLE.</summary>
        /// <param name="xmlTOMixProdutosPF">XML do TO de concessao Mix PF.</param>
        /// <returns>XML com os dados da concessao ou as informacoes da falha.</returns>
        [WebMethod()]
        public XmlDocument PrepararConcessaoTermoUnico(String xmlTOMixProdutosPF)
        {
            try
            {
                TOMixProdutosPF concessao = Conversor.DeserializarParaTO<TOMixProdutosPF>(xmlTOMixProdutosPF);
                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();
                return this.Infra.Retornar<TOMixProdutosPF>(
                    rnServicosExternos.PrepararConcessaoTermoUnico(concessao));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Consulta os parametros do Termo Unico para o BCG.</summary>
        /// <param name="xmlTODocumentoTermoUnico">XML de identificacao do cliente e do processo.</param>
        /// <returns>XML com modelo e parametros do documento ou falha da consulta.</returns>
        [WebMethod()]
        public XmlDocument ObterParametrosDocumentacao(String xmlTODocumentoTermoUnico)
        {
            try
            {
                TODocumentoTermoUnico entrada =
                    Conversor.DeserializarParaTO<TODocumentoTermoUnico>(xmlTODocumentoTermoUnico);
                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();
                Retorno<TODocumentoTermoUnicoRetorno> retorno =
                    rnServicosExternos.ObterParametrosDocumentacao(entrada);
                if (!retorno.OK)
                {
                    return this.Infra.Retornar<TODocumentoTermoUnicoRetorno>(retorno);
                }

                return TermoUnico.MontarXmlSucesso(retorno.Dados, retorno.Mensagem.ParaUsuario);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Grava o identificador do Termo Unico assinado para a reimpressao no BLE.</summary>
        /// <param name="xmlTODocumentoTermoUnico">XML de identificacao do cliente e do processo com o UID_BJT.</param>
        /// <returns>XML com a identificacao do documento confirmado ou as informacoes da falha.</returns>
        [WebMethod()]
        public XmlDocument ConfirmarAssinaturaTermoUnico(String xmlTODocumentoTermoUnico)
        {
            try
            {
                TODocumentoTermoUnicoAssinatura entrada =
                    Conversor.DeserializarParaTO<TODocumentoTermoUnicoAssinatura>(xmlTODocumentoTermoUnico);
                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();
                Retorno<TODocumentoTermoUnicoRetorno> retorno =
                    rnServicosExternos.ConfirmarAssinaturaTermoUnico(entrada);
                if (!retorno.OK)
                {
                    return this.Infra.Retornar<TODocumentoTermoUnicoRetorno>(retorno);
                }

                return TermoUnico.MontarXmlSucesso(retorno.Dados, retorno.Mensagem.ParaUsuario);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Lista documentos para onboarding.</summary>
        /// <param name="xmlTOBcgDocumento">XML de entrada para cancelar uma concessao.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument ListarDocumentosParaOnboarding(String xmlTOBcgDocumento)
        {
            String sVersao = "UAS2428P-22/09/2025";
            String sChaveLog = "Blessexn_WS_Listar_Documentos_Para_Onboarding";
            String sRotina = "ListarDocumentosParaOnboarding";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Inicio Blessexn_ServicosExternosWebService/" + sRotina + ". Versao='" + sVersao + "'", "10");

                ServicosExternos rnServicosExternos = this.Infra.InstanciarRN<ServicosExternos>();

                TOBcgDocumento toBcgDocumento = Conversor.DeserializarParaTO<TOBcgDocumento>(xmlTOBcgDocumento);
                String sXmlDados = Conversor.Serializar<TOBcgDocumento>(toBcgDocumento);

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada Blessexn.ListarDocumentosParaOnboarding=" + sXmlDados, String.Empty);
                Retorno<List<TOBcgDocumento>> retorno = rnServicosExternos.ListarDocumentosParaOnboarding(toBcgDocumento);
                if (!retorno.OK)
                {
                    return this.Infra.Retornar<List<TOBcgDocumento>>(retorno);
                }
                sXmlDados = Conversor.Serializar<List<TOBcgDocumento>>(retorno.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Retorno Blessexn.ListarDocumentosParaOnboarding=" + sXmlDados, String.Empty);

                return this.Infra.Retornar<List<TOBcgDocumento>>(retorno);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }

        /// <summary>Obter limites contratados referentes aos campos BIG.ESPECIE_EXTRA.</summary>
        /// <param name="xmlToEspecieExtra">XML de entrada para obter limites.</param>
        /// <returns>XML de retorno contendo as informacoes de resposta ou de erro.</returns>
        [WebMethod()]
        public XmlDocument ConsultarExtraContabilDepositoDestino(String xmlToEspecieExtra)
        {
            String sChaveLog = "Blessexn_Servicos_Externos_WS_ConsultarExtraContabilDepositoDestino";
            try
            {
                Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                TOEspecieExtra to = new TOEspecieExtra();
                to = Conversor.DeserializarParaTO<TOEspecieExtra>(xmlToEspecieExtra);

                if (to.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = to.GravaLogHTT;
                }
                String sRotina = "ConsultarExtraContabilDepositoDestino";
                String sUsuario = this.Infra.Usuario.Matricula;
                if (sUsuario == "W00032")
                {
                    sRotina = sRotina + "|" + sGravaLogHTT;
                }
                rnGenericas.GravaLogBle(sChaveLog, sRotina, "Chamada Blessexn.ConsultarExtraContabilDepositoDestino=" + xmlToEspecieExtra, "10");

                EspecieExtra rn = this.Infra.InstanciarRN<EspecieExtra>();
                Retorno<TOEspecieExtra> ret = rn.ConsultarExtraContabilDepositoDestino(to);
                if (!ret.OK)
                {
                    return this.Infra.Retornar(ret);
                }
                xmlToEspecieExtra = Conversor.Serializar<TOLimiteNegociado>(ret.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sRotina, "Retorno Blessexn.ConsultarExtraContabilDepositoDestino=" + xmlToEspecieExtra, "20");
                return this.Infra.Retornar(ret);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao(ex);
            }
        }
        #endregion

        #region METODOS PRIVADOS
        /// <summary>Rotia para obter dados da tabela BLE.PARAMETROS_EXT</summary>
        /// <param name="sistema">SISTEMA EXTERNO</param>
        /// <param name="sequencia">CÓDIGO SEQUENCIA SISTEMA</param>
        /// <param name="programa">NOME WEBSERVICE</param>
        /// <param name="metodo">METODO WEBSERVICE</param>
        /// <returns></returns>
        private String ObterGravaLogHTT(String sistema, Int16 sequencia, String programa, String metodo)
        {
            String sXmlDados = String.Empty;

            #region PARAMETROS_EXT - OBTER
            ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<ParametrosExt>();

            TOParametrosExt toParametros = new TOParametrosExt();
            toParametros.Sistema = sistema;
            toParametros.SeqSistema = sequencia;
            toParametros.Programa = programa;
            toParametros.Metodo = metodo;
            sXmlDados = Conversor.Serializar<TOParametrosExt>(toParametros);

            Retorno<TOParametrosExt> retParametrosObter = rnParametrosExt.Obter(toParametros);
            if (!retParametrosObter.OK)
            {
                return sGravaLogHTT;
            }
            TOParametrosExt toRetObter = retParametrosObter.Dados;
            sXmlDados = Conversor.Serializar<TOParametrosExt>(toRetObter);
            sGravaLogHTT = toRetObter.GravaLogHtt;
            #endregion

            return sGravaLogHTT;
        }
        #endregion
    }
}
