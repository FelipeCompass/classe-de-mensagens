/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/bleslnxn_limitenegociado/pgm/Bleslnxn_LimiteNegociadoGerenciar.cs $
* Revisao        - $Revision: 15424 $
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
    public class LimiteNegociadoGerenciar : AplicacaoRegraNegocio
    {
        String sGravaLogHTT = "NAO";
        String sLogHTT = String.Empty;

        #region VARIAVEIS GLOBAIS
        string[] pontoChamada;

        String sPontoPrograma = String.Empty;
        String sMensagem = String.Empty;
        String sIdentificador = String.Empty;

        String sNumCliente = String.Empty;
        String sNcCliente = String.Empty;
        String sCodCliente = String.Empty;
        #endregion

        #region METODOS PUBLICOS
        /// <summary>Obtém proposta ativa (SIT_NEGOCIACAO 2 ou 6) e DT_ENCERRAMENTO nula.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente tabela BLE.LIMITE_NEGOCIADO</param>
        /// <returns>Deve-se testar por toLimiteNegociado.Contratado: S, existe proposta ATIVA - N, não existe.</returns>
        public virtual Retorno<TOLimiteNegociado> ObterPropostaAtiva(TOLimiteNegociado toLimiteNegociado)
        {
            String sNomeRotina = "ObterPropostaAtiva";
            String sChaveLog = "Bleslnxn_Gerenciar_Obter_Proposta_Ativa";
            String sVersao = "UDS2118T-25.05.2023";
            String sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    String campo = String.Concat("NUM_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    String campo = String.Concat("NUM2_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    String campo = String.Concat("NC_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    String campo = String.Concat("TIPO_PESSOA", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                Bleqlnxn.LimiteNegociado bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                char contratado = 'N';
                #endregion

                #region BLE.LIMITE_NEGOCIADO - CONTAR ATIVA
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.ContarPropostaAtiva=" + sXMLDados, sPontoPrograma);
                Retorno<Int64> retContar = bdLimiteNegociado.ContarPropostaAtiva(toLimiteNegociado);
                if (!retContar.OK)
                {
                    sPontoPrograma = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.ContarPropostaAtiva=" + retContar.Mensagem, sPontoPrograma);
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retContar.Mensagem);
                }
                sPontoPrograma = "30";
                Int64 total = retContar.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ContarPropostaAtiva=" + total, sPontoPrograma);
                #endregion

                if (total > 0)
                {
                    #region BLE.LIMITE_NEGOCIADO - OBTER ATIVA
                    sPontoPrograma = "40";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);
                    Retorno<TOLimiteNegociado> retObter = bdLimiteNegociado.ObterPropostaAtiva(toLimiteNegociado);
                    if (!retObter.OK)
                    {
                        sPontoPrograma = "50";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.ContarPropostaAtiva=" + retObter.Mensagem, sPontoPrograma);
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(retObter.Mensagem);
                    }
                    contratado = 'S';
                    toLimiteNegociado = retObter.Dados;
                    sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                    sPontoPrograma = "60";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);
                    #endregion
                }
                sPontoPrograma = "60";
                toLimiteNegociado.Contratado = contratado;
                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);

                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim. contratado=" + contratado, sPontoPrograma);
                return this.Infra.RetornarSucesso(toLimiteNegociado, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Alterar dados da tabela BYA.CLIENTE_PROCESSO e gravar OPERADOR quem cancelou pedido de assinatura app.</summary>
        /// <param name="toByaAssinaturaDigital">Transfer Object de entrada referente tabela BYA.ASSINATURA_DIGITAL</param>
        /// <param name="toClienteProcBya">Transfer Object de entrada referente tabela BYA.CLIENTE_PROCESSO</param>
        /// <returns>Deve-se testar por toLimiteNegociado.Contratado: S, existe proposta ATIVA - N, não existe.</returns>
        public virtual Retorno<Int32> ByaAlterar(TOByaAssinaturaDigital toByaAssinaturaDigital, TOClienteProcBya toClienteProcBya)
        {
            String sNomeRotina = "ByaAlterar";
            String sChaveLog = "Bleslnxn_Gerenciar_Bya_Alterar";
            String sVersao = "UDS045-26/04/2024";
            String sXMLDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toByaAssinaturaDigital.IdProcessoAssin.FoiSetado)
                {
                    String campo = String.Concat("ID_PROCESSO_ASSIN", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                if (!toClienteProcBya.NumCliente.FoiSetado)
                {
                    String campo = String.Concat("NUM_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                if (!toClienteProcBya.Num2Cliente.FoiSetado)
                {
                    String campo = String.Concat("NUM2_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                if (!toClienteProcBya.NcCliente.FoiSetado)
                {
                    String campo = String.Concat("NC_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                if (!toClienteProcBya.TipoPessoa.FoiSetado)
                {
                    String campo = String.Concat("TIPO_PESSOA", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                if (!toClienteProcBya.IndProcesso.FoiSetado)
                {
                    String campo = String.Concat("IND_PROCESSO", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                if (toClienteProcBya.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toClienteProcBya.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toClienteProcBya.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toClienteProcBya.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                Ble.Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Ble.Blesexxn.Comunicacao>();
                #endregion

                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-00151", "ID_PROCESSO_ASSIN", toByaAssinaturaDigital.IdProcessoAssin + ". Pedido cancelado pelo usuário " + this.Infra.Usuario.Matricula);

                #region BYA.CLIENTE_PROCESSO - ALTERAR
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoAlterar=" + sXMLDados, sPontoPrograma);
                Retorno<Int32> retByaAlterar = rnComunicacao.ByaClienteProcessoAlterar(toClienteProcBya);
                if (!retByaAlterar.OK)
                {
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesexxn.ByaClienteProcessoAlterar=" + retByaAlterar.Mensagem, sPontoPrograma);
                    return this.Infra.RetornarFalha<Int32>(retByaAlterar.Mensagem);
                }
                sPontoPrograma = "20";
                Int64 total = retByaAlterar.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoAlterar=" + total, sPontoPrograma);
                #endregion

                sPontoPrograma = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(1, new OperacaoRealizadaMensagem("Bya Alterar"));
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Obtém proposta ativa (SIT_NEGOCIACAO 2 ou 6) e DT_ENCERRAMENTO nula.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente tabela BLE.LIMITE_NEGOCIADO</param>
        /// <returns>Deve-se testar por toLimiteNegociado.Contratado: S, existe proposta ATIVA - N, não existe.</returns>
        public virtual Retorno<String> ImprimirPropostaAtiva(TOLimiteNegociado toLimiteNegociado)
        {
            String sNomeRotina = "ImprimirPropostaAtiva";
            String sChaveLog = "Bleslnxn_Gerenciar_Imp_Prop_Ativa";
            String sVersao = "UDS045-11/04/2024";
            String sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    String campo = String.Concat("NUM_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    String campo = String.Concat("NUM2_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    String campo = String.Concat("NC_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    String campo = String.Concat("TIPO_PESSOA", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.DthrNegociacaoLg.FoiSetado)
                {
                    String campo = String.Concat("DTHR_NEGOCIACAO_LG", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NomeCliente.FoiSetado)
                {
                    String campo = String.Concat("NOME_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.SistemaOrigem.FoiSetado)
                {
                    String campo = String.Concat("SISTEMA_ORIGEM", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<String>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                Bleqlnxn.LimiteNegociado bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                char contratado = 'N';
                String pathImpressao = String.Empty;
                String sNomeCliente = toLimiteNegociado.NomeCliente;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - CONTAR ATIVA
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.ContarPropostaAtiva=" + sXMLDados, sPontoPrograma);
                Retorno<Int64> retContar = bdLimiteNegociado.ContarPropostaAtiva(toLimiteNegociado);
                if (!retContar.OK)
                {
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.ContarPropostaAtiva=" + retContar.Mensagem, sPontoPrograma);
                    return this.Infra.RetornarFalha<String>(retContar.Mensagem);
                }
                sPontoPrograma = "20";
                Int64 total = retContar.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ContarPropostaAtiva=" + total, sPontoPrograma);
                #endregion

                if (total > 0)
                {
                    #region BLE.LIMITE_NEGOCIADO - OBTER ATIVA
                    sPontoPrograma = "30";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);
                    Retorno<TOLimiteNegociado> retObter = bdLimiteNegociado.ObterPropostaAtiva(toLimiteNegociado);
                    if (!retObter.OK)
                    {
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.ContarPropostaAtiva=" + retObter.Mensagem, sPontoPrograma);
                        return this.Infra.RetornarFalha<String>(retObter.Mensagem);
                    }
                    sPontoPrograma = "40";
                    toLimiteNegociado = retObter.Dados;
                    sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);
                    contratado = 'S';
                    #endregion
                }

                if (contratado == 'S')
                {
                    toLimiteNegociado.NomeCliente = sNomeCliente;
                    String codCliente = Convert.ToUInt64(sCodCliente).ToString(@"000\.000\.000\-00");

                    sPontoPrograma = "50";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.GerarImpressaoPropAtiva", sPontoPrograma);
                    pathImpressao = this.GerarImpressaoPropAtiva(toLimiteNegociado, codCliente);
                    sPontoPrograma = "60";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.GerarImpressaoPropAtiva", sPontoPrograma);
                }

                sPontoPrograma = "70";
                toLimiteNegociado.Contratado = contratado;

                sPontoPrograma = "80";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim. pathImpressao=" + pathImpressao, sPontoPrograma);
                return this.Infra.RetornarSucesso(pathImpressao, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<String>(ex);
            }
        }

        /// <summary>Obtém proposta ativa (SIT_NEGOCIACAO 2 ou 6) e DT_ENCERRAMENTO nula.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente tabela BLE.LIMITE_NEGOCIADO</param>
        /// <returns>Deve-se testar por toLimiteNegociado.Contratado: S, existe proposta ATIVA - N, não existe.</returns>
        public virtual Retorno<TOLimiteNegociado> ObterIdPropostaBle(TOLimiteNegociado toLimiteNegociado)
        {
            String sNomeRotina = "ObterIdPropostaBle";
            String sChaveLog = "Bleslnxn_Gerenciar_Obter_Id_Proposta_BLE";
            String sVersao = "VAR2180P-14/06/2024";
            String sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    String campo = String.Concat("NUM_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    String campo = String.Concat("NUM2_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    String campo = String.Concat("NC_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    String campo = String.Concat("TIPO_PESSOA", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.SiglaSistemaOrig.FoiSetado)
                {
                    String campo = String.Concat("SIGLA_SISTMA_ORIG", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NumUnicoCredito.FoiSetado)
                {
                    if (!toLimiteNegociado.AgenciaOperador.FoiSetado)
                    {
                        String campo = String.Concat("AGENCIA_OPERADOR", " em ", sChaveLog.ToUpper());
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                    }
                    if (!toLimiteNegociado.CodContaMae.FoiSetado)
                    {
                        String campo = String.Concat("COD_CONTA_MAE", " em ", sChaveLog.ToUpper());
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                    }
                    if (!toLimiteNegociado.NumuniBluSeq.FoiSetado)
                    {
                        String campo = String.Concat("NUMUNI_BLU_SEQ", " em ", sChaveLog.ToUpper());
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new CampoObrigatorioMensagem(campo));
                    }
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                Bleqlnxn.LimiteNegociado bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                #endregion

                #region BLE.LIMITE_NEGOCIADO - CONTAR_PROPOSTA
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.Contar=" + sXMLDados, sPontoPrograma);
                Retorno<Int64> retContar = bdLimiteNegociado.Contar(toLimiteNegociado);
                if (!retContar.OK)
                {
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.Contar=" + retContar.Mensagem, sPontoPrograma);
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(retContar.Mensagem);
                }
                sPontoPrograma = "20";
                Int64 total = retContar.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.Contar='" + total + "'", sPontoPrograma);
                #endregion

                if (total == 1)
                {
                    #region BLE.LIMITE_NEGOCIADO - OBTER_PROPOSTA
                    sPontoPrograma = "30";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleqlnxn.ObterProposta=" + sXMLDados, sPontoPrograma);
                    Retorno<TOLimiteNegociado> retObter = bdLimiteNegociado.ObterPropostaApp(toLimiteNegociado);
                    if (!retObter.OK)
                    {
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleqlnxn.ObterProposta=" + retObter.Mensagem, sPontoPrograma);
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(retObter.Mensagem);
                    }
                    toLimiteNegociado = retObter.Dados;
                    sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                    sPontoPrograma = "40";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleqlnxn.ObterProposta=" + sXMLDados, sPontoPrograma);
                    #endregion
                }
                else
                {
                    if (total == 0)
                    {
                        sPontoPrograma = "50";
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.FiltroNaoEncontrado, null));
                    }
                    else
                    {
                        sPontoPrograma = "60";
                        string[] oArgumentos = { total.ToString() };
                        return this.Infra.RetornarFalha<TOLimiteNegociado>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.FiltroVariosRegistros, oArgumentos));
                    }
                }

                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim=" + sXMLDados, sPontoPrograma);
                return this.Infra.RetornarSucesso(toLimiteNegociado, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<TOLimiteNegociado>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados de solicitação de LIMITES.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Int32> ExcluirNegociados(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "ExcluirNegociados";
            String sChaveLog = "Bleslnxn_Gerenciar_Excluir_Negociados";
            String sVersao = "UDS2118T-25.04.2023";
            String sXmlDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                string[] camposObrigatorios = this.CamposObrigatorios(sNomeRotina, toMixProdutosPF).Split(';');
                if (camposObrigatorios[0] == "S")
                {
                    String campo = String.Concat(camposObrigatorios[1], " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                Retorno<Int32> retInt32 = null;
                Blesl1xn.LimiteCalculado rnLimiteCalculado = this.Infra.InstanciarRN<Blesl1xn.LimiteCalculado>();
                if (toMixProdutosPF.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toMixProdutosPF.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toMixProdutosPF.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toMixProdutosPF.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXmlDados, sPontoPrograma);
                #endregion

                #region BLE.PRODUTO_LIM_NEGOC - EXCLUIR
                sPontoPrograma = "130";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.ExcluirProdLimNegoc", sPontoPrograma);
                retInt32 = this.AcaoProdutoLimNegoc(toMixProdutosPF, "Exclusao");
                if (!retInt32.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retInt32.Mensagem);
                }
                sPontoPrograma = "150";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.ExcluirProdLimNegoc", sPontoPrograma);
                #endregion

                #region BLE.DIVISAO_LIM_NEGOC - EXCLUIR
                sPontoPrograma = "100";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.ExcluirDivLimNegoc=" + sXmlDados, sPontoPrograma);
                retInt32 = this.AcaoDivisaoLimNegoc(toMixProdutosPF, "Exclusao");
                if (!retInt32.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retInt32.Mensagem);
                }
                sPontoPrograma = "120";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.ExcluirDivLimNegoc", sPontoPrograma);
                #endregion

                #region BLE.LIMITE_NEGOCIADO - EXCLUIR
                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.ExcluirLimNegoc", sPontoPrograma);
                retInt32 = this.AcaoLimiteNegociado(toMixProdutosPF, "Exclusao");
                if (!retInt32.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retInt32.Mensagem);
                }
                sPontoPrograma = "90";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.ExcluirLimNegoc", sPontoPrograma);
                #endregion

                sPontoPrograma = "160";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(1, new OperacaoRealizadaMensagem("Retorno Excluir Negociados"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados de solicitação de LIMITES.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMixProdutosPF> IncluirNegociados(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "IncluirNegociados";
            String sChaveLog = "Bleslnxn_Gerenciar_Incluir_Negociados";
            String sVersao = "UDS2118T-25.04.2023";
            String sXMLDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                string[] camposObrigatorios = this.CamposObrigatorios(sNomeRotina, toMixProdutosPF).Split(';');
                if (camposObrigatorios[0] == "S")
                {
                    String campo = String.Concat(camposObrigatorios[1], " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                Blesl1xn.LimiteCalculado rnLimiteCalculado = this.Infra.InstanciarRN<Blesl1xn.LimiteCalculado>();
                if (toMixProdutosPF.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toMixProdutosPF.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toMixProdutosPF.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toMixProdutosPF.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;
                #endregion

                #region LIMITE_CALCULADO - OBTER
                TOLimiteCalculado toLimiteCalculado = this.PopularTOLimiteCalculado(toMixProdutosPF);
                sXMLDados = Conversor.Serializar<TOLimiteCalculado>(toLimiteCalculado);

                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesl1xn.ListarDesc=" + sXMLDados, sPontoPrograma);
                Retorno<List<TOLimiteCalculado>> retListarDesc = rnLimiteCalculado.ListarDesc(toLimiteCalculado, null);
                if (!retListarDesc.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(retListarDesc.Mensagem);
                }
                sPontoPrograma = "30";
                DateTime dthrCalculoLg = retListarDesc.Dados[0].DthrCalculoLg;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesl1xn.ListarDesc. dthrCalculoLg=" + dthrCalculoLg, sPontoPrograma);

                sPontoPrograma = "40";
                toLimiteCalculado.DthrCalculoLg = dthrCalculoLg;
                sXMLDados = Conversor.Serializar<TOLimiteCalculado>(toLimiteCalculado);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesl1xn.Obter=" + sXMLDados, sPontoPrograma);
                Retorno<TOLimiteCalculado> retObterCalc = rnLimiteCalculado.Obter(toLimiteCalculado);
                if (!retObterCalc.OK)
                {
                    sPontoPrograma = "50";
                    sMensagem = retObterCalc.Mensagem.ParaUsuario;
                    sIdentificador = retObterCalc.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesl1xn.Obter. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Blesl1xn.Obter" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sXMLDados = Conversor.Serializar<TOLimiteCalculado>(retObterCalc.Dados);
                sPontoPrograma = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesl1xn.Obter=" + sXMLDados, sPontoPrograma);
                toMixProdutosPF.LimiteCalculado = retObterCalc.Dados;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - INCLUIR
                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.IncluirLimNegoc", sPontoPrograma);
                Retorno<Int32> retIncluirLimNegoc = this.AcaoLimiteNegociado(toMixProdutosPF, "Inclusao");
                if (!retIncluirLimNegoc.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(retIncluirLimNegoc.Mensagem);
                }
                sPontoPrograma = "90";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.IncluirLimNegoc", sPontoPrograma);
                #endregion

                #region BLE.DIVISAO_LIM_NEGOC - INCLUIR
                sPontoPrograma = "100";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.IncluirDivLimNegoc=" + sXMLDados, sPontoPrograma);
                Retorno<Int32> retIncluirDivLimNegoc = this.AcaoDivisaoLimNegoc(toMixProdutosPF, "Inclusao");
                if (!retIncluirDivLimNegoc.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(retIncluirDivLimNegoc.Mensagem);
                }
                sPontoPrograma = "120";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.IncluirDivLimNegoc", sPontoPrograma);
                #endregion

                #region BLE.PRODUTO_LIM_NEGOC - INCLUIR
                sPontoPrograma = "130";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.IncluirProdLimNegoc", sPontoPrograma);
                Retorno<Int32> retIncluirProdLimNegoc = this.AcaoProdutoLimNegoc(toMixProdutosPF, "Inclusao");
                if (!retIncluirProdLimNegoc.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(retIncluirProdLimNegoc.Mensagem);
                }
                sPontoPrograma = "150";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.IncluirProdLimNegoc", sPontoPrograma);
                #endregion

                sPontoPrograma = "160";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(toMixProdutosPF, new OperacaoRealizadaMensagem("Retorno Incluir Negociados"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Obtém proposta ativa (SIT_NEGOCIACAO 2 ou 6) e DT_ENCERRAMENTO nula.</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada referente tabela BLE.LIMITE_NEGOCIADO</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<List<TOProdutoLimNegoc>> ListarContratados(TOLimiteNegociado toLimiteNegociado)
        {
            String sNomeRotina = "ListarContratados";
            String sChaveLog = "Bleslnxn_Gerenciar_Listar_Contratados";
            String sVersao = "UDS2118T-25.05.2026";
            String sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    String campo = String.Concat("NUM_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    String campo = String.Concat("NUM2_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    String campo = String.Concat("NC_CLIENTE", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem(campo));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    String campo = String.Concat("TIPO_PESSOA", " em ", sChaveLog.ToUpper());
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new CampoObrigatorioMensagem(campo));
                }
                #endregion

                #region DECLARACAO VARIAVEIS
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "Versao='" + sVersao + "', sGravaLogHTT='" + sGravaLogHTT + "'. Inicio=" + sXMLDados, sPontoPrograma);
                Bleqlnxn.LimiteNegociado bdLimiteNegociado = this.Infra.InstanciarBD<Bleqlnxn.LimiteNegociado>();
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                List<TOProdutoLimNegoc> listaContratados = new List<TOProdutoLimNegoc>();
                #endregion

                #region BLE.LIMITE_NEGOCIADO - VERIFICAR_PROPOSTA_ATIVA
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Gerenciar.ObterPropostaAtiva=" + sXMLDados, sPontoPrograma);
                Retorno<TOLimiteNegociado> retPropostaAtiva = this.ObterPropostaAtiva(toLimiteNegociado);
                if (!retPropostaAtiva.OK)
                {
                    sPontoPrograma = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleslnxn.Gerenciar.ObterPropostaAtiva=" + retPropostaAtiva.Mensagem, sPontoPrograma);
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(retPropostaAtiva.Mensagem);
                }
                sPontoPrograma = "30";
                toLimiteNegociado = retPropostaAtiva.Dados;
                char contratado = toLimiteNegociado.Contratado;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Gerenciar.ObterPropostaAtiva. contratado='" + contratado + "'", sPontoPrograma);
                #endregion

                if (contratado == 'S')
                {
                    #region BLE.PRODUTO_LIM_NEGOC - LISTAR
                    TOProdutoLimNegoc toProdutoLimNegoc = new TOProdutoLimNegoc();
                    toProdutoLimNegoc.NumCliente = toLimiteNegociado.NumCliente;
                    toProdutoLimNegoc.TipoPessoa = "F";
                    toProdutoLimNegoc.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg;
                    sXMLDados = Conversor.Serializar<TOProdutoLimNegoc>(toProdutoLimNegoc);

                    sPontoPrograma = "40";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesplxn.ListarProdutosPrioridades=" + sXMLDados, sPontoPrograma);
                    Retorno<List<TOProdutoLimNegoc>> retProdutos = rnProdutoLimNegoc.ListarProdutosPrioridades(toProdutoLimNegoc, null);
                    if (!retProdutos.OK)
                    {
                        sPontoPrograma = "50";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesplxn.ListarProdutosPrioridades=" + retProdutos.Mensagem, sPontoPrograma);
                        return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(retProdutos.Mensagem);
                    }
                    listaContratados = retProdutos.Dados;
                    sPontoPrograma = "60";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesplxn.ListarProdutosPrioridades='" + listaContratados.Count + "'", sPontoPrograma);
                    #endregion
                }

                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(listaContratados, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sGravaPonto + "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP002", sChaveLog, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'");
                return this.Infra.TratarExcecao<List<TOProdutoLimNegoc>>(ex);
            }
        }
        #endregion

        #region METODOS PRIVADOS
        ///<summary>Rotina para gerar dados do relatório</summary>
        /// <param name="toLimiteNegociado">Transfer Object de entrada com os dados da proposta do relatório</param>
        /// <param name="codCliente">CPF do cliente com máscara</param>
        /// <returns>Retorna caminho do relatório gerado</returns>
        private String GerarImpressaoPropAtiva(TOLimiteNegociado toLimiteNegociado, String codCliente)
        {
            StringBuilder linha = new StringBuilder();

            String agenciaCliente = toLimiteNegociado.AgeContaCorr.ToString().PadLeft(4, '0');
            String contaCliente = String.Concat(toLimiteNegociado.EspContaCorr.ToString().PadLeft(2, '0'),
                                                toLimiteNegociado.CtaContaCorr.ToString().PadLeft(8, '0'));
            contaCliente = Convert.ToUInt64(contaCliente).ToString(@"00\.000000\-00");

            Int16 posCampos = -1;
            string[] camposImpressao = { "NOME CLIENTE", "CPF", "TIPO PESSOA", "AGÊNCIA", "CONTA CLIENTE", "RISCO", "PERFIL",
                "COMPROM.MÁXIMO CRÉDITO", "COMPROM.SUGERIDO CRÉDITO", "COMPROM.SOLICITADO CRÉDITO", "COMPROM.CONTRATADO CRÉDITO",
                "COMPROM.MÁXIMO CARTÃO", "COMPROM.SUGERIDO CARTÃO", "COMPROM.SOLICITADO CARTÃO", "COMPROM.CONTRATADO CARTÃO",
                "DATA CÁLCULO", "DATA NEGOCIAÇÃO"};
            Int32 totCampos = camposImpressao.Length;

            Int16 iComprometimento = 30;
            Int16[] tamanhoColunas = { 33, //NOME CLIENTE
                                       16, //CPF
                                       13, //TIPO PESSOA
                                       12, //AGÊNCIA
                                       17, //CONTA CLIENTE
                                       10, //RISCO
                                       10, //PERFIL
                                       iComprometimento, //COMPROM.MÁXIMO CRÉDITO
                                       iComprometimento, //COMPROM.SUGERIDO CRÉDITO
                                       iComprometimento, //COMPROM.SOLICITADO CRÉDITO
                                       iComprometimento, //COMPROM.CONTRATADO CRÉDITO
                                       iComprometimento, //COMPROM.MÁXIMO CARTÃO
                                       iComprometimento, //COMPROM.SUGERIDO CARTÃO
                                       iComprometimento, //COMPROM.SOLICITADO CARTÃO
                                       iComprometimento, //COMPROM.CONTRATADO CARTÃO
                                       30, //DATA CÁLCULO
                                       20, //DATA NEGOCIAÇÃO
                                      };

            using (RelatorioPadrao relatorio = new RelatorioPadrao(this.Infra))
            {
                //Define colunas do relatório
                for (int i = 0; i < totCampos; i++)
                {
                    relatorio.Colunas.Add(new Coluna(camposImpressao[i], tamanhoColunas[i]));
                }

                posCampos++; //NOME CLIENTE
                String nomeCliente = toLimiteNegociado.NomeCliente.ToString().Trim();
                if (nomeCliente.Length > tamanhoColunas[posCampos])
                {
                    nomeCliente = String.Concat(nomeCliente.Substring(0, tamanhoColunas[posCampos] - 5), "...");
                }
                linha.Append(nomeCliente.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //CPF CLIENTE
                linha.Append(codCliente.PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //TIPO PESSOA
                linha.Append(toLimiteNegociado.TipoPessoa.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //AGÊNCIA 
                linha.Append(agenciaCliente.PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //CONTA CLIENTE
                linha.Append(contaCliente.PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //RISCO
                linha.Append(toLimiteNegociado.ClassifRiscoMix.ToString().PadLeft(2, '0').PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //PERFIL
                linha.Append(toLimiteNegociado.CodTpPerfilMix.ToString().PadLeft(4, '0').PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.MÁXIMO CRÉDITO
                linha.Append(toLimiteNegociado.LimiteMaxCalc.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.SUGERIDO CRÉDITO
                linha.Append(toLimiteNegociado.LimiteGlobalCalc.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.SOLICITADO CRÉDITO
                linha.Append(toLimiteNegociado.LimGlobalNegoc.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.CONTRATADO CRÉDITO
                linha.Append(toLimiteNegociado.LimiteContratado.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.MÁXIMO CARTÃO
                linha.Append(toLimiteNegociado.LgCtMaxSugerido.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.SUGERIDO CARTÃO
                linha.Append(toLimiteNegociado.LgCtSugerido.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.SOLICITADO CARTÃO
                linha.Append(toLimiteNegociado.LgCtSolicitado.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //COMPROM.CONTRATADO CARTÃO
                linha.Append(toLimiteNegociado.LgCtContratado.ToString().PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //DATA CÁLCULO
                linha.Append(toLimiteNegociado.DthrCalculoLg.ToString().Substring(0, 10).PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                posCampos++; //DATA NEGOCIAÇÃO
                linha.Append(toLimiteNegociado.DthrNegociacaoLg.ToString().Substring(0, 10).PadRight(relatorio.Colunas[camposImpressao[posCampos]].Tamanho));

                relatorio.AdicionarLinha(linha.ToString());

                return relatorio.NomeArquivoVirtual;
            }
        }

        /// <summary>Método privado para incluir registros na tabela BLE.PRODUTO_LIM_NEGOC</summary>
        /// <param name="toMixProdutosPF">Transfer Object dos dados da Assinatura</param>
        /// <param name="sAcao">Parametros para INCLUIR ou EXCLUIR</param>
        /// <returns>Retorna 1 com inclusão sucesso</returns>
        private Retorno<Int32> AcaoDivisaoLimNegoc(TOMixProdutosPF toMixProdutosPF, String sAcao)
        {
            String sNomeRotina = "AcaoDivisaoLimNegoc";
            String sChaveLog = "Bleslnxn_Gerenciar_Acao_Div_Lim_Negoc";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (toMixProdutosPF.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toMixProdutosPF.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toMixProdutosPF.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toMixProdutosPF.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                String sPontoPrograma = "00";
                String sXmlDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
                List<TODivisaoLimNegoc> listaDivisao = new List<TODivisaoLimNegoc>();
                TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio(" + sAcao + ")=" + Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF), sPontoPrograma);

                DateTime dthrNegociacaoLg = toClienteProcBya.DthrInicioProc;

                Blesdlxn.DivisaoLimNegoc rnDivisaoLimNegoc = this.Infra.InstanciarRN<Blesdlxn.DivisaoLimNegoc>();
                if ("Exclusao".Equals(sAcao))
                {
                    #region DIVISAO_LIM_NEGOC - LISTAR
                    TODivisaoLimNegoc toListar = new TODivisaoLimNegoc();
                    toListar.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                    toListar.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                    toListar.TipoPessoa = "F";
                    toListar.DthrNegociacaoLg = dthrNegociacaoLg;
                    sXmlDados = Conversor.Serializar<TODivisaoLimNegoc>(toListar);

                    sPontoPrograma = "10";
                    pontoChamada = new string[] { sPontoPrograma, "Blesdlxn.Listar" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<List<TODivisaoLimNegoc>> retListarDivisao = rnDivisaoLimNegoc.Listar(toListar, null);
                    if (!retListarDivisao.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retListarDivisao.Mensagem);
                    }
                    sPontoPrograma = "20";
                    listaDivisao = retListarDivisao.Dados;
                    sXmlDados = Conversor.Serializar<List<TODivisaoLimNegoc>>(listaDivisao);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    #endregion
                }
                if ("Inclusao".Equals(sAcao))
                {
                    listaDivisao = this.PopularTODivisaoLimNegoc(toMixProdutosPF);
                }

                foreach (TODivisaoLimNegoc toDivLimNegoc in listaDivisao)
                {
                    #region DIVISAO_LIM_NEGOC - CONTAR
                    TODivisaoLimNegoc toContar = new TODivisaoLimNegoc();
                    toContar.NumCliente = toDivLimNegoc.NumCliente;
                    toContar.Num2Cliente = toDivLimNegoc.Num2Cliente;
                    toContar.TipoPessoa = toDivLimNegoc.TipoPessoa;
                    toContar.DthrNegociacaoLg = dthrNegociacaoLg;
                    toContar.TipoProdCred = toDivLimNegoc.TipoProdCred;
                    sXmlDados = Conversor.Serializar<TODivisaoLimNegoc>(toContar);

                    sPontoPrograma = "30";
                    pontoChamada = new string[] { sPontoPrograma, "Blesdlxn.Contar" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<Int64> retDivisaoLimNegocContar = rnDivisaoLimNegoc.Contar(toContar);
                    if (!retDivisaoLimNegocContar.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retDivisaoLimNegocContar.Mensagem);
                    }
                    Int64 totContar = retDivisaoLimNegocContar.Dados;
                    sPontoPrograma = "40";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}='{1}'", pontoChamada[1], totContar), pontoChamada[0]);
                    #endregion

                    if ("Exclusao".Equals(sAcao))
                    {
                        if (totContar > 0)
                        {
                            #region DIVISAO_LIM_NEGOC - EXCLUIR
                            TODivisaoLimNegoc toExcluir = toContar;
                            toExcluir.UltAtualizacao = toDivLimNegoc.UltAtualizacao;
                            sXmlDados = Conversor.Serializar<TODivisaoLimNegoc>(toExcluir);

                            sPontoPrograma = "50";
                            pontoChamada = new string[] { sPontoPrograma, "Blesdlxn.Excluir" };
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                            Retorno<Int32> retExcluirDivisao = rnDivisaoLimNegoc.Excluir(toExcluir);
                            if (!retExcluirDivisao.OK)
                            {
                                return this.Infra.RetornarFalha<Int32>(retExcluirDivisao.Mensagem);
                            }
                            sPontoPrograma = "60";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], retExcluirDivisao.Dados), pontoChamada[0]);
                            #endregion
                        }
                    }
                    if ("Inclusao".Equals(sAcao))
                    {
                        if (totContar == 0)
                        {
                            #region DIVISAO_LIM_NEGOC - INCLUIR
                            sXmlDados = Conversor.Serializar<TODivisaoLimNegoc>(toDivLimNegoc);

                            sPontoPrograma = "70";
                            pontoChamada = new string[] { sPontoPrograma, "Blesdlxn.Incluir" };
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                            Retorno<Int32> retIncluirNegoc = rnDivisaoLimNegoc.Incluir(toDivLimNegoc);
                            if (!retIncluirNegoc.OK)
                            {
                                return this.Infra.RetornarFalha<Int32>(retIncluirNegoc.Mensagem);
                            }
                            sPontoPrograma = "80";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], retIncluirNegoc.Dados), pontoChamada[0]);
                            #endregion
                        }
                    }
                }

                sPontoPrograma = "90";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método privado para incluir registros na tabela BLE.PRODUTO_LIM_NEGOC</summary>
        /// <param name="toMixProdutosPF">Transfer Object dos dados da Assinatura</param>
        /// <param name="sAcao">Parametros para INCLUIR ou EXCLUIR</param>
        /// <returns>Retorna 1 com inclusão sucesso</returns>
        private Retorno<Int32> AcaoLimiteNegociado(TOMixProdutosPF toMixProdutosPF, String sAcao)
        {
            String sNomeRotina = "AcaoLimiteNegociado";
            String sChaveLog = "Bleslnxn_Gerenciar_Acao_Lim_Negoc";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (toMixProdutosPF.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toMixProdutosPF.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toMixProdutosPF.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toMixProdutosPF.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                String sPontoPrograma = "00";
                String sXmlDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio(" + sAcao + ")=" + sXmlDados, sPontoPrograma);

                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;

                #region LIMITE_NEGOCIADO - CONTAR
                TOLimiteNegociado toContar = new TOLimiteNegociado();
                toContar.NumCliente = toClienteProcBya.NumCliente;
                toContar.Num2Cliente = toClienteProcBya.Num2Cliente;
                toContar.NcCliente = toClienteProcBya.NcCliente;
                toContar.TipoPessoa = toClienteProcBya.TipoPessoa;
                toContar.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc;
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toContar);

                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.Contar" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<Int64> retContarLimNegoc = rnLimiteNegociado.Contar(toContar);
                if (!retContarLimNegoc.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retContarLimNegoc.Mensagem);
                }
                Int64 totContar = retContarLimNegoc.Dados;
                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}='{1}'", pontoChamada[1], totContar), pontoChamada[0]);
                #endregion

                if ("Exclusao".Equals(sAcao))
                {
                    if (totContar > 0)
                    {
                        #region LIMITE_NEGOCIADO - OBTER
                        sPontoPrograma = "30";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toContar);
                        pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.Obter" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                        Retorno<TOLimiteNegociado> retObterNegoc = rnLimiteNegociado.Obter(toContar);
                        if (!retObterNegoc.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retObterNegoc.Mensagem);
                        }
                        sPontoPrograma = "40";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(retObterNegoc.Dados);
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);
                        #endregion

                        #region PARECER_OPERADOR - EXCLUIR
                        sPontoPrograma = "50";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toContar);
                        pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.ExcluirParecer" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                        Retorno<Int32> retExcluirParecer = this.ExcluirParecer(retObterNegoc.Dados);
                        if (!retExcluirParecer.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retExcluirParecer.Mensagem);
                        }
                        sPontoPrograma = "60";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(retObterNegoc.Dados);
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);
                        #endregion

                        #region LIMITE_NEGOCIADO - EXCLUIR
                        toContar.UltAtualizacao = retObterNegoc.Dados.UltAtualizacao;
                        sPontoPrograma = "70";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toContar);
                        pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.Excluir" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                        Retorno<Int32> retExcluirNegoc = rnLimiteNegociado.Excluir(toContar);
                        if (!retExcluirNegoc.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retExcluirNegoc.Mensagem);
                        }
                        sPontoPrograma = "80";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], retExcluirNegoc.Dados), pontoChamada[0]);
                        #endregion
                    }
                }
                if ("Inclusao".Equals(sAcao))
                {
                    #region LIMITE_NEGOCIADO - INCLUIR
                    if (totContar == 0)
                    {
                        sPontoPrograma = "85";
                        pontoChamada = new string[] { sPontoPrograma, "PopularTOLimiteNegociado" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}", pontoChamada[1]), pontoChamada[0]);
                        TOLimiteNegociado toLimiteNegociado = this.PopularTOLimiteNegociado(toMixProdutosPF);
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);

                        sPontoPrograma = "90";
                        pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.Incluir" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                        Retorno<Int32> retIncluirNegoc = rnLimiteNegociado.Incluir(toLimiteNegociado);
                        if (!retIncluirNegoc.OK)
                        {
                            return this.Infra.RetornarFalha<Int32>(retIncluirNegoc.Mensagem);
                        }
                        sPontoPrograma = "100";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);
                    }
                    #endregion
                }

                sPontoPrograma = "110";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio", sPontoPrograma);
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método privado para incluir registros na tabela BLE.PRODUTO_LIM_NEGOC</summary>
        /// <param name="toMixProdutosPF">Transfer Object dos dados da Assinatura</param>
        /// <param name="sAcao">Parametros para INCLUIR ou EXCLUIR</param>
        /// <returns>Retorna 1 com inclusão sucesso</returns>
        private Retorno<Int32> AcaoProdutoLimNegoc(TOMixProdutosPF toMixProdutosPF, String sAcao)
        {
            String sNomeRotina = "AcaoProdutoLimNegoc";
            String sChaveLog = "Bleslnxn_Gerenciar_Acao_Prod_Lim_Negoc";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (toMixProdutosPF.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toMixProdutosPF.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toMixProdutosPF.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toMixProdutosPF.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                String sPontoPrograma = "00";
                String sXmlDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
                List<TOProdutoLimNegoc> listaProdutos = new List<TOProdutoLimNegoc>();
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio(" + sAcao + ")=" + sXmlDados, sPontoPrograma);

                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();

                if ("Exclusao".Equals(sAcao))
                {
                    TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;

                    #region BLE.PRODUTO_LIM_NEGOC - LISTAR
                    TOProdutoLimNegoc toListar = new TOProdutoLimNegoc();
                    toListar.NumCliente = toClienteProcBya.NumCliente;
                    toListar.Num2Cliente = toClienteProcBya.Num2Cliente;
                    toListar.TipoPessoa = "F";
                    toListar.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc;
                    sXmlDados = Conversor.Serializar<TOProdutoLimNegoc>(toListar);

                    sPontoPrograma = "10";
                    pontoChamada = new string[] { sPontoPrograma, "Blesplxn.ListarProdutos" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<List<TOProdutoLimNegoc>> retListarProdutos = rnProdutoLimNegoc.ListarProdutos(toListar, null);
                    if (!retListarProdutos.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retListarProdutos.Mensagem);
                    }
                    sPontoPrograma = "20";
                    listaProdutos = retListarProdutos.Dados;
                    sXmlDados = Conversor.Serializar<List<TOProdutoLimNegoc>>(listaProdutos);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    #endregion
                }
                if ("Inclusao".Equals(sAcao))
                {
                    listaProdutos = this.PopularTOProdutoLimNegoc(toMixProdutosPF);
                }
                foreach (TOProdutoLimNegoc toProdutos in listaProdutos)
                {
                    #region PRODUTO_LIM_NEGOC - CONTAR
                    TOProdutoLimNegoc toContar = new TOProdutoLimNegoc();
                    toContar.NumCliente = toProdutos.NumCliente;
                    toContar.Num2Cliente = toProdutos.Num2Cliente;
                    toContar.TipoPessoa = toProdutos.TipoPessoa;
                    toContar.DthrNegociacaoLg = toProdutos.DthrNegociacaoLg;
                    toContar.TipoProdCred = toProdutos.TipoProdCred;
                    toContar.CodProdCred = toProdutos.CodProdCred;
                    sXmlDados = Conversor.Serializar<TOProdutoLimNegoc>(toContar);

                    sPontoPrograma = "30";
                    pontoChamada = new string[] { sPontoPrograma, "Blesplxn.Contar" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}(" + toProdutos.CodProdCred + ")={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<Int64> retContarNegoc = rnProdutoLimNegoc.Contar(toContar);
                    if (!retContarNegoc.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retContarNegoc.Mensagem);
                    }
                    sPontoPrograma = "40";
                    Int64 totContar = retContarNegoc.Dados;
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesplxn.Contar='" + totContar + "'", sPontoPrograma);
                    #endregion

                    if ("Exclusao".Equals(sAcao))
                    {
                        if (totContar > 0)
                        {
                            #region PRODUTO_LIM_NEGOC - EXCLUIR
                            sPontoPrograma = "50";
                            sXmlDados = Conversor.Serializar<TOProdutoLimNegoc>(toProdutos);
                            pontoChamada = new string[] { sPontoPrograma, "Blesplxn.Excluir" };
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}(" + toProdutos.CodProdCred + ")={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                            Retorno<Int32> retIncluirNegoc = rnProdutoLimNegoc.Excluir(toProdutos);
                            if (!retIncluirNegoc.OK)
                            {
                                return this.Infra.RetornarFalha<Int32>(retIncluirNegoc.Mensagem);
                            }
                            sPontoPrograma = "60";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesplxn.Incluir", sPontoPrograma);
                            #endregion
                        }
                    }
                    if ("Inclusao".Equals(sAcao))
                    {
                        if (totContar == 0)
                        {
                            #region PRODUTO_LIM_NEGOC - INCLUIR
                            sXmlDados = Conversor.Serializar<TOProdutoLimNegoc>(toProdutos);

                            sPontoPrograma = "70";
                            pontoChamada = new string[] { sPontoPrograma, "Blesplxn.Incluir" };
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}(" + toProdutos.CodProdCred + ")={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                            Retorno<Int32> retIncluirNegoc = rnProdutoLimNegoc.Incluir(toProdutos);
                            if (!retIncluirNegoc.OK)
                            {
                                return this.Infra.RetornarFalha<Int32>(retIncluirNegoc.Mensagem);
                            }
                            sPontoPrograma = "80";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesplxn.Incluir", sPontoPrograma);
                            #endregion
                        }
                    }
                }

                sPontoPrograma = "90";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio", sPontoPrograma);
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método privado para incluir registros na tabela BLE.LIMITE_NEGOCIADO</summary>
        /// <param name="toLimiteNegociado">Transfer Object dos dados da Proposta</param>
        /// <returns>Retorna 1 com inclusão sucesso</returns>
        private Retorno<Int32> ExcluirParecer(TOLimiteNegociado toLimiteNegociado)
        {
            String sNomeRotina = "ExcluirParecer";
            String sChaveLog = "Bleslnxn_Gerenciar_Excluir_Parecer";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);
                String sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                Blespoxn.ParecerOperador rnParecerOperador = this.Infra.InstanciarRN<Blespoxn.ParecerOperador>();
                #endregion

                String sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + sXmlDados, sPontoPrograma);

                #region BLE.PARECER_OPERADOR - LISTAR
                TOParecerOperador toListar = new TOParecerOperador();
                toListar.NumCliente = toLimiteNegociado.NumCliente;
                toListar.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toListar.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toListar.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg;
                toListar.TipoPessoa = "F";
                sXmlDados = Conversor.Serializar<TOProdutoLimNegoc>(toListar);

                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Blespoxn.Listar" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<List<TOParecerOperador>> retListarParecer = rnParecerOperador.Listar(toListar, null);
                if (!retListarParecer.OK)
                {
                    return this.Infra.RetornarFalha<Int32>(retListarParecer.Mensagem);
                }
                sPontoPrograma = "20";
                List<TOParecerOperador> lista = retListarParecer.Dados;
                sXmlDados = Conversor.Serializar<List<TOParecerOperador>>(lista);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                #endregion

                #region BLE.PARECER_OPERADOR - EXCLUIR
                foreach (TOParecerOperador toParecer in lista)
                {
                    sPontoPrograma = "30";
                    pontoChamada = new string[] { sPontoPrograma, "Blespoxn.Excluir" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<Int32> retExcluir = rnParecerOperador.Excluir(toParecer);
                    if (!retExcluir.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retExcluir.Mensagem);
                    }
                    sPontoPrograma = "40";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                }
                #endregion

                sPontoPrograma = "50";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio", sPontoPrograma);
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Método privado para validar campos obrigatorios</summary>
        /// <param name="sRotina">Rotina que será validado os campos obrigatórios</param>
        /// <param name="toMixProdutosPF">Transfer Object dos dados da Assinatura</param>
        /// <returns>S - validação OK / N - falhou na validação, campo obrigatorio</returns>
        private String CamposObrigatorios(String sRotina, TOMixProdutosPF toMixProdutosPF)
        {
            if (!toMixProdutosPF.NumCliente.FoiSetado)
            {
                return "S;NUM_CLIENTE";
            }
            if (!toMixProdutosPF.Num2Cliente.FoiSetado)
            {
                return "S;NUM2_CLIENTE";
            }
            if (!toMixProdutosPF.NcCliente.FoiSetado)
            {
                return "S;NC_CLIENTE";
            }
            if (!toMixProdutosPF.TipoPessoa.FoiSetado)
            {
                return "S;TIPO_PESSOA";
            }
            if (!toMixProdutosPF.IndNaoCorrentista.FoiSetado)
            {
                return "S;IND_NAO_CORRENTISTA";
            }
            if (!toMixProdutosPF.ClienteProcBya.FoiSetado)
            {
                return "S;TO_CLIENTE_PROC_BYA";
            }
            if (sRotina == "ExcluirNegociados")
            {
                if (!toMixProdutosPF.LimiteCalculado.FoiSetado)
                {
                    return "S;TO_LIMITE_CALCULADO";
                }
                if (!toMixProdutosPF.LimiteCalculado.LerConteudoOuPadrao().DthrCalculoLg.FoiSetado)
                {
                    return "S;DTHR_CALCULO_LG";
                }
            }
            if (sRotina == "IncluirNegociados")
            {
                if (!toMixProdutosPF.SiglaSistemaOrig.FoiSetado)
                {
                    return "S;SIGLA_SISTEMA_ORIG";
                }
                if (!toMixProdutosPF.CodAlcada.FoiSetado)
                {
                    return "S;COD_ALCADA";
                }
                if (!toMixProdutosPF.IdPropostaCalc.FoiSetado)
                {
                    return "S;ID_PROPOSTA_CALC";
                }
                if (!toMixProdutosPF.CodContaMae.FoiSetado)
                {
                    return "S;COD_CONTA_MAE";
                }
                if (!toMixProdutosPF.StringValidarValores.FoiSetado)
                {
                    return "S;STRING_VALIDAR_VALORES";
                }
            }
            return "N;";
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toMixProdutosPF">Transfer Object da Assinatura Digital</param>
        /// <returns>TO Limite Negociado</returns>
        private TOLimiteCalculado PopularTOLimiteCalculado(TOMixProdutosPF toMixProdutosPF)
        {
            TOLimiteCalculado toLimiteCalculado = new TOLimiteCalculado();
            toLimiteCalculado.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
            toLimiteCalculado.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
            toLimiteCalculado.NcCliente = toMixProdutosPF.NcCliente.LerConteudoOuPadrao();
            toLimiteCalculado.TipoPessoa = "F";
            return toLimiteCalculado;
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toMixProdutosPF">Transfer Object da Assinatura Digital</param>
        /// <returns>TO Limite Negociado</returns>
        private TOLimiteNegociado PopularTOLimiteNegociado(TOMixProdutosPF toMixProdutosPF)
        {
            #region VARIAVEIS_AUXILIARES
            TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;

            TOLimiteCalculado toLimiteCalculado = new TOLimiteCalculado();
            toLimiteCalculado = toMixProdutosPF.LimiteCalculado;

            Decimal percVariacaoLG1 = 0;
            Decimal percVariacaoLG2 = 0;

            Decimal codPoliticaBov = 0;
            if (toClienteProcBya.CodPoliticaBov.FoiSetado)
            {
                codPoliticaBov = toClienteProcBya.CodPoliticaBov;
            }

            #region NUM_UNICO_CREDITO
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            String dthrInicioProc = toClienteProcBya.DthrInicioProc.ToString();
            Retorno<String> retConverter = rnRotinasGenericas.ConverterDtHrDateTimeToString(toClienteProcBya.DthrInicioProc);
            if (retConverter.OK)
            {
                dthrInicioProc = retConverter.Dados;
            }
            String numUnicoCredito = dthrInicioProc.Replace("-", String.Empty);
            numUnicoCredito = numUnicoCredito.Replace(".", String.Empty);
            numUnicoCredito = numUnicoCredito.Substring(0, 13) + sNumCliente;
            #endregion

            #region TIPO_CONCESSAO
            String tipoConcessao = "N";
            if (toClienteProcBya.TipoConcessao.Equals(TiposConcessao.Migracao))
            {
                tipoConcessao = "M";
            }
            if (toClienteProcBya.TipoConcessao.Equals(TiposConcessao.Recontratacao))
            {
                tipoConcessao = "R";
            }
            #endregion

            #region VALORES_DA_TELA
            String contratar = toMixProdutosPF.StringValidarValores;
            string[] oContratarLimites = contratar.Split('#');
            string[] oValores = oContratarLimites[0].Split('|');
            String indDeferimento = oValores[0];
            String tipoEnquadramento = oValores[1];
            Decimal limGlobalNegoc = Convert.ToDecimal(oValores[2]);
            Decimal limiteContratado = Convert.ToDecimal(oValores[3]);
            Decimal lgCtSolicitado = Convert.ToDecimal(oValores[4]);
            Decimal lgCtContratado = Convert.ToDecimal(oValores[5]);
            String indCliEspecial = oValores[6];
            #endregion

            #region SITUACAO_DEFERIMENTO
            String sitDeferimento = "V";
            if (toLimiteCalculado.LimiteGlobalCalc == 0 && toLimiteCalculado.LgCtCalc == 0 && toClienteProcBya.TipoConcessao.Equals(TiposConcessao.NovaConcessao))
            {
                indDeferimento = "S";
            }
            if ((limGlobalNegoc <= toLimiteCalculado.LimiteGlobalCalc) &&
                (lgCtSolicitado <= toLimiteCalculado.LgCtCalc ||
                "N".Equals(indDeferimento)))
            {
                if (toMixProdutosPF.CodAlcada == 0)
                {
                    if (limGlobalNegoc <= toLimiteCalculado.LimiteGlobalCalc && lgCtSolicitado <= toLimiteCalculado.LgCtCalc)
                    {
                        sitDeferimento = "S";
                    }
                }
                else
                {
                    sitDeferimento = "P";
                }
            }
            else if (!"N".Equals(indDeferimento))
            {
                sitDeferimento = "P";
            }
            #endregion

            #region PERCENTUAIS_LG
            if (limiteContratado > 0 && limGlobalNegoc > limiteContratado)
            {
                percVariacaoLG1 = limGlobalNegoc / limiteContratado;
                percVariacaoLG1 = (percVariacaoLG1 - 1) * 100;
            }
            if (lgCtContratado > 0 && lgCtSolicitado > lgCtContratado)
            {
                percVariacaoLG2 = lgCtSolicitado / lgCtContratado;
                percVariacaoLG2 = (percVariacaoLG2 - 1) * 100;
            }
            #endregion

            #endregion

            #region POPULAR_TO
            TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado();
            toLimiteNegociado.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
            toLimiteNegociado.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
            toLimiteNegociado.NcCliente = toMixProdutosPF.NcCliente.LerConteudoOuPadrao();
            toLimiteNegociado.TipoPessoa = toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao();
            toLimiteNegociado.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc;
            toLimiteNegociado.DthrCalculoLg = toLimiteCalculado.DthrCalculoLg;
            toLimiteNegociado.CodAlcada = Convert.ToInt16(toMixProdutosPF.CodAlcada);
            toLimiteNegociado.ClassificRisco = toClienteProcBya.ClassificRisco.LerConteudoOuPadrao();
            toLimiteNegociado.CodContaMae = toMixProdutosPF.CodContaMae.LerConteudoOuPadrao();
            toLimiteNegociado.IndCliEspecial = indCliEspecial;
            toLimiteNegociado.LimiteMinCalc = toLimiteCalculado.LimiteMinCalc;
            toLimiteNegociado.LimiteGlobalCalc = toLimiteCalculado.LimiteGlobalCalc;
            toLimiteNegociado.LimiteMaxCalc = toLimiteCalculado.LimiteMaxCalc;
            toLimiteNegociado.LimGlobalNegoc = limGlobalNegoc;
            toLimiteNegociado.IndPossuiStatus = "N";
            toLimiteNegociado.SitNegociacao = 1;
            toLimiteNegociado.SitDeferimento = sitDeferimento;
            toLimiteNegociado.CodOperador = toClienteProcBya.CodOperador;
            toLimiteNegociado.AgenciaOperador = toClienteProcBya.AgenciaOperador;
            toLimiteNegociado.CodContrato = 0;
            toLimiteNegociado.NumuniBluSeq = 0;
            toLimiteNegociado.NumUnicoCredito = numUnicoCredito;
            toLimiteNegociado.LimiteContratado = limiteContratado;
            toLimiteNegociado.LimiteDeferido = 0;
            toLimiteNegociado.LgRegistrado = 0;
            toLimiteNegociado.AgeContaCorr = toClienteProcBya.AgeContaCorr.LerConteudoOuPadrao();
            toLimiteNegociado.EspContaCorr = toClienteProcBya.EspContaCorr.LerConteudoOuPadrao();
            toLimiteNegociado.CtaContaCorr = toClienteProcBya.CtaContaCorr.LerConteudoOuPadrao();
            toLimiteNegociado.ClassifRiscoMix = toClienteProcBya.ClassifRiscoMix.LerConteudoOuPadrao();
            toLimiteNegociado.CodTpPerfilMix = toClienteProcBya.CodTpPerfilMix.LerConteudoOuPadrao();
            toLimiteNegociado.CodTpPerfil = toClienteProcBya.CodTpPerfil.LerConteudoOuPadrao();
            toLimiteNegociado.SiglaSistemaOrig = toClienteProcBya.SiglaSistemaOrig.LerConteudoOuPadrao();
            toLimiteNegociado.TipoConcessao = tipoConcessao;
            toLimiteNegociado.TipoEnquadramento = tipoEnquadramento;
            toLimiteNegociado.PercVariacaoLg = (percVariacaoLG1 + percVariacaoLG2) / 2;
            toLimiteNegociado.IdPropostaCalc = toMixProdutosPF.IdPropostaCalc;
            toLimiteNegociado.LgCtMinSugerido = toLimiteCalculado.LgCtMinCalc;
            toLimiteNegociado.LgCtSugerido = toLimiteCalculado.LgCtCalc;
            toLimiteNegociado.LgCtMaxSugerido = toLimiteCalculado.LgCtMaxCalc;
            toLimiteNegociado.LgCtSolicitado = lgCtSolicitado;
            toLimiteNegociado.LgCtContratado = lgCtContratado;
            toLimiteNegociado.LgCtRegistrado = 0;
            toLimiteNegociado.DtAssinatAdesao = Convert.ToDateTime("0001-01-01");
            toLimiteNegociado.DtDeferimento = Convert.ToDateTime("0001-01-01");
            toLimiteNegociado.DtUltImprAdesao = Convert.ToDateTime("0001-01-01");
            toLimiteNegociado.DtDistribuicao = DateTime.Today;
            toLimiteNegociado.IndCtrVoltaBya = "S";
            toLimiteNegociado.IndAssinaturaApp = "N";
            toLimiteNegociado.IndAssinatConjun = "N";
            if (codPoliticaBov > 0)
            {
                toLimiteNegociado.CodPoliticaBov = codPoliticaBov;
            }
            #endregion

            return toLimiteNegociado;
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toMixProdutosPF">Transfer Object da Assinatura Digital</param>
        /// <returns>TO Limite Negociado</returns>
        private List<TODivisaoLimNegoc> PopularTODivisaoLimNegoc(TOMixProdutosPF toMixProdutosPF)
        {
            List<TODivisaoLimNegoc> listaDivisao = new List<TODivisaoLimNegoc>();

            TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;

            #region VALORES_DA_TELA
            String contratar = toMixProdutosPF.StringValidarValores;
            string[] oContratarLimites = contratar.Split('#');
            string[] oDivisao = oContratarLimites[2].Split('|');
            Int32 totProdutos = oDivisao.Length - 1;

            for (int item = 0; item < totProdutos; item++)
            {
                string[] oValores = oDivisao[item].Split(';');
                String tipoProdCred = Convert.ToString(oValores[0]);
                Decimal limiteDivisaoLG = Math.Round(Convert.ToDecimal(oValores[1]), 2);
                Decimal percUtilizDiv = Math.Round(Convert.ToDecimal(oValores[2]), 2);
                Int16 codLG = Convert.ToInt16(oValores[3]);
                Decimal limiteContratado = Math.Round(Convert.ToDecimal(oValores[4]), 2);

                #region POPULAR_TO
                TODivisaoLimNegoc toDivisaoLimNegoc = new TODivisaoLimNegoc();
                toDivisaoLimNegoc.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                toDivisaoLimNegoc.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                toDivisaoLimNegoc.TipoPessoa = "F";
                toDivisaoLimNegoc.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc;
                toDivisaoLimNegoc.TipoProdCred = tipoProdCred;
                toDivisaoLimNegoc.LimiteDivisaoLg = limiteDivisaoLG;
                toDivisaoLimNegoc.PercUtilizDiv = percUtilizDiv;
                toDivisaoLimNegoc.CodContaMae = toClienteProcBya.CodContaMae.LerConteudoOuPadrao();
                toDivisaoLimNegoc.ClassificRisco = toClienteProcBya.ClassificRisco.LerConteudoOuPadrao();
                toDivisaoLimNegoc.LimiteDeferido = 0;
                toDivisaoLimNegoc.LimiteContratado = limiteContratado;
                toDivisaoLimNegoc.CodLg = codLG;
                #endregion

                listaDivisao.Add(toDivisaoLimNegoc);
            }
            #endregion

            return listaDivisao;
        }

        /// <summary>Retorno sucesso do serviço</summary>
        /// <param name="toMixProdutosPF">Transfer Object da Assinatura Digital</param>
        /// <returns>TO Limite Negociado</returns>
        private List<TOProdutoLimNegoc> PopularTOProdutoLimNegoc(TOMixProdutosPF toMixProdutosPF)
        {
            List<TOProdutoLimNegoc> listaProdutos = new List<TOProdutoLimNegoc>();
            TOClienteProcBya toClienteProcBya = toMixProdutosPF.ClienteProcBya;
            String indNaoCorrentista = toMixProdutosPF.IndNaoCorrentista;

            #region VALORES_DA_TELA
            String contratar = toMixProdutosPF.StringValidarValores;
            string[] oContratarLimites = contratar.Split('#');
            string[] oProdutos = oContratarLimites[1].Split('|');
            Int32 totProdutos = oProdutos.Length - 1;

            for (int item = 0; item < totProdutos; item++)
            {
                #region DADOS TELA
                string[] oValores = oProdutos[item].Split(';');
                String tipoProdCred = Convert.ToString(oValores[0]);
                Int16 codProdCred = Convert.ToInt16(oValores[1]);
                Decimal limiteProdCred = Convert.ToDecimal(oValores[2]);
                Decimal percUtilizDistr = Convert.ToDecimal(oValores[3]);
                Decimal taxaNegoc = Convert.ToDecimal(oValores[4]);
                Decimal percAmortNegoc = Convert.ToDecimal(oValores[5]);
                Int16 prazoNegoc = Convert.ToInt16(oValores[6]);
                String unidadeNegoc = Convert.ToString(oValores[7]);
                Decimal vlrNegociado = Convert.ToDecimal(oValores[8]);
                Decimal vlrContratado = Convert.ToDecimal(oValores[9]);
                Int16 codLG = Convert.ToInt16(oValores[10]);
                Decimal valorUtilizado = Convert.ToDecimal(oValores[11]);
                Decimal limiteContratado = vlrContratado;
                if (!"P".Equals(tipoProdCred))
                {
                    limiteContratado = Math.Round(vlrContratado * ((taxaNegoc / 100) + (percAmortNegoc / 100)), 2);
                }
                #endregion

                #region SIT_PRODUTO
                String sitProduto = "N";
                if ("S".Equals(indNaoCorrentista))
                {
                    if (3.Equals(codProdCred))
                    {
                        sitProduto = "P";
                    }
                }
                else
                {
                    if (vlrNegociado > 0)
                    {
                        sitProduto = "P";
                    }
                }
                #endregion

                #region POPULAR_TO
                TOProdutoLimNegoc toProdutoLimNegoc = new TOProdutoLimNegoc();
                toProdutoLimNegoc.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                toProdutoLimNegoc.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                toProdutoLimNegoc.TipoPessoa = "F";
                toProdutoLimNegoc.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc;
                toProdutoLimNegoc.TipoProdCred = tipoProdCred;
                toProdutoLimNegoc.CodProdCred = codProdCred;
                toProdutoLimNegoc.LimiteProdCred = limiteProdCred;
                toProdutoLimNegoc.PercUtilizDistr = percUtilizDistr;
                toProdutoLimNegoc.SitProduto = sitProduto;
                toProdutoLimNegoc.IndStatusBya = "S";
                toProdutoLimNegoc.LimiteDeferido = 0;
                toProdutoLimNegoc.LimiteContratado = limiteContratado;
                toProdutoLimNegoc.TaxaNegoc = taxaNegoc;
                toProdutoLimNegoc.PercAmortNegoc = percAmortNegoc;
                toProdutoLimNegoc.PrazoNegoc = prazoNegoc;
                toProdutoLimNegoc.UnidadeNegoc = unidadeNegoc;
                toProdutoLimNegoc.VlrNegociado = vlrNegociado;
                toProdutoLimNegoc.VlrDeferido = 0;
                toProdutoLimNegoc.VlrContratado = vlrContratado;
                toProdutoLimNegoc.CodLg = codLG;
                toProdutoLimNegoc.VlrUtilizado = valorUtilizado;
                toProdutoLimNegoc.VlrRegistrado = 0;
                #endregion

                listaProdutos.Add(toProdutoLimNegoc);
            }
            #endregion

            return listaProdutos;
        }
        #endregion
    }
}