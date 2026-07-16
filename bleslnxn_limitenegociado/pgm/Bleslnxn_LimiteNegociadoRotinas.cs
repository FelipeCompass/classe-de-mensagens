/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/bleslnxn_limitenegociado/pgm/Bleslnxn_LimiteNegociadoRotinas.cs $
* Revisao        - $Revision: 15706 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleqlnxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Relatorios;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Text;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using Bergs.Ble.Blesmsxn;
using System.Globalization;
using Bergs.Pwx.Pwxoiexn.Btr;

namespace Bergs.Ble.Bleslnxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela LIMITE_NEGOCIADO da base de dados BLE.</summary>
    public class LimiteNegociadoRotinas : AplicacaoRegraNegocio
    {
        #region METODOS PUBLICOS

        #region METODOS BEL
        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toByaAssinaturaDigital">Transfer Object de entrada referente tabela BYA.ASSINATURA_DIGITAL.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOByaAssinaturaDigital> AppRetornoAssinatura(TOByaAssinaturaDigital toByaAssinaturaDigital)
        {
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            String sVersao = "CRE2062L-14.09.2022";
            String sChaveLog = "Bleslnxn_App_Retorno_Assinatura";
            String sGravaRotina = "AppRetornoAssinatura";
            String codCliente = String.Empty;
            String xmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toByaAssinaturaDigital);
            Boolean bBvkComunicacao = false;
            Boolean bRetAssinatura = true;
            String sGravaLogHTT = "NAO";
            String sGravaPonto = String.Empty;
            try
            {
                #region CAMPOS OBRIGATORIOS
                string[] appCamposObrigatorios = this.AppCamposObrigatorios(toByaAssinaturaDigital).Split(';');
                if (appCamposObrigatorios[0] == "S")
                {
                    return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(new CampoObrigatorioMensagem(appCamposObrigatorios[1]));
                }
                #endregion

                if (toByaAssinaturaDigital.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toByaAssinaturaDigital.GravaLogHTT;
                    if (toByaAssinaturaDigital.GravaLogHTT == "SIM")
                    {
                        sGravaPonto = "«";
                    }
                }
                String origemAssinatura = "BANRIDIGITAL";
                if (toByaAssinaturaDigital.OrigemAssinatura.FoiSetado)
                {
                    origemAssinatura = toByaAssinaturaDigital.OrigemAssinatura;
                }
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + xmlDados, "00");

                #region DECLARACAO VARIAVEIS
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                List<TOByaAssinaturaCliente> lstAssinatCliente = toByaAssinaturaDigital.LstAssinaturaCliente;
                TOLimiteNegociado toLimiteNegociado = this.PopularTOLimiteNegociado(toByaAssinaturaDigital);
                String idPropostaBle = toLimiteNegociado.IdPropostaBle;
                xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                Retorno<Boolean> retBoolean;
                Retorno<TOLimiteNegociado> retLimNegoc;
                codCliente = String.Concat(toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0'), toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0'));
                String btrConteudo = String.Empty;
                String sXmlDados = String.Empty;
                Boolean bChamadaBel = true;
                if (origemAssinatura != "BANRIDIGITAL")
                {
                    bChamadaBel = false;
                }
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "App_Retorno_Assinatura_Dados: CodCliente='" + codCliente + "', ChamadaBel='" + bChamadaBel + "', origemAssinatura='" + origemAssinatura + "'", "10");
                #endregion

                #region BYA.CLIENTE_PROCESSO - CONTAR
                TOClienteProcBya toContar = this.PopularTOClienteProcBya(toLimiteNegociado);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da Rotina Blesexxn.ByaClienteProcessoContar=" + xmlDados, "20");
                Retorno<Int64> retContarProc = rnComunicacao.ByaClienteProcessoContar(toContar);
                if (!retContarProc.OK)
                {
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Erro da Rotina Blesexxn.ByaClienteProcessoContar. CodRet='" + retContarProc.Mensagem.Identificador + "', Msg='" + retContarProc.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'", "30");
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-A9000", "SELECT_APP_REOTRNO_ASSINATURA", "Erro da Rotina Blesexxn.ByaClienteProcessoContar. CodRet='" + retContarProc.Mensagem.Identificador + "', Msg='" + retContarProc.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'");
                    return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(retContarProc.Mensagem);
                }
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Retorno da Rotina Blesexxn.ByaClienteProcessoContar=" + retContarProc.Dados, "40");
                if (retContarProc.Dados == 0)
                {
                    #region TO_BYA_RETORNO
                    String sIndAssinatura = this.AppValidaIndAssinatura(sGravaPonto, toLimiteNegociado);
                    string[] oParametrosFim = { sIndAssinatura, "Processo do cliente não encontrado.", "N" };
                    TOByaAssinaturaDigital toRetornoApp = this.PopularTOByaAssinaturaDigital(oParametrosFim, true, -1);
                    sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toRetornoApp);
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Fim. toAppRetorno=" + sXmlDados, "50");
                    #endregion

                    return this.Infra.RetornarSucesso(toRetornoApp, new OperacaoRealizadaMensagem("App Retorno Assinatura"));
                }
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da Rotina Bleslnxn.AppObterProposta=" + xmlDados, "60");
                Retorno<TOLimiteNegociado> retObterProposta = this.AppObterProposta(toLimiteNegociado);
                if (!retObterProposta.OK)
                {
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Erro da Rotina Bleslnxn.AppObterProposta. CodRet='" + retObterProposta.Mensagem.Identificador + "', Msg='" + retObterProposta.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'", "70");
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-A9000", "SELECT_APP_REOTRNO_ASSINATURA", "Erro da Rotina Bleslnxn.AppObterProposta. CodRet='" + retObterProposta.Mensagem.Identificador + "', Msg='" + retObterProposta.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'");
                    return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(retObterProposta.Mensagem);
                }
                toLimiteNegociado = retObterProposta.Dados;
                xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Dados_Proposta=" + xmlDados, "80");
                xmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toByaAssinaturaDigital);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Dados_Assinatura=" + xmlDados, "90");
                #endregion

                #region GERENCIA PROCESSO
                Int16 codRetorno = -1;
                String codOperador = String.Empty;
                String agenciaOperador = String.Empty;
                String identificador = String.Empty;
                TOClienteProcBya toRetorno = new TOClienteProcBya();
                toRetorno.CodRetorno = codRetorno;
                String indTelaBss = "N";
                String mensagemOrigem = "Mensagem não definida.";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da rotina Bleslnxn.AppProcessoBya, bChamadaBel='" + bChamadaBel + "'", "100");
                Retorno<TOClienteProcBya> retAppProcessoBya = this.AppProcessoBya(sGravaPonto, toLimiteNegociado, toByaAssinaturaDigital, bChamadaBel);
                if (!retAppProcessoBya.OK)
                {
                    identificador = retAppProcessoBya.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Valida_Retorno_Bya: identificador='" + identificador + "', bChamadaBel='" + bChamadaBel + "'", "110");
                    if (bChamadaBel && identificador != "50" && identificador != "77" && identificador != "151" && identificador != "152" && identificador != "213")
                    {
                        identificador = "313";
                    }
                    mensagemOrigem = retAppProcessoBya.Mensagem.ParaUsuario.ToString();
                    bRetAssinatura = false;
                    btrConteudo = "Erro ao tentar registrar IdProcessoAssin=" + toByaAssinaturaDigital.IdProcessoAssin + ". Motivo=" + mensagemOrigem + ". CodRet=" + retAppProcessoBya.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + btrConteudo, "120");
                    mensagemOrigem = btrConteudo;
                    if (identificador == "151" || identificador == "152" || identificador == "213")
                    {
                        mensagemOrigem = retAppProcessoBya.Mensagem.ParaUsuario.ToString();
                        if (identificador == "152" || identificador == "213")
                        {
                            mensagemOrigem = "PROPOSTA PENDENTE DE ASSINATURA VIA BANRISUL DIGITAL" + mensagemOrigem;
                        }
                    }
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-APP01", "APP_RETORNO_ASSINATURA", btrConteudo + ", identificador=" + identificador);
                }
                xmlDados = String.Empty;
                if (bRetAssinatura)
                {
                    toRetorno = retAppProcessoBya.Dados;
                    mensagemOrigem = toRetorno.DescrProcesso.ToString().Trim() + " COM ASSINATURA DIGITAL " + toByaAssinaturaDigital.IdProcessoAssin + " REALIZADO COM SUCESSO";
                    if (toRetorno.Identificador.FoiSetado)
                    {
                        identificador = toRetorno.Identificador;
                    }
                    if (toRetorno.ParaUsuario.FoiSetado)
                    {
                        mensagemOrigem = toRetorno.ParaUsuario;
                    }
                    xmlDados = Conversor.Serializar<TOClienteProcBya>(toRetorno);
                    codRetorno = toRetorno.CodRetorno;
                }
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Retorno da rotina Bleslnxn.AppProcessoBya. bRetAssinatura='" + bRetAssinatura + "', identificador='" + identificador + "', xmlDados=" + xmlDados, "130");
                #endregion

                #region COMUNICAR ENCERRAMENTO ASSINATURA
                if (codRetorno == -1)
                {
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-00003", sChaveLog, "identificador='" + identificador + "', bRetAssinatura='" + bRetAssinatura + "', mensagemOrigem='" + mensagemOrigem + "', codRetorno='" + codRetorno + "', indTelaBss='" + indTelaBss + "'");
                    if (identificador == "50" || identificador == "77" || identificador == "152" || identificador == "213")
                    {
                        bRetAssinatura = false;
                        if (identificador == "50" || identificador == "77")
                        {
                            mensagemOrigem = "Falha do serviço de Confirmação da Assinatura " + toByaAssinaturaDigital.IdProcessoAssin + ". Motivo='" + mensagemOrigem + "'";
                        }
                        if (identificador == "152" || identificador == "213")
                        {
                            mensagemOrigem = mensagemOrigem + "|ASSINATURA_NAO_PERMITIDA_CONTRATO_BJP";
                        }
                    }
                    if (identificador == "90")
                    {
                        bRetAssinatura = true;
                        mensagemOrigem = "Retorno do serviço de Confirmação da Assinatura " + toByaAssinaturaDigital.IdProcessoAssin + ". Motivo='Processo do Cliente não encontrado.'";
                    }
                    if (identificador == "313")
                    {
                        #region TO_BYA_RETORNO
                        string[] oParametrosBel = { identificador, mensagemOrigem, indTelaBss };
                        TOByaAssinaturaDigital toRetornoBel = this.PopularTOByaAssinaturaDigital(oParametrosBel, bRetAssinatura, codRetorno);
                        sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toRetornoBel);
                        #endregion

                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Fim. toAppRetorno=" + sXmlDados, "140");
                        return this.Infra.RetornarSucesso(toRetornoBel, new OperacaoRealizadaMensagem("App Retorno Assinatura"));
                    }
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + mensagemOrigem, "150");
                    if (identificador != "50" && identificador != "77" && identificador != "90" && identificador != "152" && identificador != "213")
                    {
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "ParaUsuario=" + retAppProcessoBya.Mensagem.ParaUsuario.ToString(), "160");
                        return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(retAppProcessoBya.Mensagem);
                    }
                }
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Valida_Retorno_Assinatura: bRetAssinatura='" + bRetAssinatura + "', codRetorno='" + codRetorno + "', identificador='" + identificador + "'", "170");
                if (codRetorno == 0)
                {
                    #region ALTERAR DADOS DA PROPOSTA
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da rotina Bleslnxn.AppAlterarDados='N'", "180");
                    retLimNegoc = this.AppAlterarDados(sGravaPonto, toLimiteNegociado, "N", 2);
                    if (!retLimNegoc.OK)
                    {
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Erro da rotina Bleslnxn.AppAlterarDados. Msg=" + retLimNegoc.Mensagem.ParaUsuario, "190");
                        return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(retLimNegoc.Mensagem);
                    }
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Retorno da rotina Bleslnxn.AppAlterarDados", "200");
                    #endregion

                    #region ENVIAR PUSH CLIENTE
                    foreach (TOByaAssinaturaCliente toCliente in lstAssinatCliente)
                    {
                        bBvkComunicacao = false;
                        String numCliente = toCliente.NumCliente.ToString().PadLeft(9, '0');
                        String ncCliente = toCliente.NcCliente.ToString().PadLeft(2, '0');
                        Blebtoxn.TOBvkEnviarComunicacao toBvkEnviar = new Blebtoxn.TOBvkEnviarComunicacao();
                        toBvkEnviar.CodTransacao = 3462;
                        toBvkEnviar.CodCliente = String.Concat(numCliente, ncCliente);
                        toBvkEnviar.Nome = retAppProcessoBya.Dados.NomeCliente.ToString().Trim();

                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da rotina Blesrgxn.BvkEnviarPush=" + Conversor.Serializar<TOBvkEnviarComunicacao>(toBvkEnviar), "210");
                        retBoolean = rnRotinasGenericas.BvkEnviarPush(toBvkEnviar);
                        bBvkComunicacao = true;
                        if (!retBoolean.OK)
                        {
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Erro da rotina Blesrgxn.BvkEnviarPush. Msg=" + retBoolean.Mensagem.ParaUsuario, "220");
                            bRetAssinatura = false;
                            TOLogEvento toLogEvento = new TOLogEvento();
                            toLogEvento.CodigoMensagem = "BLE-BVK01";
                            toLogEvento.ComplementoMensagem.Add("ENVIAR_PUSH", "Erro da rotina Blesrgxn.BvkEnviarPush. Msg=" + retBoolean.Mensagem.ParaUsuario);
                            this.Infra.Auditoria.LogarEvento(toLogEvento);
                        }
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Retorno da rotina Blesrgxn.BvkEnviarPush", "230");
                    }
                    #endregion

                    #region ENVIAR EMAIL OPERADOR

                    #region DADOS EMAIL
                    String sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                    sNumCliente = String.Concat(sNumCliente.Substring(0, 3), ".", sNumCliente.Substring(3, 3), ".", sNumCliente.Substring(6, 3));
                    String sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                    String sCodCliente = String.Concat(sNumCliente, "-", sNcCliente);
                    codOperador = toLimiteNegociado.CodOperador.ToString();
                    agenciaOperador = toLimiteNegociado.AgenciaOperador.ToString();
                    String sAgeOperador = String.Concat("AG", agenciaOperador.PadLeft(4, '0'));
                    String sDestinatarios = String.Concat(codOperador, ";", sAgeOperador);
                    String sDestinatariosDesenv = "B35594;";
                    String sHomologadoresDesenv = "B32443;B31753;B33612;B36617;";
                    if (!sDestinatariosDesenv.Contains(codOperador) && sHomologadoresDesenv.Contains(codOperador))
                    {
                        sDestinatariosDesenv = String.Concat(sDestinatariosDesenv, ";", codOperador);
                    }
                    String sTitulo = String.Concat("CONFIRMAÇÃO DA ASSINATURA PELO CPF ", sCodCliente);
                    String sMensagem = String.Empty;
                    sMensagem = String.Concat(sMensagem, "O Cliente ", sCodCliente, " confirmou a assinatura da PROPOSTA/ALTERAÇÃO/CONTRATAÇÃO AOS PRODUTOS PESSOA FÍSICA BANRISUL no Banrisul Digital e os limites solicitados por você já estão disponíveis para a utilização pelo cliente.");
                    sMensagem = String.Concat(sMensagem, "||Lembramos que havendo a ALTERAÇÃO no LIMITE do Cartão de Crédito esta foi efetuada conforme Normativo 18 - Cheques e Cartões/Cartão de Crédito Banrisul e devem ser observadas as orientações do item Limite de Crédito, deste normativo.");
                    sMensagem = String.Concat(sMensagem, "||A adequação aos valores nos limites de Cartão de Crédito pode ser efetuada no Portal Banrisul, acessando o menu Cartão de Crédito, Pessoa Física, Alteração de Limite.");
                    sMensagem = String.Concat(sMensagem, "||SOLICITAÇÃO DE NOVO Cartão de Crédito é realizada no Portal Banrisul, acessando o menu Cartão de Crédito, Pessoa Física, Solicitar.");

                    TOEnviarEmail toEnviarEmail = new TOEnviarEmail();
                    toEnviarEmail.Destinatarios = sDestinatarios;
                    toEnviarEmail.DestinatariosDesenv = sDestinatariosDesenv;
                    toEnviarEmail.Titulo = sTitulo;
                    toEnviarEmail.Mensagem = sMensagem;
                    xmlDados = Conversor.Serializar<TOEnviarEmail>(toEnviarEmail);
                    #endregion

                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Chamada da rotina Blesrgxn.EnviarEmail=" + xmlDados, "240");
                    retBoolean = rnRotinasGenericas.EnviarEmail(toEnviarEmail);
                    if (!retBoolean.OK)
                    {
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Erro da rotina Blesrgxn.EnviarEmail. Msg=" + retBoolean.Mensagem.ParaUsuario, "250");
                        bRetAssinatura = false;
                        TOLogEvento toLogEvento = new TOLogEvento();
                        toLogEvento.CodigoMensagem = "BLE-BVK01";
                        toLogEvento.ComplementoMensagem.Add("ENVIAR_EMAIL", "Erro da rotina Blesrgxn.EnviarEmail. Msg=" + retBoolean.Mensagem.ParaUsuario);
                        this.Infra.Auditoria.LogarEvento(toLogEvento);
                    }
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Retorno da rotina Blesrgxn.EnviarEmail", "260");
                    #endregion

                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Valida_Ind_Tela_Bss=" + retAppProcessoBya.Dados.IndTelaBss.FoiSetado, "270");
                    if (retAppProcessoBya.Dados.IndTelaBss.FoiSetado)
                    {
                        indTelaBss = retAppProcessoBya.Dados.IndTelaBss;
                    }
                }
                #endregion

                #region TO_BYA_RETORNO
                string[] oParametros = { identificador, mensagemOrigem, indTelaBss };
                TOByaAssinaturaDigital toByaRetorno = this.PopularTOByaAssinaturaDigital(oParametros, bRetAssinatura, codRetorno);
                sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toByaRetorno);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "Fim. toAppRetorno=" + sXmlDados, "280");
                #endregion

                return this.Infra.RetornarSucesso(toByaRetorno, new OperacaoRealizadaMensagem("App Retorno Assinatura"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaPonto + "BvkComunicacao='" + bBvkComunicacao + "', InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                if (bBvkComunicacao)
                {
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-BVK01", sChaveLog, "BvkComunicacao='" + bBvkComunicacao + "', bRetAssinatura='" + bRetAssinatura + ", InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                    return this.Infra.RetornarFalha<TOByaAssinaturaDigital>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalhaBvk, null));
                }
                else
                {
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-00127", sChaveLog, "BvkComunicacao='" + bBvkComunicacao + "', bRetAssinatura='" + bRetAssinatura + "', InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                    return this.Infra.TratarExcecao<TOByaAssinaturaDigital>(ex);
                }
            }
        }
        #endregion

        #region METODOS BBL
        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente tabela LIMITE_NEGOCIADO.</param>
        /// <param name="idContratoBjpNew">Conteudo para alterar.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> AppAlterarProposta(TOLimiteNegociado toLimiteNegociado, String idContratoBjpNew)
        {
            String sGravaPonto = "Bleslnxn_App_Alterar_Proposta";
            String sGravaRotina = "AppAlterarProposta";
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toLimiteNegociado.IdContratoBjp.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ID_CONTRATO_BJP"));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                String codCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(11, '0');
                String idPropostaBle = toLimiteNegociado.IdPropostaBle.ToString().Trim();
                String btrConteudo = String.Empty;
                #endregion

                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Inicio. ID_CONTRATO_NEW='" + idContratoBjpNew + "'", "00");

                TOLimiteNegociado toAlterar = new TOLimiteNegociado();
                toAlterar = toLimiteNegociado;
                toAlterar.IdContratoBjp = idContratoBjpNew;
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, Pwx.Pwxoiexn.Serializacao.Conversor.Serializar<TOLimiteNegociado>(toAlterar), "10");
                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Chamada da rotina Bleslnxn.Alterar. XML=" + Conversor.Serializar<TOLimiteNegociado>(toAlterar), "20");
                    Retorno<Int32> retAlterar = rnLimiteNegociado.Alterar(toAlterar);
                    if (!retAlterar.OK)
                    {
                        btrConteudo = "Erro da Rotina Bleslnxn.Alterar. CodRet='" + retAlterar.Mensagem.Identificador + "', Msg='" + retAlterar.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'";
                        rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, btrConteudo, "30");
                        rnRotinasGenericas.GravaBTR(codCliente, "BLE-A9000", "UPDATE_ID_CONTRATO_BJP", btrConteudo);
                        return this.Infra.RetornarFalha<Int32>(retAlterar.Mensagem);
                    }
                    escopo.EfetivarTransacao();
                    rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Fim", "40");
                    return this.Infra.RetornarSucesso(retAlterar.Dados, new OperacaoRealizadaMensagem("Alteração Proposta"));
                }
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Metodo para Retornar parâmetros de envio para contrato BJP</summary>
        /// <param name="toLimiteNegociado">Transfer Object para chamada da rotina de impressí£o de contratos BJP.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOLimiteNegociado> AppAtualizarTermoBjpPF(TOLimiteNegociado toLimiteNegociado)
        {
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.CodCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("COD_CLIENTE"));
                }
                if (!toLimiteNegociado.IdPropostaBle.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("ID_PROPOSTA_BLE"));
                }
                if (!toLimiteNegociado.IdContratoBjp.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("ID_CONTRATO_BJP"));
                }
                if (toLimiteNegociado.IdPropostaBle.ToString().Trim().Length != 22)
                {
                    string[] oConteudo = { toLimiteNegociado.IdPropostaBle, toLimiteNegociado.IdPropostaBle.ToString().Length.ToString() };
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new MensagensBLE(MensagensBLE.IdsRN.IdPropostaBleTamanho, oConteudo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                String codCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(11, '0');
                String idPropostaBle = toLimiteNegociado.IdPropostaBle.ToString().Trim();
                String numCliente = codCliente.Substring(0, 9);
                String ncCliente = codCliente.Substring(9, 2);
                Bleqlnxn.LimiteNegociado bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
                #endregion

                #region DADOS SERVIÇO
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Inicio", "00");
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Dados_Web_Service: CodCliente='" + codCliente + "', IdPropostaBle='" + idPropostaBle + "'", "10");
                //rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Dados_Id_Proposta_Ble: Ano='" + idPropostaBle.Substring(0, 4) + "', Agencia='" + idPropostaBle.Substring(4, 4) + "', CtaBib='" + idBleCtaBib + "', NumUniqBluSeq='" + idBleNumUniqBluSeq + "'", "20");
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                toLimiteNegociado.NumCliente = Convert.ToInt32(numCliente);
                toLimiteNegociado.Num2Cliente = 0;
                toLimiteNegociado.NcCliente = Convert.ToInt16(ncCliente);
                toLimiteNegociado.TipoPessoa = Blebtoxn.TiposPessoa.Fisica;
                toLimiteNegociado.NumUnicoCredito = idPropostaBle;
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Chamada da Rotina Bleslnxn.AppObterProposta=" + Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado), "30");
                Retorno<TOLimiteNegociado> retObter = this.AppObterProposta(toLimiteNegociado);
                if (!retObter.OK)
                {
                    rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Erro da Rotina Bleslnxn.AppObterProposta. CodRet='" + retObter.Mensagem.Identificador + "', Msg='" + retObter.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'", "40");
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-A9000", "SELECT_ID_CONTRATO_BJP", "Erro da Rotina Bleslnxn.AppObterProposta. CodRet='" + retObter.Mensagem.Identificador + "', Msg='" + retObter.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'");
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retObter.Mensagem);
                }
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Retorno da Rotina Bleslnxn.AppObterProposta", "50");
                #endregion

                TOLimiteNegociado toAlterar = new TOLimiteNegociado();
                toAlterar = retObter.Dados;
                toAlterar.CodCliente = toLimiteNegociado.CodCliente;
                toAlterar.IdPropostaBle = toLimiteNegociado.IdPropostaBle;
                String idContratoBjpOld = retObter.Dados.IdContratoBjp;
                String idContratoBjpNew = toLimiteNegociado.IdContratoBjp;
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Dados_Atualizar_Id_Contrato_Bjp: IdContratoBjp_Old='" + idContratoBjpOld.Trim() + "', IdContratoBjp_New='" + idContratoBjpNew.Trim() + "'", "60");

                #region BLE.LIMITE_NEGOCIADO - ALTERAR
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Chamada da rotina Bleslnxn.AppAlterarProposta", "70");
                Retorno<Int32> retAppAlterarProposta = this.AppAlterarProposta(toAlterar, idContratoBjpNew);
                if (!retAppAlterarProposta.OK)
                {
                    rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Erro da Rotina Bleslnxn.AppAlterarProposta. CodRet='" + retAppAlterarProposta.Mensagem.Identificador + "', Msg='" + retAppAlterarProposta.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'", "80");
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-A9000", "UPDATE_ID_CONTRATO_BJP", "Erro da Rotina Bleslnxn.AppAlterarProposta. CodRet='" + retAppAlterarProposta.Mensagem.Identificador + "', Msg='" + retAppAlterarProposta.Mensagem.ParaUsuario.ToString().Trim() + ", CodCliente=" + codCliente + ", IdPropostaBle=" + idPropostaBle + "'");
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retAppAlterarProposta.Mensagem);
                }
                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Retorno da rotina Bleslnxn.AppAlterarProposta=" + retAppAlterarProposta.Mensagem.ParaUsuario, "90");
                #endregion

                rnRotinasGenericas.GravaLogBle("Bleslnxn_App_Atualizar_Termo_Bjp_PF", "AppAtualizarTermoBjpPF", "Fim", "100");
                return this.Infra.RetornarSucesso(retObter.Dados, new OperacaoRealizadaMensagem("Atualizar ID_CONTRATO_BJP"));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente í  tabela LIMITE_NEGOCIADO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOLimiteNegociado> AppObterProposta(TOLimiteNegociado toLimiteNegociado)
        {
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            String sGravaPonto = "Bleslnxn_App_Obter_Proposta";
            String sGravaLogHTT = String.Empty;
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("NC_CLIENTE"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toLimiteNegociado.NumUnicoCredito.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem("NUM_UNICO_CREDITO"));
                }
                #endregion

                rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Inicio (Bleslnxn.AppObterProposta)");

                Bleqlnxn.LimiteNegociado bdLimiteNegociado;
                Retorno<TOLimiteNegociado> obtencaoLimiteNegociado;
                bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();

                rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Chamada da rotina Bleqlnxn.ObterPropostaApp=" + Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado) + " (Bleslnxn.AppObterProposta)");
                obtencaoLimiteNegociado = bdLimiteNegociado.ObterPropostaApp(toLimiteNegociado);
                if (!obtencaoLimiteNegociado.OK)
                {
                    rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Falha na chamada da rotina Bleqlnxq.ObterPropostaApp. Msg=" + obtencaoLimiteNegociado.Mensagem.ParaUsuario + " (Bleslnxn.AppObterProposta)");
                    if (obtencaoLimiteNegociado.Mensagem.ParaUsuario.ToString().Trim().ToUpper() == "REGISTRO NÃO ENCONTRADO.")
                    {
                        string[] oConteudo = { toLimiteNegociado.IdPropostaBle };
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new MensagensBLE(MensagensBLE.IdsRN.IdPropostaBleNenhumRegistro, oConteudo));
                    }
                    else
                    {
                        return obtencaoLimiteNegociado;
                    }
                }
                rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Retorno da rotina Bleqlnxn.ObterPropostaApp=" + Conversor.Serializar<TOLimiteNegociado>(obtencaoLimiteNegociado.Dados) + " (Bleslnxn.AppObterProposta)");

                rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Fim (Bleslnxn.AppObterProposta)");
                return this.Infra.RetornarSucesso(obtencaoLimiteNegociado.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaPonto(sGravaPonto, sGravaLogHTT + "Exception=" + ex.Message + " (Bleslnxn.AppObterProposta)");
                return this.Infra.TratarExcecao<TOLimiteNegociado>(ex);
            }
        }
        #endregion

        #region METODOS BJP
        /// <summary>Formatar valor em moeda</summary>
        /// <param name="valor">valor a ser formatado</param>
        /// <returns>valor retornado</returns>
        public virtual Retorno<String> BjpFormataValor(String valor)
        {
            String sGravaPonto = "Bleslnxn_Bjp_Formata_Valor";
            String sGravaRotina = "BjpFormataValor";
            Int32 tamanho = 0;
            String moeda = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Inicio", "00");
                String sinal = String.Empty;

                string[] negativo = valor.Split('-');
                if (negativo.Length > 1)
                {
                    sinal = "-";
                    valor = negativo[1];
                }

                tamanho = valor.Length - 3;
                moeda = String.Empty;

                switch (tamanho)
                {
                    case 1:
                        {
                            moeda = String.Concat(valor.Substring(0, 1), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 2:
                        {
                            moeda = String.Concat(valor.Substring(0, 2), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 3:
                        {
                            moeda = String.Concat(valor.Substring(0, 3), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 4:
                        {
                            moeda = String.Concat(valor.Substring(0, 1), ".", valor.Substring(1, 3), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 5:
                        {
                            moeda = String.Concat(valor.Substring(0, 2), ".", valor.Substring(2, 3), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 6:
                        {
                            moeda = String.Concat(valor.Substring(0, 3), ".", valor.Substring(3, 3), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    case 7:
                        {
                            moeda = String.Concat(valor.Substring(0, 1), ".", valor.Substring(1, 3), ".", valor.Substring(4, 3), ",", valor.Substring(tamanho + 1, 2));
                            break;
                        }
                    default:
                        {
                            moeda = "0,00";
                            break;
                        }
                }
                moeda = String.Concat(sinal, moeda);
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Fim. valor='" + valor + "', tamanho='" + tamanho + "', moeda='" + moeda + "', formatado='" + String.Format("{0:C}", Convert.ToDecimal(moeda)) + "'", "10");
                return this.Infra.RetornarSucesso<String>(moeda, new OperacaoRealizadaMensagem("Bjp Formata Valor"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Exception_Valores: valor='" + valor + "', moeda='" + moeda + ", StackTrace=" + ex.StackTrace + ", InnerException=" + ex.InnerException, String.Empty);
                return this.Infra.TratarExcecao<String>(ex);
            }
        }

        /// <summary>Metodo que gera vencimento do produto de acordo com prazo da tabela BLE.PRODUTO_LIM_NEGOC</summary>
        /// <param name="dataNegoc">Vencimento do contrato</param>
        /// <param name="unidadeNegoc">Campo UNIDADE_PRAZO da tabela BLE.PRODUTO_LIM_NEGOC</param>
        /// <param name="prazoNegoc">Campo PRAZO_NEGOC da tabela BLE.PRODUTO_LIM_NEGOC</param>
        /// <returns>Retorna o vencimento do produto</returns>
        public virtual Retorno<DateTime> BjpVencimentoProduto(DateTime dataNegoc, String unidadeNegoc, String prazoNegoc)
        {
            String sGravaPonto = "Bleslnxn_Bjp_Vencimento_Produto";
            String sGravaRotina = "BjpVencimentoProduto";
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            DateTime vencimento = dataNegoc;
            try
            {
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Inicio", "00");
                if (unidadeNegoc == "D")
                {
                    vencimento = dataNegoc.AddDays(Convert.ToDouble(prazoNegoc));
                }
                if (unidadeNegoc == "M")
                {
                    vencimento = dataNegoc.AddMonths(Convert.ToInt32(prazoNegoc));
                }
                if (unidadeNegoc == "A")
                {
                    vencimento = dataNegoc.AddYears(Convert.ToInt32(prazoNegoc));
                }
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Fim. dataNegoc='" + dataNegoc + "', unidadeNegoc='" + unidadeNegoc + "', prazoNegoc='" + prazoNegoc + "', vencimento='" + vencimento + "'", "10");
                return this.Infra.RetornarSucesso<DateTime>(vencimento, new OperacaoRealizadaMensagem("Bjp Vencimento Produto"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sGravaPonto, sGravaRotina, "Exception_Valores: dataNegoc='" + dataNegoc + "', unidadeNegoc='" + unidadeNegoc + "', prazoNegoc='" + prazoNegoc + "', vencimento='" + vencimento + "'", "10");
                return this.Infra.TratarExcecao<DateTime>(ex);
            }
        }
        #endregion

        #endregion

        #region METODOS PRIVADOS
        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="sGravaLogHTT">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimNegoc">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <param name="indOrigemChamada">Flag para atualizar campos do retorno da assinatura: N - não altera dados | B - dados enviados pelo BEL | E - saldo Excedido.</param>
        /// <param name="sitNegociacao">Nova situção negociação da proposta.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private Retorno<TOLimiteNegociado> AppAlterarDados(String sGravaLogHTT, TOLimiteNegociado toLimNegoc, String indOrigemChamada, Int16 sitNegociacao)
        {
            String sChaveLog = "Bleslnxn_App_Alterar_Dados";
            String sGravaRotina = "AppAlterarDados";
            String sGravaPonto = String.Empty;
            String xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimNegoc);
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Inicio. indOrigemChamada='" + indOrigemChamada + "', Dados=" + xmlDados, sGravaPonto);

                #region ASSINATURA_NAO_PERMITIDA_CONTRATO_BJP
                if (indOrigemChamada == "B")
                {
                    Boolean bIdContratoBjp = true;
                    if (!toLimNegoc.IdContratoBjp.FoiSetado)
                    {
                        bIdContratoBjp = false;
                    }
                    if (toLimNegoc.IdContratoBjp == null || toLimNegoc.IdContratoBjp.ToString().Trim() == String.Empty)
                    {
                        bIdContratoBjp = false;
                    }
                    if (!bIdContratoBjp)
                    {
                        String codCliente = String.Concat(toLimNegoc.NumCliente.ToString().PadLeft(9, '0'), toLimNegoc.NcCliente.ToString().PadLeft(2, '0'));
                        codCliente = String.Concat(codCliente.Substring(0, 3), ".", codCliente.Substring(3, 3), ".", codCliente.Substring(6, 3), "-", codCliente.Substring(9, 2));
                        string[] oParametros = { toLimNegoc.IdProcessoAssin.ToString(), codCliente, "ASSINATURA_NAO_PERMITIDA_CONTRATO_BJP" };
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new MensagensBLE(MensagensBLE.IdsRN.ValidaAssinaturaApp, oParametros));
                    }
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                String indAssinaturaApp = toLimNegoc.IndAssinaturaApp;
                #endregion

                #region OBTER PROPOSTA BLE AGENCIA
                sGravaPonto = "10";
                String idContratoBjp = toLimNegoc.IdContratoBjp;
                TOLimiteNegociado toObterLN = new TOLimiteNegociado();
                toObterLN.NumCliente = toLimNegoc.NumCliente;
                toObterLN.Num2Cliente = toLimNegoc.Num2Cliente;
                toObterLN.NcCliente = toLimNegoc.NcCliente;
                toObterLN.TipoPessoa = toLimNegoc.TipoPessoa;
                toObterLN.DthrNegociacaoLg = toLimNegoc.DthrNegociacaoLg;
                xmlDados = Conversor.Serializar<TOLimiteNegociado>(toObterLN);

                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn.Obter=" + xmlDados, sGravaPonto);
                Retorno<TOLimiteNegociado> retObter = rnLimiteNegociado.Obter(toObterLN);
                if (!retObter.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn.Obter. Motivo=" + retObter.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retObter.Mensagem);
                }
                toLimNegoc = retObter.Dados;
                toLimNegoc.IdContratoBjp = idContratoBjp;
                xmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimNegoc);
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.Obter=" + xmlDados, sGravaPonto);
                #endregion

                #region ALTERAR DADOS DA PROPOSTA
                sGravaPonto = "40";
                TOLimiteNegociado toAlterar = new TOLimiteNegociado();
                toAlterar.NumCliente = toLimNegoc.NumCliente;
                toAlterar.Num2Cliente = toLimNegoc.Num2Cliente;
                toAlterar.NcCliente = toLimNegoc.NcCliente;
                toAlterar.TipoPessoa = toLimNegoc.TipoPessoa;
                toAlterar.DthrNegociacaoLg = toLimNegoc.DthrNegociacaoLg;
                toAlterar.UltAtualizacao = toLimNegoc.UltAtualizacao;
                if (indOrigemChamada == "E")
                {
                    sGravaPonto = "50";
                    toAlterar.IndAssinaturaApp = "S";
                    toAlterar.CodOperadorAssin = String.Empty;
                }
                if (indOrigemChamada == "B")
                {
                    sGravaPonto = "60";
                    toAlterar.IdContratoBjp = toLimNegoc.IdContratoBjp;
                    toAlterar.DtAssinatAdesao = DateTime.Today;
                    toAlterar.DtUltImprAdesao = DateTime.Today;
                    toAlterar.IndAssinaturaApp = "A";
                    if (toLimNegoc.IndAssinatConjun != "N")
                    {
                        toAlterar.IndAssinatConjun = "A";
                    }
                    toAlterar.CodOperadorAssin = "W00032";

                    Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();

                    #region OBTER ASSINATURA_CLIENTE
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn.RnValidarCliente", sGravaPonto);
                    Retorno<String> rnValidarCliente = this.RnValidarCliente(sGravaLogHTT, toLimNegoc);
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.RnValidarCliente", sGravaPonto);
                    if (!rnValidarCliente.OK)
                    {
                        sGravaPonto = "70";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn.RnValidarCliente. Motivo=" + rnValidarCliente.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(rnValidarCliente.Mensagem);
                    }
                    Boolean bUpdateCliente = true;
                    String retCliente = rnValidarCliente.Dados;
                    sGravaPonto = "80";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.RnValidarCliente='" + retCliente.Trim() + "'", sGravaPonto);

                    TOByaAssinaturaCliente toAssinCliObter = new TOByaAssinaturaCliente();
                    toAssinCliObter.IdProcessoAssin = toLimNegoc.IdProcessoAssin.LerConteudoOuPadrao();
                    if (retCliente == String.Empty)
                    {
                        toAssinCliObter.NumCliente = toLimNegoc.NumCliente.LerConteudoOuPadrao();
                        toAssinCliObter.Num2Cliente = toLimNegoc.Num2Cliente.LerConteudoOuPadrao();
                        toAssinCliObter.NcCliente = toLimNegoc.NcCliente.LerConteudoOuPadrao();
                    }
                    else
                    {
                        if (retCliente == "PROPOSTA_ASSINADA")
                        {
                            bUpdateCliente = false;
                        }
                        else
                        {
                            toAssinCliObter.NumCliente = Convert.ToInt32(retCliente.Substring(0, 9));
                            toAssinCliObter.Num2Cliente = 0;
                            toAssinCliObter.NcCliente = Convert.ToInt16(retCliente.Substring(9, 2));
                        }
                    }
                    toAssinCliObter.TipoPessoa = "F";
                    xmlDados = Conversor.Serializar<TOByaAssinaturaCliente>(toAssinCliObter);
                    #endregion

                    sGravaPonto = "85";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "bUpdateCliente='" + bUpdateCliente + "'", sGravaPonto);
                    if (bUpdateCliente)
                    {
                        #region ASSINATURA_CLIENTE - OBTER
                        sGravaPonto = "90";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn/ByaAssinaturaClienteObter=" + xmlDados, sGravaPonto);
                        Retorno<TOByaAssinaturaCliente> retClienteObter = rnComunicacao.ByaAssinaturaClienteObter(toAssinCliObter);
                        if (!retClienteObter.OK)
                        {
                            sGravaPonto = "100";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn/ByaAssinaturaClienteObter. Motivo=" + retClienteObter.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<TOLimiteNegociado>(retClienteObter.Mensagem);
                        }
                        toAssinCliObter = retClienteObter.Dados;
                        xmlDados = Conversor.Serializar<TOByaAssinaturaCliente>(toAssinCliObter);
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesexxn/ByaAssinaturaClienteObter=" + xmlDados, sGravaPonto);
                        #endregion

                        #region ASSINATURA_CLIENTE - ALTERAR
                        TOByaAssinaturaCliente toAssinCliAlt = new TOByaAssinaturaCliente();
                        toAssinCliAlt = toAssinCliObter;
                        toAssinCliAlt.IndStatus = "A";
                        toAssinCliAlt.DtAssinatura = DateTime.Today;

                        sGravaPonto = "110";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn/ByaAssinaturaClienteAlterar=" + Conversor.Serializar<TOByaAssinaturaCliente>(toAssinCliAlt), sGravaPonto);
                        Retorno<Int32> retAssinCliente = rnComunicacao.ByaAssinaturaClienteAlterar(toAssinCliAlt);
                        if (!retAssinCliente.OK)
                        {
                            sGravaPonto = "120";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn/ByaAssinaturaClienteAlterar. Motivo=" + retAssinCliente.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<TOLimiteNegociado>(retAssinCliente.Mensagem);
                        }
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesexxn.ByaAssinaturaClienteAlterar", sGravaPonto);
                        #endregion
                    }
                }
                toAlterar.SitNegociacao = sitNegociacao;

                sGravaPonto = "130";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn/Alterar=" + Conversor.Serializar<TOLimiteNegociado>(toAlterar), sGravaPonto);
                Retorno<Int32> retAlterar = rnLimiteNegociado.Alterar(toAlterar);
                if (!retAlterar.OK)
                {
                    sGravaPonto = "140";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn/Alterar. Motivo=" + retAlterar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retAlterar.Mensagem);
                }
                sGravaPonto = "150";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn/Alterar", sGravaPonto);
                #endregion

                sGravaPonto = "160";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso<TOLimiteNegociado>(toLimNegoc, new OperacaoRealizadaMensagem("Alterar Dados da Proposta"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, sGravaPonto);
                return this.Infra.TratarExcecao<TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="toLimiteNegociado">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <param name="oDicSaldo">Dicionario de dados para verificar se produto tem valor contatado no canal.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private Retorno<Boolean> AppControleCliente(TOLimiteNegociado toLimiteNegociado, Dictionary<String, String> oDicSaldo)
        {
            String sChaveLog = "Bleslnxn_App_Controle_Cliente";
            String sGravaRotina = "AppControleCliente";
            String sGravaPonto = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Ble.Blesplxn.ProdutoLimNegoc>();
                Blesccxn.ControleCliente rnControleCliente = this.Infra.InstanciarRN<Ble.Blesccxn.ControleCliente>();
                Retorno<Int32> retInt32;
                Retorno<Int64> retInt64;
                TOProdutoLimNegoc toProdutoLimNegoc = new TOProdutoLimNegoc();
                toProdutoLimNegoc.NumCliente = toLimiteNegociado.NumCliente;
                toProdutoLimNegoc.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg;
                toProdutoLimNegoc.TipoPessoa = toLimiteNegociado.TipoPessoa.Conteudo.ToString();
                TOControleCliente toControleCliente = new TOControleCliente();
                toControleCliente.NumCliente = toLimiteNegociado.NumCliente;
                toControleCliente.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toControleCliente.NcCliente = toLimiteNegociado.NcCliente;
                toControleCliente.TipoPessoa = toLimiteNegociado.TipoPessoa;
                #endregion

                #region BLE.PRODUTO_LIM_NEGOC - LISTAR
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesplxn.Listar=" + Conversor.Serializar<TOProdutoLimNegoc>(toProdutoLimNegoc), sGravaPonto);
                Retorno<List<TOProdutoLimNegoc>> retProdLimNegocListar = rnProdutoLimNegoc.Listar(toProdutoLimNegoc, null);
                if (!retProdLimNegocListar.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesplxn.Listar. Msg=" + retProdLimNegocListar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retProdLimNegocListar.Mensagem);
                }
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesplxn.Listar='" + retProdLimNegocListar.Dados.Count + "'", sGravaPonto);
                List<TOProdutoLimNegoc> lstProdutos = retProdLimNegocListar.Dados;
                #endregion

                #region BLE.CONTROLE_CLIENTE - INCLUIR
                sGravaPonto = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesccxn.Contar=" + Conversor.Serializar<TOControleCliente>(toControleCliente), sGravaPonto);
                retInt64 = rnControleCliente.Contar(toControleCliente);
                if (!retInt64.OK)
                {
                    sGravaPonto = "50";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesccxn.Contar. Msg=" + retInt64.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retInt64.Mensagem);
                }
                sGravaPonto = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesccxn.Contar='" + retInt64.Dados + "'", sGravaPonto);

                if (retInt64.Dados == 0)
                {
                    toControleCliente.DthrPriConcessao = toLimiteNegociado.DthrNegociacaoLg;
                    toControleCliente.TipoPriConcessao = toLimiteNegociado.TipoConcessao;
                    toControleCliente.IndPossuiHist = "N";

                    sGravaPonto = "70";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesccxn.Incluir=" + Conversor.Serializar<TOControleCliente>(toControleCliente), sGravaPonto);
                    retInt32 = rnControleCliente.Incluir(toControleCliente);
                    if (!retInt32.OK)
                    {
                        sGravaPonto = "80";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesccxn.Incluir. Msg=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                    }
                    sGravaPonto = "90";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesccxn.Incluir", sGravaPonto);
                }
                #endregion

                #region BLE.CONTROLE_CLIENTE - ALTERAR
                foreach (TOProdutoLimNegoc toProduto in lstProdutos)
                {
                    if (toProduto.SitProduto != "N")
                    {
                        String sIndControle = oDicSaldo[toProduto.CodProdCred.ToString()];
                        sGravaPonto = "100";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Valida_Controle_Cliente: CodProdCred='" + toProduto.CodProdCred + "', sIndControle='" + sIndControle + "'", sGravaPonto);

                        #region MARCAR CONTROLE_CLIENTE
                        if (sIndControle == "S")
                        {
                            TOControleCliente toMarcarMobile = new TOControleCliente();
                            toMarcarMobile = toControleCliente;
                            toMarcarMobile.CodProdCred = new CampoOpcional<Int32>(toProduto.CodProdCred);

                            sGravaPonto = "110";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesccxn.MarcarContratacaoMobile=" + Conversor.Serializar<TOControleCliente>(toMarcarMobile), sGravaPonto);
                            retInt32 = rnControleCliente.MarcarContratacaoMobile(toMarcarMobile);
                            if (!retInt32.OK)
                            {
                                sGravaPonto = "120";
                                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesccxn.MarcarContratacaoMobile. Msg=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                                return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                            }
                            sGravaPonto = "130";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesccxn.MarcarContratacaoMobile='" + retInt32.Dados + "'", sGravaPonto);
                        }
                        #endregion
                    }
                }
                #endregion

                sGravaPonto = "140";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso<Boolean>(true, new OperacaoRealizadaMensagem("Alterar Controle Cliente"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, sGravaPonto);
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }

        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="sGravaLog">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimNegoc">Transfer Object das tabelas BLE.</param>
        /// <param name="toByaAssinaturaDigital">Transfer Object das tabelas BYA.ASSINATURA_DIGITAL.</param>
        /// <param name="bChamadaBel">Controle para verificar se servico da assinatura veio do aplicativo.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private Retorno<TOClienteProcBya> AppProcessoBya(String sGravaLog, TOLimiteNegociado toLimNegoc, TOByaAssinaturaDigital toByaAssinaturaDigital, Boolean bChamadaBel)
        {
            String sVersao = "CRE2062L-14.09.2022";
            String sChaveLog = "Bleslnxn_App_Processo_Bya";
            String sGravaRotina = "AppProcessoBya";
            String sGravaLogHTT = "NAO";
            String sGravaPonto = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Blesm3xn.ChamadasMm3 rnChamadasMm3 = this.Infra.InstanciarRN<Blesm3xn.ChamadasMm3>();
                Retorno<TOClienteProcBya> retClienteProcesso;
                sGravaPonto = "02";
                String sNumCliente = toLimNegoc.NumCliente.ToString().PadLeft(9, '0');
                sNumCliente = String.Concat(sNumCliente.Substring(0, 3), ".", sNumCliente.Substring(3, 3), ".", sNumCliente.Substring(6, 3));
                String sNcCliente = toLimNegoc.NcCliente.ToString().PadLeft(2, '0');
                String sCodCliente = String.Concat(sNumCliente, "-", sNcCliente);
                Retorno<TOLimiteNegociado> retLimNegoc;
                String identificador = String.Empty;
                String codOperador = String.Empty;
                String descrProcesso = String.Empty;
                String sXmlDados = String.Empty;
                sGravaPonto = "04";
                String indValidacao = toByaAssinaturaDigital.IndValidacao;
                sGravaPonto = "06";
                DateTime dtPrazo = toByaAssinaturaDigital.DtPrazo;
                String sDataVcto = String.Concat(dtPrazo.Day.ToString().PadLeft(2, '0'), "/",
                    dtPrazo.Month.ToString().PadLeft(2, '0'), "/",
                    dtPrazo.Year.ToString().PadLeft(4, '0'));
                sGravaPonto = "08";
                #endregion

                if (toByaAssinaturaDigital.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toByaAssinaturaDigital.GravaLogHTT;
                }
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio. CodCliente='" + sCodCliente + "', ChamadaBel='" + bChamadaBel + "'", sGravaPonto);

                #region CLIENTE_PROCESSO - OBTER
                TOClienteProcBya toClienteProcesso = new TOClienteProcBya();
                toClienteProcesso.NumCliente = toLimNegoc.NumCliente;
                toClienteProcesso.Num2Cliente = toLimNegoc.Num2Cliente;
                toClienteProcesso.TipoPessoa = toLimNegoc.TipoPessoa;
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Blesexxn.ByaClienteProcessoContar=" + sXmlDados, sGravaPonto);
                Retorno<Int64> retCliProcContar = rnComunicacao.ByaClienteProcessoContar(toClienteProcesso);
                if (!retCliProcContar.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Erro da rotina Blesexxn.ByaClienteProcessoContar. Msg=" + retCliProcContar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<TOClienteProcBya>(retCliProcContar.Mensagem);
                }
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Blesexxn.ByaClienteProcessoContar='" + retCliProcContar.Dados + "'", sGravaPonto);
                #endregion

                if (retCliProcContar.Dados == 0)
                {
                    #region RETORNO FALHA
                    toClienteProcesso.CodRetorno = -1;
                    toClienteProcesso.IndTelaBss = "N";
                    toClienteProcesso.Identificador = this.AppValidaIndAssinatura(sGravaLog, toLimNegoc);
                    toClienteProcesso.ParaUsuario = "Processo do cliente não encontrado.";
                    toClienteProcesso.DescrProcesso = "Processo";
                    toClienteProcesso.CodOperador = codOperador;
                    toClienteProcesso.NomeCliente = String.Empty;
                    #endregion
                }
                else
                {
                    toClienteProcesso.DescrProcesso = String.Empty;

                    #region CLIENTE_PROCESSO - OBTER
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                    sGravaPonto = "40";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sGravaPonto);
                    retClienteProcesso = rnComunicacao.ByaClienteProcessoObter(toClienteProcesso);
                    if (!retClienteProcesso.OK)
                    {
                        sGravaPonto = "50";
                        String mensagemFalha = "Erro da rotina Bleslnxn.ByaClienteProcessoObter. Msg=" + retClienteProcesso.Mensagem.ParaUsuario.ToString() + ", CodRet=" + retClienteProcesso.Mensagem.Identificador.ToString();
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                        string[] oArgumento = { mensagemFalha };
                        return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalha, oArgumento));
                    }
                    toClienteProcesso = retClienteProcesso.Dados;
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                    codOperador = toClienteProcesso.CodOperador;
                    descrProcesso = toClienteProcesso.DescrProcesso;
                    sGravaPonto = "60";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sGravaPonto);
                    #endregion

                    #region VALIDAR SALDO PRODUTO
                    sGravaPonto = "70";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Bleslnxn.AppValidaSaldoCliente: sDataVcto='" + sDataVcto + "'", sGravaPonto);
                    Retorno<Dictionary<String, String>> retSaldoCliente = this.AppValidaSaldoCliente(sGravaLog, toLimNegoc, toClienteProcesso, sDataVcto);
                    if (!retSaldoCliente.OK)
                    {
                        sGravaPonto = "80";
                        String mensagemFalha = "Erro da rotina Bleslnxn.AppValidaSaldoCliente. Msg=" + retSaldoCliente.Mensagem.ParaUsuario.ToString();
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                        string[] oArgumento = { retSaldoCliente.Mensagem.ParaUsuario.ToString(), retSaldoCliente.Mensagem.ParaOperador.ToString(), "|ASSINATURA_NAO_PERMITIDA_SALDO" };
                        return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.ValidaSaldoProdutos, oArgumento));
                    }
                    Dictionary<String, String> oDicSaldo = retSaldoCliente.Dados;
                    String sValidacaoSaldo = oDicSaldo["para_usuario"];
                    sGravaPonto = "90";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Bleslnxn.AppValidaSaldoCliente. sValidacaoSaldo='" + sValidacaoSaldo + "'", sGravaPonto);
                    #endregion

                    if (sValidacaoSaldo != String.Empty)
                    {
                        sGravaPonto = "100";
                        identificador = "50";
                        toClienteProcesso.CodRetorno = -1;
                        toClienteProcesso.ParaUsuario = sValidacaoSaldo;
                    }
                    else
                    {
                        #region VALIDA ASSINATURA APLICATIVO
                        sGravaPonto = "105";
                        String indAssinaturaApp = toLimNegoc.IndAssinaturaApp;
                        Int16 sitNegociacao = toLimNegoc.SitNegociacao;
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Valida_Assinatura: sitNegociacao='" + sitNegociacao + "', indAssinaturaApp='" + indAssinaturaApp + "', ChamadaBel='" + bChamadaBel + "'", sGravaPonto);
                        if ((sitNegociacao == 13 || sitNegociacao == 14) && indAssinaturaApp == "S" && !bChamadaBel)
                        {
                            String codCliente = String.Concat(toLimNegoc.NumCliente.ToString().PadLeft(9, '0'), toLimNegoc.NcCliente.ToString().PadLeft(2, '0'));
                            codCliente = String.Concat(codCliente.Substring(0, 3), ".", codCliente.Substring(3, 3), ".", codCliente.Substring(6, 3), "-", codCliente.Substring(9, 2));
                            string[] oParametros = { toLimNegoc.IdProcessoAssin.ToString(), codCliente, "ASSINATURA_NAO_PERMITIDA_CONTRATO_BJP" };
                            return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.ValidaAssinaturaApp, oParametros));
                        }
                        #endregion

                        #region ALTERAR DADOS DA PROPOSTA
                        sitNegociacao = 6;
                        if (toClienteProcesso.CodProcesso == 25)
                        {
                            sitNegociacao = toLimNegoc.SitNegociacao;
                        }
                        if (toByaAssinaturaDigital.IdContratoBjp.FoiSetado)
                        {
                            toLimNegoc.IdContratoBjp = toByaAssinaturaDigital.IdContratoBjp;

                            #region BYA.ASSINATURA_DIGITAL - OBTER
                            TOByaAssinaturaDigital toByaObter = new TOByaAssinaturaDigital();
                            toByaObter.IdProcessoAssin = toByaAssinaturaDigital.IdProcessoAssin;
                            sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toByaObter);
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Blesexxn.ByaAssinaturaDigitalObter=" + sXmlDados, sGravaPonto);
                            Retorno<TOByaAssinaturaDigital> retByaObter = rnComunicacao.ByaAssinaturaDigitalObter(toByaObter);
                            if (!retByaObter.OK)
                            {
                                sGravaPonto = "110";
                                String mensagemFalha = "Erro da rotina Blesexxn.ByaAssinaturaDigitalObter. Msg=" + retByaObter.Mensagem.ParaUsuario.ToString() + ", CodRet=" + retByaObter.Mensagem.Identificador.ToString();
                                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                                string[] oArgumento = { retByaObter.Mensagem.ParaUsuario.ToString() };
                                return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalha, oArgumento));
                            }
                            toByaObter = retByaObter.Dados;
                            sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toByaObter);
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Blesexxn.ByaAssinaturaDigitalObter=" + sXmlDados, sGravaPonto);
                            #endregion

                            #region BYA.ASSINATURA_DIGITAL - ATUALIZAR TERMO BJP
                            TOByaAssinaturaDigital toAlterar = new TOByaAssinaturaDigital();
                            toAlterar.IdProcessoAssin = toByaObter.IdProcessoAssin;
                            toAlterar.UltAtualizacao = toByaObter.UltAtualizacao;
                            toAlterar.IdContratoBjp = toByaAssinaturaDigital.IdContratoBjp;
                            sXmlDados = Conversor.Serializar<TOByaAssinaturaDigital>(toAlterar);
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Blesexxn.ByaAssinaturaDigitalAlterar=" + sXmlDados, sGravaPonto);
                            Retorno<Int32> retByaAlterar = rnComunicacao.ByaAssinaturaDigitalAlterar(toAlterar);
                            if (!retByaAlterar.OK)
                            {
                                sGravaPonto = "120";
                                String mensagemFalha = "Erro da rotina Blesexxn.ByaAssinaturaDigitalAlterar. Msg=" + retByaAlterar.Mensagem.ParaUsuario.ToString() + ", CodRet=" + retByaAlterar.Mensagem.Identificador.ToString();
                                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                                string[] oArgumento = { retByaAlterar.Mensagem.ParaUsuario.ToString() };
                                return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalha, oArgumento));
                            }
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Blesexxn.ByaAssinaturaDigitalAlterar", sGravaPonto);
                            #endregion
                        }
                        sGravaPonto = "130";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Bleslnxn.AppAlterarDados='B', sitNegociacao='" + sitNegociacao + "', indAssinaturaApp='" + indAssinaturaApp + "'", sGravaPonto);
                        retLimNegoc = this.AppAlterarDados(sGravaLog, toLimNegoc, "B", sitNegociacao);
                        if (!retLimNegoc.OK)
                        {
                            sGravaPonto = "140";
                            String mensagemFalha = "Erro da rotina Bleslnxn.AppAlterarDados. Msg=" + retLimNegoc.Mensagem.ParaUsuario.ToString() + ", CodRet=" + retLimNegoc.Mensagem.Identificador.ToString();
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                            string[] oArgumento = { retLimNegoc.Mensagem.ParaUsuario.ToString() };
                            return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalha, oArgumento));
                        }
                        sGravaPonto = "150";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Bleslnxn.AppAlterarDados", sGravaPonto);
                        #endregion

                        #region CHAMADA BYAS98VW - GERENCIA_PROCESSO
                        toClienteProcesso.CodRetorno = 0;
                        toClienteProcesso.IndValidacao = indValidacao;
                        if (indValidacao != "B")
                        {
                            sGravaPonto = "160";
                            toClienteProcesso.Origem = "BLESLNXN.APP_PROCESSO_BYA";
                        }
                        else
                        {
                            sGravaPonto = "170";
                            toClienteProcesso.Origem = "BLESRGXN.REG_AUTOMATICO";
                        }
                        toClienteProcesso.GravaLogHTT = sGravaLogHTT;
                        sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "BLE-00003: CodCliente=" + sCodCliente, sGravaPonto);
                        rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-00003", "GERENCIA_PROCESSO", "Origem=" + toClienteProcesso.Origem + ", InicioProcesso=" + toClienteProcesso.InicioProcesso + ", CodProcesso=" + toClienteProcesso.CodProcesso + ", SequenciaProc=" + toClienteProcesso.SequenciaProc);

                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Blesm3xn.GerenciaProcessoBya=" + sXmlDados, sGravaPonto);
                        retClienteProcesso = rnChamadasMm3.GerenciaProcessoBya(toClienteProcesso);
                        if (!retClienteProcesso.OK)
                        {
                            sGravaPonto = "180";
                            String mensagemFalha = "Erro da rotina Blesm3xn.GerenciaProcessoBya. Msg=" + retClienteProcesso.Mensagem.ParaUsuario + ", CodRet=" + retClienteProcesso.Mensagem.Identificador.ToString();
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                            return this.Infra.RetornarFalha<TOClienteProcBya>(retClienteProcesso.Mensagem);
                        }
                        toClienteProcesso = retClienteProcesso.Dados;
                        toClienteProcesso.CodOperador = codOperador;
                        toClienteProcesso.DescrProcesso = descrProcesso;
                        sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                        sGravaPonto = "190";
                        if (toClienteProcesso.Identificador.FoiSetado)
                        {
                            sGravaPonto = "200";
                            identificador = toClienteProcesso.Identificador;
                        }
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Blesm3xn.GerenciaProcessoBya=" + sXmlDados, sGravaPonto);
                        #endregion
                    }
                    if (identificador == "50" || identificador == "77" || identificador == "213")
                    {
                        sGravaPonto = "210";
                        toClienteProcesso.Identificador = identificador;
                        toClienteProcesso.CodRetorno = -1;
                    }
                    else
                    {
                        sGravaPonto = "220";
                        toClienteProcesso.CodRetorno = 0;

                        #region ALTERAR CONTROLE CLIENTE
                        sGravaPonto = "230";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Chamada da rotina Bleslnxn.AppControleCliente", sGravaPonto);
                        Retorno<Boolean> retBoolean = this.AppControleCliente(toLimNegoc, oDicSaldo);
                        if (!retBoolean.OK)
                        {
                            sGravaPonto = "240";
                            String mensagemFalha = "Erro da rotina Bleslnxn.AppControleCliente. Msg=" + retBoolean.Mensagem.ParaUsuario + ", CodRet=" + retBoolean.Mensagem.Identificador.ToString();
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + mensagemFalha, sGravaPonto);
                            string[] oArgumento = { mensagemFalha };
                            return this.Infra.RetornarFalha<TOClienteProcBya>(new MensagensBLE(MensagensBLE.IdsRN.AssinaturaDigitalFalha, oArgumento));
                        }
                        sGravaPonto = "250";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Retorno da rotina Bleslnxn.AppControleCliente", sGravaPonto);
                        #endregion
                    }
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcesso);
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "Fim=" + sXmlDados, sGravaPonto);
                }
                return this.Infra.RetornarSucesso<TOClienteProcBya>(toClienteProcesso, new OperacaoRealizadaMensagem("Gerencia Processo BYA"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLog + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sGravaPonto);
                return this.Infra.TratarExcecao<TOClienteProcBya>(ex);
            }
        }

        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="sGravaLogHTT">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimiteNegociado">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <param name="toClienteProcesso">Transfer Object das tabelas BYA.CLIENTE_PROCESSO.</param>
        /// <param name="sDataVcto">Data Vencimento da Assinatura Digital.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private Retorno<Dictionary<String, String>> AppValidaSaldoCliente(String sGravaLogHTT, TOLimiteNegociado toLimiteNegociado, TOClienteProcBya toClienteProcesso, String sDataVcto)
        {
            String sChaveLog = "Bleslnxn_App_Valida_Saldo_Cliente";
            String sGravaRotina = "AppValidaSaldoCliente";
            String sGravaPonto = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                TOClienteProcBya toProcByaObter = new TOClienteProcBya();
                toProcByaObter.NumCliente = toLimiteNegociado.NumCliente;
                toProcByaObter.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toProcByaObter.TipoPessoa = toLimiteNegociado.TipoPessoa;
                Retorno<Boolean> retBoolean;
                String sXmlDados = String.Empty;
                String codCliente = String.Concat(toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0'), toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0'));
                String sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNumCliente = String.Concat(sNumCliente.Substring(0, 3), ".", sNumCliente.Substring(3, 3), ".", sNumCliente.Substring(6, 3));
                String sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                String sCpfCliente = String.Concat(sNumCliente, "-", sNcCliente);
                #endregion

                #region CLIENTE_PROCESSO - OBTER
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn.ByaClienteProcessoObterUltAtual=" + Conversor.Serializar<TOClienteProcBya>(toProcByaObter), sGravaPonto);
                Retorno<TOClienteProcBya> retObter = rnComunicacao.ByaClienteProcessoObterUltAtual(toProcByaObter);
                if (!retObter.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn.ByaClienteProcessoObterUltAtual. Msg=" + retObter.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Dictionary<String, String>>(retObter.Mensagem);
                }
                toProcByaObter = retObter.Dados;
                Int16 codProcesso = toProcByaObter.CodProcesso;
                String indRegistro = toProcByaObter.IndRegistro;
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesexxn.ByaClienteProcessoObterUltAtual. codProcesso='" + codProcesso + "', indRegistro='" + indRegistro + "'", sGravaPonto);
                #endregion

                #region VALIDA_SALDO_PRODUTOS
                sGravaPonto = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn.AppValidaSaldoProdutos=" + Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado), sGravaPonto);
                Retorno<Dictionary<String, String>> retSaldo = this.AppValidaSaldoProdutos(sGravaLogHTT, toLimiteNegociado, codProcesso);
                if (!retSaldo.OK)
                {
                    sGravaPonto = "50";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn.AppValidaSaldoProdutos. Msg=" + retSaldo.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Dictionary<String, String>>(retSaldo.Mensagem);
                }
                Dictionary<String, String> oDicSaldo = retSaldo.Dados;
                sGravaPonto = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.AppValidaSaldoProdutos='" + oDicSaldo["para_usuario"] + "'", sGravaPonto);
                #endregion

                #region TROCAR PARA PROCESSO 25
                if (oDicSaldo["para_usuario"] != String.Empty)
                {
                    if (indRegistro == "N")
                    {
                        #region MIGRAR PROCESSO PARA HISTORICO
                        Bleslnxn.LimiteNegociadoHistoricos rnHistoricos = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociadoHistoricos>();
                        sGravaPonto = "70";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn.ByaHistoricos", sGravaPonto);
                        retBoolean = rnHistoricos.ByaHistoricos(toProcByaObter);
                        if (!retBoolean.OK)
                        {
                            sGravaPonto = "80";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn.ByaHistoricos. Msg=" + retBoolean.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Dictionary<String, String>>(retBoolean.Mensagem);
                        }
                        sGravaPonto = "90";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.ByaHistoricos", sGravaPonto);
                        #endregion

                        #region ALTERAR PARA PROCESSO 25 - TRANSACAO REGISTRO

                        #region DADOS ALTERACAO
                        DateTime ultAtualizacao = DateTime.Today;
                        Retorno<DateTime> retConversao = rnRotinasGenericas.ConverterDtHrStringToDateTime(toProcByaObter.CharUltAtualizacao);
                        if (retConversao.OK)
                        {
                            ultAtualizacao = retConversao.Dados;
                        }
                        TOClienteProcBya toProcByaAlterar = new TOClienteProcBya();
                        toProcByaAlterar.NumCliente = toProcByaObter.NumCliente;
                        toProcByaAlterar.Num2Cliente = toProcByaObter.Num2Cliente;
                        toProcByaAlterar.TipoPessoa = toProcByaObter.TipoPessoa;
                        toProcByaAlterar.UltAtualizacao = ultAtualizacao;
                        toProcByaAlterar.CodProcessoNovo = 25;
                        toProcByaAlterar.SequenciaProc = 1;
                        toProcByaAlterar.SitProcesso = SituacoesProcesso.Ativo;
                        toProcByaAlterar.IndRegistro = "S";
                        #endregion

                        sGravaPonto = "100";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn.ByaClienteProcessoAlterarUltAtual=" + Conversor.Serializar<TOClienteProcBya>(toProcByaAlterar), sGravaPonto);
                        Retorno<Int32> retAlterar = rnComunicacao.ByaClienteProcessoAlterarUltAtual(toProcByaAlterar);
                        if (!retAlterar.OK)
                        {
                            sGravaPonto = "110";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn.ByaClienteProcessoAlterarUltAtual. Msg=" + retAlterar.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Dictionary<String, String>>(retAlterar.Mensagem);
                        }
                        sGravaPonto = "120";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesexxn.ByaClienteProcessoAlterarUltAtual='" + retAlterar.Dados + "'", sGravaPonto);
                        #endregion

                        #region ENVIAR EMAIL OPERADOR

                        #region DADOS EMAIL
                        sGravaPonto = "130";
                        String sAgeOperador = String.Concat("AG", toLimiteNegociado.AgenciaOperador.ToString().PadLeft(4, '0'));
                        String sDestinatarios = String.Concat(toLimiteNegociado.CodOperador, ";", sAgeOperador);
                        String codOperador = toLimiteNegociado.CodOperador.ToString().Trim();
                        String sDestinatariosDesenv = "B35594;";
                        String sHomologadoresDesenv = "B32443;B31753;B33612;B36617;";
                        if (!sDestinatariosDesenv.Contains(codOperador) && sHomologadoresDesenv.Contains(codOperador))
                        {
                            sDestinatariosDesenv = String.Concat(sDestinatariosDesenv, ";", codOperador);
                        }

                        #region BYA.PROCESSO - OBTER
                        TOByaProcesso toByaProcesso = new TOByaProcesso();
                        toByaProcesso.CodProcesso = 201;
                        sXmlDados = Conversor.Serializar<TOByaProcesso>(toByaProcesso);

                        sGravaPonto = "140";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn.ByaProcessoObter=" + sXmlDados, sGravaPonto);
                        Retorno<TOByaProcesso> retByaProcessoObter = rnComunicacao.ByaProcessoObter(toByaProcesso);
                        if (!retByaProcessoObter.OK)
                        {
                            sGravaPonto = "150";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn.ByaProcessoObter. Msg=" + retByaProcessoObter.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Dictionary<String, String>>(retByaProcessoObter.Mensagem);
                        }
                        sGravaPonto = "160";
                        toByaProcesso = retByaProcessoObter.Dados;
                        sXmlDados = Conversor.Serializar<TOByaProcesso>(toByaProcesso);
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesexxn.ByaProcessoObter=" + sXmlDados, sGravaPonto);
                        String sNroDias = toByaProcesso.NroDias.ToString().PadLeft(2, '0');
                        #endregion

                        String sTitulo = String.Concat("CONFIRMAÇÃO DA ASSINATURA NÃO PERMITIDA PELO CPF ", sCpfCliente);
                        String sMensagem = String.Empty;
                        sMensagem = String.Concat(sMensagem, "O cliente com CPF ", sCpfCliente, " tentou confirmar o pedido da assinatura nº ", toLimiteNegociado.IdProcessoAssin, " via Banrisul Digital.");
                        sMensagem = String.Concat(sMensagem, "|Mas existe(m) produto(s) na proposta cujo saldo excede o limite a registrar:");
                        sMensagem = String.Concat(sMensagem, "||", oDicSaldo["para_usuario"]);
                        sMensagem = String.Concat(sMensagem, "|Por favor, CONTATE O CLIENTE E ORIENTE A ADEQUAÇÃO DO SALDO AO NOVO LIMITE A REGISTRAR e, na sequência, efetue a assinatura da proposta no Banrisul Digital.");
                        sMensagem = String.Concat(sMensagem, "||Não ocorrendo a conformidade de saldos a proposta é cancelada, sistemicamente, após ", sNroDias, " dias úteis da disponibilização da assinatura no Banrisul Digital, ou seja, será cancelada após o término do prazo para assinar que é até: ", sDataVcto, ".");
                        sMensagem = String.Concat(sMensagem, "||Havendo dúvidas, contate a chave de e-mail Emprestimos Financiamentos Gestao Limites.");
                        #endregion

                        #region CHAMADA ENVIAR EMAIL
                        sGravaPonto = "170";
                        TOEnviarEmail toEnviarEmail = new TOEnviarEmail();
                        toEnviarEmail.Titulo = sTitulo;
                        toEnviarEmail.Destinatarios = sDestinatarios;
                        toEnviarEmail.DestinatariosDesenv = sDestinatariosDesenv;
                        toEnviarEmail.Mensagem = sMensagem;
                        sXmlDados = Conversor.Serializar<TOEnviarEmail>(toEnviarEmail);

                        sGravaPonto = "180";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesrgxn.EnviarEmail=" + sXmlDados, sGravaPonto);
                        retBoolean = rnRotinasGenericas.EnviarEmail(toEnviarEmail);
                        if (!retBoolean.OK)
                        {
                            sGravaPonto = "190";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesrgxn.EnviarEmail. Msg=" + retBoolean.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Dictionary<String, String>>(retBoolean.Mensagem);
                        }
                        sGravaPonto = "200";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesrgxn.EnviarEmail", sGravaPonto);
                        #endregion

                        #endregion
                    }

                    #region ALTERAR SIT_NEGOCIACAO PARA 13 - PENDENTE DE ASSINATURA
                    sGravaPonto = "210";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Bleslnxn.AppAlterarDados='E'", sGravaPonto);
                    Retorno<TOLimiteNegociado> retLimNegoc = this.AppAlterarDados(sGravaLogHTT, toLimiteNegociado, "E", 13);
                    if (!retLimNegoc.OK)
                    {
                        sGravaPonto = "220";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Bleslnxn.AppAlterarDados. Msg=" + retLimNegoc.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Dictionary<String, String>>(retLimNegoc.Mensagem);
                    }
                    toLimiteNegociado = retLimNegoc.Dados;
                    sGravaPonto = "230";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Bleslnxn.AppAlterarDados='E'", sGravaPonto);
                    #endregion

                    sGravaPonto = "240";
                    String btrConteudo = oDicSaldo["para_usuario"];
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, btrConteudo, sGravaPonto);
                    rnRotinasGenericas.GravaBTR(codCliente, "BLE-SE001", "APP_SALDO_PRODUTO", btrConteudo);

                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Fim. ParaUsuario=" + oDicSaldo["para_usuario"] + ", ParaOperador=" + oDicSaldo["para_operador"], sGravaPonto);
                    string[] parametro = { oDicSaldo["para_usuario"], oDicSaldo["para_operador"], String.Empty };
                    return this.Infra.RetornarFalha<Dictionary<String, String>>(new MensagensBLE(MensagensBLE.IdsRN.ValidaSaldoProdutos, parametro));
                }
                #endregion

                sGravaPonto = "250";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso<Dictionary<String, String>>(oDicSaldo, new OperacaoRealizadaMensagem("Validação de Saldo Produto"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, sGravaPonto);
                return this.Infra.TratarExcecao<Dictionary<String, String>>(ex);
            }
        }

        /// <summary>Método para registrar automaticamente propostas suspensas no acompanhamento de processo</summary>
        /// <param name="sGravaLogHTT">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimiteNegociado">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <param name="codProcesso">COD_PROCESSO da tabela BYA.CLIENTE_PROCESSO.</param>
        /// <returns>Gravação de log no caminho especificado</returns>
        private Retorno<Dictionary<String, String>> AppValidaSaldoProdutos(String sGravaLogHTT, TOLimiteNegociado toLimiteNegociado, Int16 codProcesso)
        {
            String sChaveLog = "Bleslnxn_App_Valida_Saldo_Produtos";
            String sGravaRotina = "AppValidaSaldoProdutos";
            String sGravaPonto = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Dictionary<String, String> oDicSaldo = new Dictionary<String, String>();
                Decimal vlrContratado = 0;
                String sIndControle = String.Empty;
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                TOProdutoLimNegoc toProdutoLimNegoc = new TOProdutoLimNegoc();
                toProdutoLimNegoc.NumCliente = toLimiteNegociado.NumCliente;
                toProdutoLimNegoc.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toProdutoLimNegoc.TipoPessoa = toLimiteNegociado.TipoPessoa.Conteudo.ToString();
                toProdutoLimNegoc.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg;
                String sExcedido = "N";
                String sVerificaExcedidos = String.Empty;
                String sVlrLimite = String.Empty;
                String sDescrSaldoExcedido = String.Empty;
                String sProdutosExcedidosBel = String.Empty;
                Retorno<String> retString;
                #endregion

                #region PRODUTO_LIM_NEGOC - LISTAR
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesplxn.Listar=" + Conversor.Serializar<TOProdutoLimNegoc>(toProdutoLimNegoc), sGravaPonto);
                Retorno<List<TOProdutoLimNegoc>> retListar = rnProdutoLimNegoc.Listar(toProdutoLimNegoc, null);
                if (!retListar.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesplxn.Listar. Msg=" + retListar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Dictionary<String, String>>(retListar.Mensagem);
                }
                List<TOProdutoLimNegoc> lstProdutos = retListar.Dados;
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesplxn.Listar", sGravaPonto);
                #endregion

                #region PRODUTO_LIM_NEGOC - VERIFICAR SALDO
                foreach (TOProdutoLimNegoc toProduto in lstProdutos)
                {
                    sIndControle = "N";
                    if (toProduto.SitProduto != "N")
                    {
                        #region VALIDAR_SALDO_PRODUTO
                        sVerificaExcedidos = String.Empty;
                        if (codProcesso == 25)
                        {
                            if (toProduto.VlrRegistrado > 0)
                            {
                                sGravaPonto = "32";
                                sVlrLimite = toProduto.VlrRegistrado.ToString();
                            }
                            else
                            {
                                if (toProduto.VlrDeferido > 0)
                                {
                                    sGravaPonto = "34";
                                    sVlrLimite = toProduto.VlrDeferido.ToString();
                                }
                                else
                                {
                                    sGravaPonto = "36";
                                    sVlrLimite = toProduto.VlrNegociado.ToString();
                                }
                            }
                            sVerificaExcedidos = sVerificaExcedidos + toProduto.CodProdCred.ToString() + "|";
                            sVerificaExcedidos = sVerificaExcedidos + sVlrLimite + "|";
                        }
                        else
                        {
                            if (toProduto.TipoProdCred != "P")
                            {
                                sGravaPonto = "38";
                                sVlrLimite = toProduto.VlrNegociado.ToString();
                                sVerificaExcedidos = sVerificaExcedidos + toProduto.CodProdCred.ToString() + "|";
                                sVerificaExcedidos = sVerificaExcedidos + sVlrLimite + "|";
                            }
                            else
                            {
                                sGravaPonto = "40";
                                sVlrLimite = toProduto.LimiteProdCred.ToString();
                                sVerificaExcedidos = sVerificaExcedidos + toProduto.CodProdCred.ToString() + "|";
                                sVerificaExcedidos = sVerificaExcedidos + sVlrLimite + "|";
                            }
                        }
                        sVerificaExcedidos = sVerificaExcedidos + "#";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Dados_Validacao: codProcesso='" + codProcesso + "', CodProdCred='" + toProduto.CodProdCred + "', sVlrLimite='" + sVlrLimite + "'", sGravaPonto);

                        TOProdutosExcedidos toProdutosExcedidos = new TOProdutosExcedidos();
                        toProdutosExcedidos.NumCliente = toLimiteNegociado.NumCliente;
                        toProdutosExcedidos.Num2Cliente = toLimiteNegociado.Num2Cliente;
                        toProdutosExcedidos.NcCliente = toLimiteNegociado.NcCliente;
                        toProdutosExcedidos.TipoPessoa = toLimiteNegociado.TipoPessoa;
                        toProdutosExcedidos.DthrProposta = toLimiteNegociado.DthrNegociacaoLg;
                        toProdutosExcedidos.VerificaExcedidos = sVerificaExcedidos;
                        toProdutosExcedidos.IndValidacao = "O";
                        toProdutosExcedidos.GravaLogHTT = "NAO";

                        sGravaPonto = "45";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesrgxn.ValidaSaldoProdutos[" + toProduto.CodProdCred.ToString().PadLeft(2, '0') + "]=" + Conversor.Serializar<TOProdutosExcedidos>(toProdutosExcedidos), sGravaPonto);
                        Retorno<TOProdutosExcedidos> retValidaSaldo = rnRotinasGenericas.ValidaSaldoProdutos(toProdutosExcedidos);
                        if (!retValidaSaldo.OK)
                        {
                            sGravaPonto = "50";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesrgxn.ValidaSaldoProdutos. Msg=" + retValidaSaldo.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Dictionary<String, String>>(retValidaSaldo.Mensagem);
                        }
                        vlrContratado = retValidaSaldo.Dados.VlrLimite;
                        sExcedido = retValidaSaldo.Dados.Excedido;
                        sGravaPonto = "60";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesrgxn.ValidaSaldoProdutos[" + toProduto.CodProdCred.ToString().PadLeft(2, '0') + "]='" + sExcedido + "'", sGravaPonto);
                        #endregion

                        if (sExcedido == "S")
                        {
                            #region OBTER NOME DO PRODUTO
                            Blesm3xn.ChamadasMm3 rnChamadasMm3 = this.Infra.InstanciarRN<Blesm3xn.ChamadasMm3>();
                            TOM3ProdCredBib toM3ProdCredBib = new TOM3ProdCredBib();
                            toM3ProdCredBib.CodProdCred = toProduto.CodProdCred.LerConteudoOuPadrao();

                            sGravaPonto = "70";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesm3xn.ProdutoCreditoBib=" + Conversor.Serializar<TOM3ProdCredBib>(toM3ProdCredBib), sGravaPonto);
                            Retorno<List<TOM3ProdCredBib>> retProdutoCreditoBib = rnChamadasMm3.ProdutoCreditoBib(toM3ProdCredBib);
                            if (!retProdutoCreditoBib.OK)
                            {
                                sGravaPonto = "80";
                                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesm3xn.ProdutoCreditoBib. Msg=" + retProdutoCreditoBib.Mensagem.ParaUsuario, sGravaPonto);
                                return this.Infra.RetornarFalha<Dictionary<String, String>>(retProdutoCreditoBib.Mensagem);
                            }
                            sGravaPonto = "90";
                            String nomeConta = "Prouto " + toProduto.CodProdCred.ToString();
                            if (retProdutoCreditoBib.Dados.Count > 0)
                            {
                                nomeConta = retProdutoCreditoBib.Dados[0].DescrProdCred.ToString().ToUpper();
                            }
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Retorno da rotina Blesm3xn.ProdutoCreditoBib='" + nomeConta + "'", sGravaPonto);
                            #endregion

                            #region MENSAGEM PRODUTO EXCEDIDO
                            sVlrLimite = retValidaSaldo.Dados.VlrLimite.ToString();
                            retString = rnRotinasGenericas.ConverterDecimalToMoeda(retValidaSaldo.Dados.VlrLimite);
                            if (retString.OK)
                            {
                                sVlrLimite = retString.Dados;
                            }
                            String sVlrSaldo = retValidaSaldo.Dados.VlrSaldo.ToString();
                            retString = rnRotinasGenericas.ConverterDecimalToMoeda(Math.Abs(retValidaSaldo.Dados.VlrSaldo));
                            if (retString.OK)
                            {
                                sVlrSaldo = retString.Dados;
                            }
                            sDescrSaldoExcedido = sDescrSaldoExcedido + "O " + nomeConta.Trim() + " tem Valor A Registrar de R$ " +
                                sVlrLimite + " que é inferior ao Valor Atualmente Utilizado pelo cliente: R$ " + sVlrSaldo + ".|";
                            Decimal sldExcedido = retValidaSaldo.Dados.VlrSaldo - retValidaSaldo.Dados.VlrLimite;
                            String sVlrExcedido = sldExcedido.ToString();
                            retString = rnRotinasGenericas.ConverterDecimalToMoeda(sldExcedido);
                            if (retString.OK)
                            {
                                sVlrExcedido = retString.Dados;
                            }
                            sProdutosExcedidosBel = sProdutosExcedidosBel + toProduto.CodProdCred.ToString() + ";" + sVlrExcedido + "|";
                            #endregion
                        }

                        #region VALIDA CONTROLE CLIENTE
                        vlrContratado = toProduto.VlrContratado;
                        if (vlrContratado == 0)
                        {
                            sIndControle = "S";
                        }
                        sGravaPonto = "100";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Valida_Controle_Cliente: CodProdCred='" + toProduto.CodProdCred + "', VlrContratado='" + vlrContratado + "', sIndControle='" + sIndControle + "'", sGravaPonto);
                        #endregion
                    }
                    oDicSaldo.Add(toProduto.CodProdCred.ToString(), sIndControle);
                }
                oDicSaldo.Add("para_usuario", sDescrSaldoExcedido);
                oDicSaldo.Add("para_operador", sProdutosExcedidosBel);
                #endregion

                sGravaPonto = "110";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Fim. sExcedido='" + sExcedido + "'", sGravaPonto);
                return this.Infra.RetornarSucesso<Dictionary<String, String>>(oDicSaldo, new OperacaoRealizadaMensagem("Validação de Saldo Produtos"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, sGravaPonto);
                return this.Infra.TratarExcecao<Dictionary<String, String>>(ex);
            }
        }

        /// <summary>Método para verificar se proposta já foi assinada pelo cliente no aplicativo</summary>
        /// <param name="sGravaLogHTT">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimiteNegociado">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <returns>Retorna identificador 90, para sucesso do serviço ou 98 para dar falha no serviço</returns>
        private String AppValidaIndAssinatura(String sGravaLogHTT, TOLimiteNegociado toLimiteNegociado)
        {
            Blesrgxn.RotinasGenericas rnRotinas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String ponto = "00";
            String identificador = "90";
            String indAssinaturaApp = String.Empty;
            Retorno<TOLimiteNegociado> retObter = this.AppObterProposta(toLimiteNegociado);
            if (!retObter.OK)
            {
                ponto = "10";
                identificador = "98";
            }
            else
            {
                indAssinaturaApp = retObter.Dados.IndAssinaturaApp;
                if (indAssinaturaApp != "A")
                {
                    ponto = "20";
                    identificador = "98";
                }
            }
            rnRotinas.GravaLogBle("Bleslnxn_App_Valida_Ind_Assinatura", "AppValidaIndAssinatura", sGravaLogHTT + "indAssinaturaApp='" + indAssinaturaApp + "', identificador='" + identificador + "', ", ponto);
            return identificador;
        }

        /// <summary>Método para validar qual cliente deverá ser atualizado</summary>
        /// <param name="sGravaLogHTT">Parametro para gravar LOG sem restricao HTT.</param>
        /// <param name="toLimiteNegociado">Transfer Object das tabelas BLE.LIMITE_NEGOCIADO.</param>
        /// <returns>Codigo do cliente para atualizar na base</returns>
        private Retorno<String> RnValidarCliente(String sGravaLogHTT, TOLimiteNegociado toLimiteNegociado)
        {
            String sChaveLog = "Bleslnxn_Rn_Validar_Cliente";
            String sGravaRotina = "RnValidarCliente";
            String sGravaPonto = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Inicio", sGravaPonto);

                String rnValidarCliente = String.Empty;
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();

                TOByaAssinaturaCliente toByaAssinaturaCliente = new TOByaAssinaturaCliente();
                toByaAssinaturaCliente.IdProcessoAssin = new CampoObrigatorio<Decimal>(toLimiteNegociado.IdProcessoAssin);

                #region ASSINATURA_CLIENTE - LISTAR
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Chamada da rotina Blesexxn.ByaAssinaturaClienteListar", sGravaPonto);
                Retorno<List<TOByaAssinaturaCliente>> retListarClientes = rnComunicacao.ByaAssinaturaClienteListar(toByaAssinaturaCliente);
                if (!retListarClientes.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Erro da rotina Blesexxn.ByaAssinaturaClienteListar. Msg=" + retListarClientes.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<String>(retListarClientes.Mensagem);
                }
                List<TOByaAssinaturaCliente> lstClientes = new List<TOByaAssinaturaCliente>();
                lstClientes = retListarClientes.Dados;
                #endregion

                #region ASSINATURA_CLIENTE - VALIDAR ASSINATURA
                Int16 totPendentes = 0;
                String clienteValidar = String.Concat(toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0'), toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0'));
                String clienteAssinar = String.Empty;
                foreach (TOByaAssinaturaCliente toCliente in lstClientes)
                {
                    clienteAssinar = String.Concat(toCliente.NumCliente.ToString().PadLeft(9, '0'), toCliente.NcCliente.ToString().PadLeft(2, '0'));
                    sGravaPonto = "30";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "IndStatus='" + toCliente.IndStatus + "', clienteValidar='" + clienteValidar + "', clienteAssinar='" + clienteAssinar + "'", sGravaPonto);
                    if (toCliente.IndStatus == "P")
                    {
                        totPendentes++;
                        if (clienteValidar != clienteAssinar)
                        {
                            rnValidarCliente = String.Concat(toCliente.NumCliente.ToString().PadLeft(9, '0'), toCliente.NcCliente.ToString().PadLeft(2, '0'));
                            break;
                        }
                    }
                }
                if (totPendentes == 0)
                {
                    rnValidarCliente = "PROPOSTA_ASSINADA";
                }
                sGravaPonto = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "totPendentes='" + totPendentes + "'", sGravaPonto);
                #endregion

                sGravaPonto = "50";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "Fim. rnValidarCliente='" + rnValidarCliente + "'", sGravaPonto);
                return this.Infra.RetornarSucesso<String>(rnValidarCliente, new OperacaoRealizadaMensagem("Validação de Cliente"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, sGravaLogHTT + "InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", Message=" + ex.Message, sGravaPonto);
                return this.Infra.TratarExcecao<String>(ex);
            }
        }

        /// <summary>Método privado para validar campos obrigatorios da Assinatura</summary>
        /// <param name="toByaAssinaturaDigital">Transfer Object dos dados da Assinatura</param>
        /// <returns>S - validação OK / N - falhou na validação, campo obrigatorio</returns>
        private String AppCamposObrigatorios(TOByaAssinaturaDigital toByaAssinaturaDigital)
        {
            if (!toByaAssinaturaDigital.IdProcessoAssin.FoiSetado)
            {
                return "S;ID_PROCESSO_ASSIN";
            }
            if (!toByaAssinaturaDigital.DthrProposta.FoiSetado)
            {
                return "S;DTHR_PROPOSTA";
            }
            if (!toByaAssinaturaDigital.ChaveSistOrigem.FoiSetado)
            {
                return "S;CHAVE_SIST_ORIG";
            }
            if (!toByaAssinaturaDigital.LstAssinaturaCliente.FoiSetado)
            {
                return "S;LST_ASSINATURA_CLIENTE";
            }
            List<TOByaAssinaturaCliente> lstAssinatCliente = toByaAssinaturaDigital.LstAssinaturaCliente;
            if (lstAssinatCliente.Count == 0)
            {
                return "S;LST_ASSINATURA_CLIENTE_ZERO";
            }
            foreach (TOByaAssinaturaCliente toCliente in lstAssinatCliente)
            {
                if (!toCliente.IdProcessoAssin.FoiSetado)
                {
                    return "S;LST_ID_PROCESSO_ASSIN";
                }
                if (!toCliente.NumCliente.FoiSetado)
                {
                    return "S;LST_NUM_CLIENTE";
                }
                if (!toCliente.Num2Cliente.FoiSetado)
                {
                    return "S;LST_NUM2_CLIENTE";
                }
                if (!toCliente.NcCliente.FoiSetado)
                {
                    return "S;LST_NC_CLIENTE";
                }
                if (!toCliente.TipoPessoa.FoiSetado)
                {
                    return "S;LST_TIPO_PESSOA";
                }
            }

            return "N;";
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toByaAssinaturaDigital">Transfer Object da Assinatura Digital</param>
        /// <returns>TO Limite Negociado</returns>
        private TOLimiteNegociado PopularTOLimiteNegociado(TOByaAssinaturaDigital toByaAssinaturaDigital)
        {
            TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado();
            List<TOByaAssinaturaCliente> lstAssinatCliente = toByaAssinaturaDigital.LstAssinaturaCliente;
            foreach (TOByaAssinaturaCliente toCliente in lstAssinatCliente)
            {
                toLimiteNegociado.NumCliente = toCliente.NumCliente;
                toLimiteNegociado.Num2Cliente = toCliente.Num2Cliente;
                toLimiteNegociado.NcCliente = toCliente.NcCliente;
                break;
            }
            toLimiteNegociado.TipoPessoa = TiposPessoa.Fisica;
            String numUnicoCredito = toByaAssinaturaDigital.ChaveSistOrigem.ToString().Trim();
            numUnicoCredito = numUnicoCredito.Replace("BLE", String.Empty);
            toLimiteNegociado.NumUnicoCredito = numUnicoCredito;
            String idPropostaBle = String.Concat("BLE", numUnicoCredito);
            toLimiteNegociado.IdPropostaBle = idPropostaBle;
            return toLimiteNegociado;
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toLimiteNegociado">Transfer Object Limite Negociado</param>
        /// <returns>TO Cliente Proc Bya</returns>
        private TOClienteProcBya PopularTOClienteProcBya(TOLimiteNegociado toLimiteNegociado)
        {
            TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
            toClienteProcBya.NumCliente = toLimiteNegociado.NumCliente;
            toClienteProcBya.Num2Cliente = toLimiteNegociado.Num2Cliente;
            toClienteProcBya.NcCliente = toLimiteNegociado.NcCliente;
            toClienteProcBya.DthrInicioProc = toLimiteNegociado.DthrNegociacaoLg;
            return toClienteProcBya;
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="oParametros">Parametros tipo string: Identificador, MensagemOrigem, IndTelaBss</param>
        /// <param name="bRetornoOrigem">Parametro tipo boolean: RetornoOrigem</param>
        /// <param name="iCodRetorno">Parametro tipo Int16: CodRetorno</param>
        /// <returns>TO Bya Assinatura Digital</returns>
        private TOByaAssinaturaDigital PopularTOByaAssinaturaDigital(string[] oParametros, Boolean bRetornoOrigem, Int16 iCodRetorno)
        {
            TOByaAssinaturaDigital toByaAssinaturaDigital = new TOByaAssinaturaDigital();
            toByaAssinaturaDigital.Identificador = oParametros[0];
            toByaAssinaturaDigital.RetornoOrigem = bRetornoOrigem;
            toByaAssinaturaDigital.MensagemOrigem = oParametros[1];
            toByaAssinaturaDigital.CodRetorno = iCodRetorno;
            toByaAssinaturaDigital.IndTelaBss = oParametros[2];
            return toByaAssinaturaDigital;
        }
        #endregion
    }
}