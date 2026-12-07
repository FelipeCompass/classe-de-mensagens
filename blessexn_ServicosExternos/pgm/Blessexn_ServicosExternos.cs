/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/trunk/blessexn_ServicosExternos/pgm/Blessexn_ServicosExternos.cs $
* Revisao        - $Revision: 15841 $
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blescpxn;
using Bergs.Ble.Blesexxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blesmpxn;
using Bergs.Ble.Blesmsxn;
using Bergs.Ble.Blesovxn;
using Bergs.Ble.Blespexn;
using Bergs.Ble.Blesrgxn;
using Bergs.Ble.Blesrmxn;
using Bergs.Ble.Blesyaxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using Bergs.Pwx.Pwxoiexn.Comunicacao;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.ProcessoBpm;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bergs.Ble.Blessexn
{
    /// <summary>Componente para obter serviços externos BLE</summary>
    public class ServicosExternos : AplicacaoRegraNegocio
    {
        String sXmlDados = String.Empty;
        String sPontoPrograma = String.Empty;
        String sLogHTT = String.Empty;
        String sVersao = "UAS2428P-21/10/2025";
        String sGravaLogHTT = "NAO";

        string[] pontoChamada;
        String sNumCliente = String.Empty;
        String sNcCliente = String.Empty;
        String sCodCliente = "12345678900";

        #region METODOS PUBLICOS
        /// <summary>Prepara a concessao Mix PF para o Termo Unico do BCG.</summary>
        /// <param name="concessao">Dados do cliente e da concessao Mix PF.</param>
        /// <returns>Dados da concessao com a proposta e o processo BYA vinculados.</returns>
        public virtual Retorno<TOMixProdutosPF> PrepararConcessaoTermoUnico(TOMixProdutosPF concessao)
        {
            try
            {
                if (concessao == null)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("MIX_PRODUTOS_PF"));
                }
                if (!concessao.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!concessao.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!concessao.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NC_CLIENTE"));
                }
                if (!concessao.TipoPessoa.FoiSetado ||
                    concessao.TipoPessoa.LerConteudoOuPadrao() != TiposPessoa.Fisica)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("TIPO_PESSOA_FISICA"));
                }

                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                TOClienteProcBya filtroProcesso = new TOClienteProcBya
                {
                    NumCliente = concessao.NumCliente.LerConteudoOuPadrao(),
                    Num2Cliente = concessao.Num2Cliente.LerConteudoOuPadrao(),
                    NcCliente = concessao.NcCliente.LerConteudoOuPadrao(),
                    TipoPessoa = TiposPessoa.Fisica
                };
                Retorno<TOClienteProcBya> processo = rnComunicacao.ByaClienteProcessoObterUltAtual(filtroProcesso);
                if (!processo.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(processo.Mensagem);
                }
                if (processo.Dados == null || !processo.Dados.DthrInicioProc.FoiSetado ||
                    processo.Dados.DthrInicioProc.LerConteudoOuPadrao() == DateTime.MinValue)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(
                        new MensagensBLE(MensagensBLE.IdsRN.RetornarFalhaMensagem,
                            new[] { "Processo BYA sem data de inicio para preparar o Termo Unico." }));
                }

                TOLimiteNegociado filtroProposta = new TOLimiteNegociado
                {
                    NumCliente = concessao.NumCliente.LerConteudoOuPadrao(),
                    Num2Cliente = concessao.Num2Cliente.LerConteudoOuPadrao(),
                    TipoPessoa = concessao.TipoPessoa.LerConteudoOuPadrao(),
                    DthrNegociacaoLg = processo.Dados.DthrInicioProc.LerConteudoOuPadrao()
                };
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                Retorno<TOLimiteNegociado> proposta = rnLimiteNegociado.Obter(filtroProposta);
                if (!proposta.OK)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(proposta.Mensagem);
                }
                if (proposta.Dados == null)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(
                        new MensagensBLE(MensagensBLE.IdsRN.RetornarFalhaMensagem,
                            new[] { "Proposta do processo BYA nao localizada para preparar o Termo Unico." }));
                }

                concessao.ClienteProcBya = processo.Dados;
                concessao.LimiteNegociado = proposta.Dados;
                concessao.StringBJP = String.Empty;
                return this.Infra.RetornarSucesso(concessao, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Obtem os parametros do Termo Unico para uma proposta Mix PF.</summary>
        /// <param name="entrada">Identificacao do cliente e do processo recebida do BCG.</param>
        /// <returns>Modelo e parametros do documento ou falha da consulta.</returns>
        public virtual Retorno<TODocumentoTermoUnicoRetorno> ObterParametrosDocumentacao(
            TODocumentoTermoUnico entrada)
        {
            try
            {
                if (entrada == null)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(
                        new CampoObrigatorioMensagem("DOCUMENTO_TERMO_UNICO"));
                }

                String cpf;
                String erroEntrada = ValidarIdentificacaoTermoUnico(
                    entrada.CodCliente.LerConteudoOuPadrao(), entrada.TipoPessoa.LerConteudoOuPadrao(), out cpf);
                if (erroEntrada != null)
                {
                    return this.FalhaParametrosTermoUnico(erroEntrada);
                }

                Comunicacao rnComunicacao = this.Infra.InstanciarRN<Comunicacao>();
                Retorno<TOClienteProcBya> processo =
                    rnComunicacao.ByaClienteProcessoObterUltAtual(this.PopularTOClienteProcBya(cpf));
                if (!processo.OK)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(processo.Mensagem);
                }

                if (processo.Dados == null || !processo.Dados.DthrInicioProc.FoiSetado ||
                    processo.Dados.DthrInicioProc.LerConteudoOuPadrao() == DateTime.MinValue)
                {
                    return this.FalhaParametrosTermoUnico("Processo BYA sem data de inicio.");
                }

                TOLimiteNegociado chave = CriarChavePropostaTermoUnico(processo.Dados);
                LimiteNegociado rnLimite = this.Infra.InstanciarRN<LimiteNegociado>();
                Retorno<TOLimiteNegociado> proposta = rnLimite.Obter(chave);
                if (!proposta.OK)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(proposta.Mensagem);
                }

                if (proposta.Dados == null)
                {
                    return this.FalhaParametrosTermoUnico("Proposta do processo BYA nao localizada.");
                }

                TOProdutoLimNegoc filtro = new TOProdutoLimNegoc
                {
                    NumCliente = chave.NumCliente,
                    Num2Cliente = chave.Num2Cliente,
                    TipoPessoa = "F",
                    DthrNegociacaoLg = chave.DthrNegociacaoLg
                };
                Blesplxn.ProdutoLimNegoc rnProdutos = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                Retorno<List<TOProdutoLimNegoc>> produtos = rnProdutos.ListarProdutos(filtro, null);
                if (!produtos.OK)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(produtos.Mensagem);
                }

                if (produtos.Dados == null || produtos.Dados.Count == 0)
                {
                    return this.FalhaParametrosTermoUnico("Proposta sem produtos para o Termo Unico.");
                }

                TermoUnico rnTermo = this.Infra.InstanciarRN<TermoUnico>();
                Retorno<List<TODocumentoTermoUnicoRetornoParametro>> parametros =
                    rnTermo.BcgParametrosTermoUnico(proposta.Dados, produtos.Dados);
                if (!parametros.OK)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(parametros.Mensagem);
                }

                TODocumentoTermoUnicoRetorno documento = CriarRetornoTermoUnico(entrada, parametros.Dados);
                return this.Infra.RetornarSucesso(documento, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TODocumentoTermoUnicoRetorno>(ex);
            }
        }

        /// <summary>Valida a identificacao PF usada na consulta ao BYA.</summary>
        /// <remarks>
        /// O onboarding envia o cod_cliente com 14 digitos (CPF com zeros a esquerda), pois trata PF e PJ nos
        /// mesmos componentes. O CPF com 11 digitos tambem e aceito.
        /// </remarks>
        /// <param name="codCliente">Codigo do cliente recebido do BCG.</param>
        /// <param name="tipoPessoa">Codigo do tipo de pessoa recebido do BCG.</param>
        /// <param name="cpf">CPF com 11 digitos usado na consulta ao BYA.</param>
        /// <returns>Motivo da falha ou nulo quando a identificacao e valida.</returns>
        protected static String ValidarIdentificacaoTermoUnico(String codCliente, String tipoPessoa, out String cpf)
        {
            const String MENSAGEM_CPF_INVALIDO = "Informe o cod_cliente com 14 digitos (CPF com zeros a esquerda).";
            cpf = String.Empty;
            String codigo = (codCliente ?? String.Empty).Trim();
            if (codigo.Length != 11 && codigo.Length != 14)
            {
                return MENSAGEM_CPF_INVALIDO;
            }
            if (codigo.Trim("0123456789".ToCharArray()).Length != 0)
            {
                return MENSAGEM_CPF_INVALIDO;
            }
            if (codigo.Length == 14 && !codigo.StartsWith("000", StringComparison.Ordinal))
            {
                return MENSAGEM_CPF_INVALIDO;
            }
            cpf = codigo.Substring(codigo.Length - 11);

            if (!String.Equals(tipoPessoa, "F", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(tipoPessoa, "PF", StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(tipoPessoa, "Fisica", StringComparison.OrdinalIgnoreCase))
            {
                return "Consulta de Termo Unico disponivel para pessoa fisica.";
            }

            return null;
        }

        /// <summary>Monta a chave da proposta a partir do processo retornado pelo BYA.</summary>
        /// <param name="processo">Processo BYA com a data de inicio preenchida.</param>
        /// <returns>Filtro para a proposta do processo.</returns>
        protected static TOLimiteNegociado CriarChavePropostaTermoUnico(TOClienteProcBya processo)
        {
            return new TOLimiteNegociado
            {
                NumCliente = processo.NumCliente.LerConteudoOuPadrao(),
                Num2Cliente = processo.Num2Cliente.LerConteudoOuPadrao(),
                TipoPessoa = processo.TipoPessoa.LerConteudoOuPadrao(),
                DthrNegociacaoLg = processo.DthrInicioProc.LerConteudoOuPadrao()
            };
        }

        /// <summary>Monta o retorno da consulta de parametros do Termo Unico Mix PF.</summary>
        /// <param name="entrada">Dados do processo recebidos do BCG.</param>
        /// <param name="parametros">Parametros calculados para a proposta.</param>
        /// <returns>Documento de retorno com identificacao e parametros.</returns>
        protected static TODocumentoTermoUnicoRetorno CriarRetornoTermoUnico(
            TODocumentoTermoUnico entrada, List<TODocumentoTermoUnicoRetornoParametro> parametros)
        {
            return new TODocumentoTermoUnicoRetorno
            {
                IdProcessoExecucao = entrada.IdProcessoExecucao,
                CssId = entrada.CssId,
                DthrInicioProcesso = entrada.DthrInicioProcesso,
                DthrGeracao = entrada.DthrGeracao,
                CodAgencia = entrada.CodAgencia,
                CodEspecie = entrada.CodEspecie,
                CodConta = entrada.CodConta,
                TipoPessoa = entrada.TipoPessoa,
                CodCliente = entrada.CodCliente,
                SistemaOrigem = "BLE",
                ModeloDocumento = "CRCEMIXPF",
                DescrDocumento = "Termo Unico Mix PF",
                ListaParametrosDocumento = parametros
            };
        }

        /// <summary>Monta uma falha funcional da consulta dos parametros do termo.</summary>
        /// <param name="mensagem">Motivo da falha.</param>
        /// <returns>Retorno de falha para o BCG.</returns>
        private Retorno<TODocumentoTermoUnicoRetorno> FalhaParametrosTermoUnico(String mensagem)
        {
            return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(
                new MensagensBLE(MensagensBLE.IdsRN.RetornarFalhaMensagem, new[] { mensagem }));
        }

        /// <summary>Grava o identificador do Termo Unico assinado para permitir a reimpressao no BLE.</summary>
        /// <param name="entrada">Identificacao do cliente e do processo com o UID_BJT do documento assinado.</param>
        /// <returns>Identificacao do documento confirmado ou falha da gravacao.</returns>
        public virtual Retorno<TODocumentoTermoUnicoRetorno> ConfirmarAssinaturaTermoUnico(
            TODocumentoTermoUnicoAssinatura entrada)
        {
            const String CHAVE_LOG = "Blessexn_Confirmar_Assinatura_Termo_Unico";
            const String ROTINA_LOG = "ConfirmarAssinaturaTermoUnico";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (entrada == null)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(
                        new CampoObrigatorioMensagem("DOCUMENTO_TERMO_UNICO_ASSINATURA"));
                }
                String uidBjt = FormatarIdentificadorTermoUnico(entrada.UidBjt.LerConteudoOuPadrao());
                if (uidBjt.Length == 0)
                {
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(new CampoObrigatorioMensagem("UID_BJT"));
                }

                String cpf;
                String erroEntrada = ValidarIdentificacaoTermoUnico(
                    entrada.CodCliente.LerConteudoOuPadrao(), entrada.TipoPessoa.LerConteudoOuPadrao(), out cpf);
                if (erroEntrada != null)
                {
                    return this.FalhaParametrosTermoUnico(erroEntrada);
                }
                #endregion

                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Inicio", "00");
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "COD_CLIENTE=" + cpf, "01");
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "UID_BJT=" + uidBjt, "02");
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                    "ID_PROC_EXECUCAO=" + entrada.IdProcessoExecucao.LerConteudoOuPadrao(), "03");
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "CSS_ID=" + entrada.CssId.LerConteudoOuPadrao(), "04");

                #region BYA - ULTIMO PROCESSO DO CLIENTE
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Retorno<TOClienteProcBya> processo =
                    rnComunicacao.ByaClienteProcessoObterUltAtual(this.PopularTOClienteProcBya(cpf));
                if (!processo.OK)
                {
                    rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                        "Falha Blesexxn.ByaClienteProcessoObterUltAtual=" + processo.Mensagem.ParaOperador, "10");
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(processo.Mensagem);
                }
                if (processo.Dados == null || !processo.Dados.DthrInicioProc.FoiSetado ||
                    processo.Dados.DthrInicioProc.LerConteudoOuPadrao() == DateTime.MinValue)
                {
                    return this.FalhaParametrosTermoUnico("Processo BYA sem data de inicio.");
                }
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                TOLimiteNegociado chave = CriarChavePropostaTermoUnico(processo.Dados);
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                    "DTHR_NEGOCIACAO_LG=" + chave.DthrNegociacaoLg.LerConteudoOuPadrao(), "20");
                LimiteNegociado rnLimite = this.Infra.InstanciarRN<LimiteNegociado>();
                Retorno<TOLimiteNegociado> proposta = rnLimite.Obter(chave);
                if (!proposta.OK)
                {
                    rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                        "Falha Bleslnxn.Obter=" + proposta.Mensagem.ParaOperador, "30");
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(proposta.Mensagem);
                }
                if (proposta.Dados == null)
                {
                    return this.FalhaParametrosTermoUnico("Proposta do processo BYA nao localizada.");
                }
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                    "ID_CONTRATO_BCG_ANTERIOR=" + proposta.Dados.IdContratoBcg.LerConteudoOuPadrao(), "40");
                #endregion

                #region BLE.LIMITE_NEGOCIADO - ALTERAR
                TOLimiteNegociado toAlterar = proposta.Dados;
                AtribuirIdentificadorTermoUnico(toAlterar, uidBjt);
                Retorno<Int32> alteracao = rnLimite.Alterar(toAlterar);
                if (!alteracao.OK)
                {
                    rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                        "Falha Bleslnxn.Alterar=" + alteracao.Mensagem.ParaOperador, "50");
                    return this.Infra.RetornarFalha<TODocumentoTermoUnicoRetorno>(alteracao.Mensagem);
                }
                #endregion

                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Fim", "60");
                TODocumentoTermoUnicoRetorno documento =
                    CriarRetornoTermoUnico(entrada, new List<TODocumentoTermoUnicoRetornoParametro>());
                return this.Infra.RetornarSucesso(documento, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                    "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", String.Empty);
                return this.Infra.TratarExcecao<TODocumentoTermoUnicoRetorno>(ex);
            }
        }

        /// <summary>Normaliza o UID_BJT recebido do BCG para o texto gravado na proposta.</summary>
        /// <remarks>O UID do ECM pode ser numerico (documentos novos) ou alfanumerico de 36 posicoes (legados).</remarks>
        /// <param name="uidBjt">Identificador do documento no BJT.</param>
        /// <returns>Identificador sem espacos para a coluna ID_CONTRATO_BCG, ou vazio quando nao informado.</returns>
        protected static String FormatarIdentificadorTermoUnico(String uidBjt)
        {
            return (uidBjt ?? String.Empty).Trim();
        }

        /// <summary>Grava o UID_BJT do documento assinado na coluna usada pela reimpressao do Termo Unico.</summary>
        /// <param name="proposta">Proposta que sera alterada.</param>
        /// <param name="uidBjt">Identificador do documento no BJT.</param>
        protected static void AtribuirIdentificadorTermoUnico(TOLimiteNegociado proposta, String uidBjt)
        {
            proposta.IdContratoBcg = uidBjt;
        }

        /// <summary>Rotina para calcular Perfil/Risco</summary>
        /// <param name="toCalculoPerfilRisco">Transfer Objetc com os dados da chamada</param>
        /// <returns>Retorna dados calculados do BRM</returns>
        public virtual Retorno<TOCalculoPerfilRisco> CalculoPerfilRisco(TOCalculoPerfilRisco toCalculoPerfilRisco)
        {
            String sChaveLog = "Blessexn_Calculo_Perfil_Risco";
            String sNomeRotina = "CalculoPerfilRisco";
            String sVersao = "CRE2344P-28/12/2023";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                sPontoPrograma = "00";

                #region CAMPOS OBRIGATORIOS
                if (!toCalculoPerfilRisco.CpfCnpjCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(new CampoObrigatorioMensagem("CPF_CNPJ_CLIENTE"));
                }
                if (!toCalculoPerfilRisco.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toCalculoPerfilRisco.CodCanal.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(new CampoObrigatorioMensagem("COD_CANAL"));
                }
                if (!toCalculoPerfilRisco.CodContaBib.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(new CampoObrigatorioMensagem("COD_CONTA_BIB"));
                }
                if (!toCalculoPerfilRisco.IndAtualizaBov.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(new CampoObrigatorioMensagem("IND_ATUALIZA_BOV"));
                }
                toCalculoPerfilRisco.IndCalcularRisco = SimNao.Nao;
                #endregion

                #region VARIAVEIS AUXILIARES
                Boolean bLogTabela = true;
                if (toCalculoPerfilRisco.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toCalculoPerfilRisco.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                    bLogTabela = false;
                }
                sPontoPrograma = "05";
                sNumCliente = toCalculoPerfilRisco.CpfCnpjCliente.ToString().PadLeft(14, '0').Substring(3, 9);
                sNcCliente = toCalculoPerfilRisco.CpfCnpjCliente.ToString().PadLeft(14, '0').Substring(12, 2);
                sCodCliente = sNumCliente + sNcCliente;
                ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<ParametrosExt>();
                Retorno<TOParametrosExt> retParametrosObter = null;
                Boolean bChamadaBov = true;
                TOCalculoPerfilRisco toRetorno = new TOCalculoPerfilRisco();
                String codRet = "00";
                String msgRet = String.Empty;
                Decimal codPoliticaBov = 0;
                sPontoPrograma = "10";
                sXmlDados = Conversor.Serializar<TOCalculoPerfilRisco>(toCalculoPerfilRisco);
                #endregion

                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GRAVA_LOG_HTT='" + sGravaLogHTT + "'. Inicio=" + sXmlDados, sPontoPrograma);
                TOParametrosExt toParametros = new TOParametrosExt();
                toParametros.Sistema = "BRM";
                toParametros.SeqSistema = 1;
                toParametros.Programa = "Brmsxuxn_RiscoLimitePFWebService";
                toParametros.Metodo = "ConcessaoComercial";
                sXmlDados = Conversor.Serializar<TOParametrosExt>(toParametros);
                sPontoPrograma = "30";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blespexn.Obter(BRM)=" + sXmlDados, sPontoPrograma);
                retParametrosObter = rnParametrosExt.Obter(toParametros);
                if (!retParametrosObter.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blespexn.Obter=" + retParametrosObter.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retParametrosObter.Mensagem);
                }
                if (bLogTabela)
                {
                    sGravaLogHTT = retParametrosObter.Dados.GravaLogHtt;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sXmlDados = Conversor.Serializar<TOParametrosExt>(retParametrosObter.Dados);
                sPontoPrograma = "40";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blespexn.Obter=" + sXmlDados, sPontoPrograma);
                if ("A".Equals(retParametrosObter.Dados.IndStatus))
                {
                    bChamadaBov = false;
                    sPontoPrograma = "50";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BRM: inicio", sPontoPrograma);
                    ComunicaBrm rnComunicaBrm = this.Infra.InstanciarRN<ComunicaBrm>();
                    TOBrmCalcRiscoCliente toBrmCalcRiscoCliente = PopularTOChamadaBrm(sCodCliente, sGravaLogHTT);
                    sXmlDados = Conversor.Serializar<TOBrmCalcRiscoCliente>(toBrmCalcRiscoCliente);
                    sPontoPrograma = "60";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesrmxn.CalculoPerfilRisco=" + sXmlDados, sPontoPrograma);
                    Retorno<TOBrmCalcRiscoCliente> retCalculoBrm = rnComunicaBrm.CalculoPerfilRisco(toBrmCalcRiscoCliente);
                    if (!retCalculoBrm.OK)
                    {
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesrmxn.CalculoPerfilRisco=" + retCalculoBrm.Mensagem.ParaUsuario, sPontoPrograma);
                        return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retCalculoBrm.Mensagem);
                    }
                    TOBrmCalcRiscoCliente toRetornoBrm = retCalculoBrm.Dados;
                    sXmlDados = Conversor.Serializar<TOBrmCalcRiscoCliente>(toRetornoBrm);
                    sPontoPrograma = "70";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesrmxn.CalculoPerfilRisco=" + sXmlDados, sPontoPrograma);
                    codRet = toRetornoBrm.CodRet;
                    DateTime dtHrGeracaoBrm = DateTime.Today;
                    sPontoPrograma = "80";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada da rotina Blesrgxn.ConverterDtHrStringToDateTime=" + toRetornoBrm.Data_Hora_Geracao, sPontoPrograma);
                    Retorno<DateTime> retConversaoToDate = rnGenericas.ConverterDtHrStringToDateTime(toRetornoBrm.Data_Hora_Geracao);
                    if (retConversaoToDate.OK)
                    {
                        sPontoPrograma = "90";
                        dtHrGeracaoBrm = retConversaoToDate.Dados;
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno da rotina Blesrgxn.ConverterDtHrStringToDateTime=" + dtHrGeracaoBrm, sPontoPrograma);
                    }
                    toRetornoBrm.DtHrGeracaoBrm = dtHrGeracaoBrm;
                    toRetorno = PopularTORetornoBrm(toRetornoBrm);
                    sPontoPrograma = "100";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BRM: fim", sPontoPrograma);
                }
                sPontoPrograma = "110";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "ChamadaBov='" + bChamadaBov + "'", sPontoPrograma);
                if (bChamadaBov)
                {
                    TOParametrosExt toParametrosExt = new TOParametrosExt();
                    toParametrosExt.Sistema = "BOV";
                    toParametrosExt.SeqSistema = 1;
                    toParametrosExt.Programa = "Bovspoxn_PoliticaExternaWebService";
                    toParametrosExt.Metodo = "SelecionarRiscoValidarPolitica";
                    sXmlDados = Conversor.Serializar<TOParametrosExt>(toParametrosExt);
                    sPontoPrograma = "120";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blespexn.Obter=" + sXmlDados, sPontoPrograma);
                    retParametrosObter = rnParametrosExt.Obter(toParametrosExt);
                    if (!retParametrosObter.OK)
                    {
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blespexn.Obter=" + retParametrosObter.Mensagem.ParaUsuario, sPontoPrograma);
                        return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retParametrosObter.Mensagem);
                    }
                    if (bLogTabela)
                    {
                        sGravaLogHTT = retParametrosObter.Dados.GravaLogHtt;
                    }
                    if (sGravaLogHTT == "SIM")
                    {
                        sLogHTT = "«";
                    }
                    sXmlDados = Conversor.Serializar<TOParametrosExt>(retParametrosObter.Dados);
                    sPontoPrograma = "130";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blespexn.Obter=" + sXmlDados, sPontoPrograma);
                    if ("A".Equals(retParametrosObter.Dados.IndStatus))
                    {
                        sPontoPrograma = "140";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: inicio", sPontoPrograma);
                        ComunicaBov rnComunicaBov = this.Infra.InstanciarRN<ComunicaBov>();
                        TOBovProposta toBovProposta = PopularTOChamadaBov(sCodCliente, sGravaLogHTT);
                        sXmlDados = Conversor.Serializar<TOBovProposta>(toBovProposta);
                        sPontoPrograma = "150";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: Chamada Blesovxn.CalculoPerfilRisco=" + sXmlDados, sPontoPrograma);
                        Retorno<TOBovProposta> retCalculoBov = rnComunicaBov.CalculoPerfilRisco(toBovProposta);
                        if (!retCalculoBov.OK)
                        {
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: Falha Blesovxn.CalculoPerfilRisco=" + retCalculoBov.Mensagem.ParaUsuario + ", CodRet='" + retCalculoBov.Mensagem.Identificador + "'", sPontoPrograma);
                            return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retCalculoBov.Mensagem);
                        }
                        TOBovProposta toRetornoBov = retCalculoBov.Dados;
                        sXmlDados = Conversor.Serializar<TOBovProposta>(toRetornoBov);
                        String codRetorno = toRetornoBov.CodRetorno;
                        sPontoPrograma = "160";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                            "Chamada_BOV: Retorno Blesovxn.CalculoPerfilRisco: codRetorno='" + codRetorno + "', dados=" + sXmlDados, sPontoPrograma);
                        if (codRetorno != String.Empty)
                        {
                            String perfil = toRetornoBov.CodPerfil.ToString();
                            String risco = toRetornoBov.CodRisco.ToString();
                            string[] dadosCliente = { sCodCliente, perfil, risco };
                            Retorno<Boolean> retBovMensagem = this.BovRetornoMensagem(
                                sGravaLogHTT, dadosCliente, Convert.ToInt32(codRetorno), toRetornoBov);
                            if (!retBovMensagem.OK)
                            {
                                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                    "Chamada_BOV: Falha Blesovxn.CalculoPerfilRisco=" + retBovMensagem.Mensagem.ParaUsuario + ", CodRet='" + retBovMensagem.Mensagem.Identificador + "'", sPontoPrograma);
                                return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retBovMensagem.Mensagem);
                            }
                        }

                        toRetorno = PopularTORetornoBov(toRetornoBov);
                        sPontoPrograma = "170";
                        codPoliticaBov = toRetornoBov.Politica.LerConteudoOuPadrao().CodPolitica;
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: fim", sPontoPrograma);
                    }
                }
                DateTime dDataHoraBrm = toRetorno.DataHoraBrm;
                String sDataHoraBrm = Convert.ToString(dDataHoraBrm);
                sPontoPrograma = "180";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Chamada da rotina Blesrgxn.ConverterDtHrDateTimeToString=" + sDataHoraBrm, sPontoPrograma);
                Retorno<String> retConversaoToString = rnGenericas.ConverterDtHrDateTimeToString(dDataHoraBrm);
                if (retConversaoToString.OK)
                {
                    sPontoPrograma = "190";
                    sDataHoraBrm = retConversaoToString.Dados;
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Retorno da rotina Blesrgxn.ConverterDtHrDateTimeToString=" + sDataHoraBrm, sPontoPrograma);
                }
                toRetorno.DataHoraGeracao = sDataHoraBrm;
                toRetorno.CodRet = codRet;
                toRetorno.Mensagem = msgRet;
                sXmlDados = Conversor.Serializar<TOCalculoPerfilRisco>(toRetorno);
                sPontoPrograma = "200";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Chamada Blessexn.BovAtualizaCodPoliticaCliProc: CodCliente='" +
                    sCodCliente + "', codPolitica='" + codPoliticaBov + "'", sPontoPrograma);
                Retorno<Int16> retAtualizaClienteProcesso = BovAtualizaCodPoliticaCliProc(sGravaLogHTT, sCodCliente, codPoliticaBov);
                if (!retAtualizaClienteProcesso.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Falha Blessexn.BovAtualizaCodPoliticaCliProc=" + retAtualizaClienteProcesso.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<TOCalculoPerfilRisco>(retAtualizaClienteProcesso.Mensagem);
                }
                sPontoPrograma = "210";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blessexn.BovAtualizaCodPoliticaCliProc", sPontoPrograma);

                sPontoPrograma = "220";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim=" + sXmlDados, sPontoPrograma);
                return this.Infra.RetornarSucesso<TOCalculoPerfilRisco>(toRetorno, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog,
                    String.Concat("InnerException='", ex.InnerException, "', StackTrace='", ex.StackTrace, "'"));
                return this.Infra.TratarExcecao<TOCalculoPerfilRisco>(ex);
            }
        }

        /// <summary>Rotina para retornar lista de Histórico de Concessões do cliente</summary>
        /// <param name="toLimiteNegociado">Transfer Objetc com os dados da chamada</param>
        /// <returns>Retorna dados calculados do BRM</returns>
        public virtual Retorno<List<TOLimiteNegociado>> HistoricoConcessoes(TOLimiteNegociado toLimiteNegociado)
        {
            String sChaveLog = "Blessexn_Historico_Concessoes";
            String sNomeRotina = "HistoricoConcessoes";
            String sVersao = "UEIC2060P-11/12/2025";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.CodCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOLimiteNegociado>>(new CampoObrigatorioMensagem("CPF_CLIENTE"));
                }
                #endregion

                sPontoPrograma = "00";

                #region VARIAVEIS AUXILIARES
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                }
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                sPontoPrograma = "05";
                sNumCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(11, '0').Substring(0, 9);
                sNcCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(11, '0').Substring(9, 2);
                sCodCliente = sNumCliente + sNcCliente;
                sPontoPrograma = "10";
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                List<TOLimiteNegociado> lstRetorno = new List<TOLimiteNegociado>();
                #endregion

                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GRAVA_LOG_HTT='" + sGravaLogHTT + "'. Inicio=" + sXmlDados, sPontoPrograma);

                #region BLE.LIMITE_NEGOCIADO - LISTAR
                toLimiteNegociado.NumCliente = Convert.ToInt32(sNumCliente);
                toLimiteNegociado.NcCliente = Convert.ToInt16(sNcCliente);
                toLimiteNegociado.TipoPessoa = TiposPessoa.Fisica;
                Bleslnxn.LimiteNegociado rnLimNegoc = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                sPontoPrograma = "30";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Listar=" + sXmlDados, sPontoPrograma);
                Retorno<List<TOLimiteNegociado>> retListarLimNegoc = rnLimNegoc.Listar(toLimiteNegociado, null);
                if (!retListarLimNegoc.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleslnxn.Listar=" + retListarLimNegoc.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<List<TOLimiteNegociado>>(retListarLimNegoc.Mensagem);
                }
                sPontoPrograma = "40";
                List<TOLimiteNegociado> lstLimNegoc = retListarLimNegoc.Dados;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleshcxn.Listar=" + lstLimNegoc.Count, sPontoPrograma);
                foreach (TOLimiteNegociado toRetLimNegoc in lstLimNegoc)
                {
                    sPontoPrograma = "50";
                    sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toRetLimNegoc);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Dados_Concessao=" + sXmlDados, sPontoPrograma);

                    if (toRetLimNegoc.SitNegociacao == 2 ||
                        toRetLimNegoc.SitNegociacao == 6)
                    {
                        String dataEncerramento = String.Empty;
                        TOLimiteNegociado toRetorno = new TOLimiteNegociado();
                        toRetorno.DataConcessao = toRetLimNegoc.DthrNegociacaoLg.ToString().Substring(0, 10);
                        toRetorno.CodTpPerfil = toRetLimNegoc.CodTpPerfil;
                        toRetorno.ClassificRisco = toRetLimNegoc.ClassificRisco;
                        if (toRetLimNegoc.DtEncerramento.FoiSetado)
                        {
                            if (toRetLimNegoc.DtEncerramento.ToString() != String.Empty &&
                                toRetLimNegoc.DtEncerramento.ToString() != "0001-01-01")
                            {
                                dataEncerramento = toRetLimNegoc.DtEncerramento.ToString();
                            }
                        }
                        toRetorno.DtEncerramentoString = dataEncerramento;
                        lstRetorno.Add(toRetorno);
                    }
                }
                #endregion

                #region BLE.HIST_CONCESSAO - LISTAR
                Bleshcxn.HistConcessao rnHistConcessao = this.Infra.InstanciarRN<Bleshcxn.HistConcessao>();
                TOHistConcessao toHistConcessao = new TOHistConcessao();
                toHistConcessao.NumCliente = toLimiteNegociado.NumCliente;
                toHistConcessao.Num2Cliente = toLimiteNegociado.Num2Cliente;
                toHistConcessao.TipoPessoa = TiposPessoa.Fisica;

                sPontoPrograma = "60";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleshcxn.Listar=" + sXmlDados, sPontoPrograma);
                Retorno<List<TOHistConcessao>> retListarHistConc = rnHistConcessao.Listar(toHistConcessao, null);
                if (!retListarHistConc.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleshcxn.Listar=" + retListarHistConc.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<List<TOLimiteNegociado>>(retListarHistConc.Mensagem);
                }
                sPontoPrograma = "70";
                List<TOHistConcessao> lstHistConc = retListarHistConc.Dados;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleshcxn.Listar=" + lstHistConc.Count, sPontoPrograma);
                foreach (TOHistConcessao toRetHistConc in lstHistConc)
                {
                    sPontoPrograma = "80";
                    sXmlDados = Conversor.Serializar<TOHistConcessao>(toRetHistConc);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Dados_Historico=" + sXmlDados, sPontoPrograma);

                    if (toRetHistConc.SitProposta != "I" &&
                        toRetHistConc.SitProposta != "X")
                    {
                        String dataEncerramento = String.Empty;
                        TOLimiteNegociado toRetorno = new TOLimiteNegociado();
                        toRetorno.DataConcessao = toRetHistConc.DthrSolicitacao.ToString().Substring(0, 10);
                        toRetorno.CodTpPerfil = toRetHistConc.CodPerfilBrm;
                        toRetorno.ClassificRisco = toRetHistConc.ClassifRiscoBrm;
                        if (toRetHistConc.DtEncerramento.FoiSetado)
                        {
                            if (toRetHistConc.DtEncerramento.ToString() != String.Empty &&
                                toRetHistConc.DtEncerramento.ToString() != "0001-01-01")
                            {
                                dataEncerramento = toRetHistConc.DtEncerramento.ToString();
                            }
                        }
                        toRetorno.DtEncerramentoString = dataEncerramento;
                        lstRetorno.Add(toRetorno);
                    }
                }
                #endregion

                sPontoPrograma = "90";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim. Total_Retorno='" + lstRetorno.Count + "'", sPontoPrograma);
                return this.Infra.RetornarSucesso<List<TOLimiteNegociado>>(lstRetorno, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog,
                    String.Concat("InnerException='", ex.InnerException, "', StackTrace='", ex.StackTrace, "'"));
                return this.Infra.TratarExcecao<List<TOLimiteNegociado>>(ex);
            }
        }

        /// <summary>Rotina para registrar redução de limites comunicados via BVK</summary>
        /// <param name="toRegistroAutomatico">Transfer Objetc com os dados da chamada</param>
        /// <returns>Retorna dados calculados do BRM</returns>
        public virtual Retorno<TORegistroAutomatico> RegistroReducaoAutomatica(TORegistroAutomatico toRegistroAutomatico)
        {
            String sChaveLog = "Blessexn_Registro_Reducao_Automatica";
            String sNomeRotina = "RegistroReducaoAutomatica";
            String sVersao = "CRE2505P-26/11/2024";
            sXmlDados = Conversor.Serializar<TORegistroAutomatico>(toRegistroAutomatico);
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toRegistroAutomatico.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TORegistroAutomatico>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toRegistroAutomatico.CodProcesso.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TORegistroAutomatico>(new CampoObrigatorioMensagem("COD_PROCESSO"));
                }
                Int16 iCodProcesso = toRegistroAutomatico.CodProcesso;
                if (!toRegistroAutomatico.Registro.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TORegistroAutomatico>(new CampoObrigatorioMensagem("REGISTRO"));
                }
                #endregion

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Versao='" + sVersao +
                    ". Inicio=" + sXmlDados, sPontoPrograma);

                #region VARIAVEIS AUXILIARES
                sPontoPrograma = "10";
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Boolean bRegistrar = true;
                if (toRegistroAutomatico.Registro == "NAO")
                {
                    bRegistrar = false;
                }
                String tipoPessoa = "F";
                if (toRegistroAutomatico.TipoPessoa == TiposPessoa.Juridica)
                {
                    tipoPessoa = "J";
                }
                sPontoPrograma = "20";
                sGravaLogHTT = toRegistroAutomatico.GravaLogHTT;
                List<TORegistroAutomatico> lstRegistro = new List<TORegistroAutomatico>();
                String lstClientes = toRegistroAutomatico.LstRegistroAutomatico;
                String[] parametros = lstClientes.Split('|');
                Int32 totRegistros = Convert.ToInt32(parametros[0]);
                String dadosBVK = parametros[1];
                sPontoPrograma = "30";
                #endregion

                sPontoPrograma = "40";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "sGravaLogHTT='" +
                    sGravaLogHTT + "', totRegistros='" + totRegistros + "'", sPontoPrograma);

                for (Int32 i = 0; i < totRegistros; i++)
                {
                    Int32 posicao = 31 * i;
                    sCodCliente = dadosBVK.Substring(posicao, 14);
                    sCodCliente = sCodCliente.Substring(3, 11);
                    sNumCliente = sCodCliente.Substring(0, 9);
                    sNcCliente = sCodCliente.Substring(9, 2);
                    String sDataBVK = this.BvkConverterData(dadosBVK.Substring(posicao + 14, 17));
                    TORegistroAutomatico toRegistro = new TORegistroAutomatico();
                    toRegistro.NumCliente = Convert.ToInt32(sNumCliente);
                    toRegistro.Num2Cliente = 0;
                    toRegistro.NcCliente = Convert.ToInt16(sNcCliente);
                    toRegistro.DataComunicacaoBvk = sDataBVK;
                    lstRegistro.Add(toRegistro);
                }

                Int32 totClientes = 0;
                String sReativarListaPF = String.Empty;
                String sValidarListaPF = String.Empty;
                String lstNaoEncontrado = String.Empty;
                foreach (TORegistroAutomatico toRegistro in lstRegistro)
                {
                    String sDataBVK = toRegistro.DataComunicacaoBvk;
                    sNumCliente = toRegistro.NumCliente.ToString().PadLeft(9, '0');
                    sNcCliente = toRegistro.NcCliente.ToString().PadLeft(2, '0');
                    sCodCliente = String.Concat(sNumCliente, sNcCliente);
                    totClientes++;

                    if (bRegistrar) //REGISTRAR CLIENTES
                    {
                        Boolean bProcesso = true;

                        #region BYA.CLIENTE_PROCESSO - CONTAR
                        TOClienteProcBya toContarProc = new TOClienteProcBya();
                        toContarProc.NumCliente = toRegistro.NumCliente.LerConteudoOuPadrao();
                        toContarProc.Num2Cliente = 0;
                        toContarProc.NcCliente = toRegistro.NcCliente.LerConteudoOuPadrao();
                        toContarProc.TipoPessoa = toRegistroAutomatico.TipoPessoa;
                        toContarProc.CodProcesso = iCodProcesso;
                        toContarProc.GravaLogHTT = sGravaLogHTT;
                        sXmlDados = Conversor.Serializar<TOClienteProcBya>(toContarProc);

                        sPontoPrograma = "50";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                            "Chamada Blesexxn.ByaClienteProcessoObterUltAtual=" + sXmlDados, sPontoPrograma);
                        Retorno<Int64> retContarProc = rnComunicacao.ByaClienteProcessoContar(toContarProc);
                        if (!retContarProc.OK)
                        {
                            bProcesso = false;
                            sPontoPrograma = "60";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Falha Blesexxn.ByaClienteProcessoObterUltAtual. Motivo=" + retContarProc.Mensagem.ParaUsuario, sPontoPrograma);
                        }
                        Int64 iTotal = 0;
                        if (bProcesso)
                        {
                            iTotal = retContarProc.Dados;
                        }
                        #endregion

                        bProcesso = false;
                        TOClienteProcBya toObterProc = new TOClienteProcBya();

                        if (iTotal > 0)
                        {
                            bProcesso = true;

                            #region BYA.CLIENTE_PROCESSO - OBTER
                            toObterProc.NumCliente = toRegistro.NumCliente.LerConteudoOuPadrao();
                            toObterProc.Num2Cliente = 0;
                            toObterProc.NcCliente = toRegistro.NcCliente.LerConteudoOuPadrao();
                            toObterProc.TipoPessoa = toRegistroAutomatico.TipoPessoa;
                            toObterProc.CodProcesso = iCodProcesso;
                            toObterProc.GravaLogHTT = sGravaLogHTT;
                            sXmlDados = Conversor.Serializar<TOClienteProcBya>(toObterProc);

                            sPontoPrograma = "50";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Chamada Blesexxn.ByaClienteProcessoObterUltAtual=" + sXmlDados, sPontoPrograma);
                            Retorno<TOClienteProcBya> retObterProc = rnComunicacao.ByaClienteProcessoObterUltAtual(toObterProc);
                            if (!retObterProc.OK)
                            {
                                bProcesso = false;
                                sPontoPrograma = "60";
                                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                    "Falha Blesexxn.ByaClienteProcessoObterUltAtual. Motivo=" + retObterProc.Mensagem.ParaUsuario, sPontoPrograma);
                            }
                            toObterProc = retObterProc.Dados;
                            #endregion
                        }

                        #region VALIDA_PROCESSO_OBTIDO
                        if (bProcesso)
                        {
                            sXmlDados = Conversor.Serializar<TOClienteProcBya>(toObterProc);
                            sPontoPrograma = "70";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Retorno Blesexxn.ByaClienteProcessoObterUltAtual=" + sXmlDados, sPontoPrograma);

                            String dthrInicioProc = String.Empty;
                            Retorno<String> retConverterDthr = rnGenericas.ConverterDtHrDateTimeToString(toObterProc.InicioProcesso);
                            if (retConverterDthr.OK)
                            {
                                dthrInicioProc = retConverterDthr.Dados;
                            }

                            String codProcesso = toObterProc.CodProcesso.ToString();
                            String ultAtualizacao = toObterProc.CharUltAtualizacao;

                            String infoCliente = tipoPessoa + ";" + sNumCliente + ";0;" + sNcCliente +
                                ";" + dthrInicioProc + ";" + codProcesso + ";";
                            infoCliente = infoCliente + this.PopularInfoCliente(toObterProc);
                            infoCliente = infoCliente + ultAtualizacao;

                            sPontoPrograma = "80";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Registrar_Reducao_Cliente='" + sCodCliente + "', Data_Hora_BVK='" + sDataBVK + "': " + infoCliente, sPontoPrograma);

                            Boolean bValidarLista = sValidarListaPF.Contains(sCodCliente);
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Registrar_Reducao_Cliente: bValidarLista='" + bValidarLista + "', sCodCliente='" + sCodCliente + "', sValidarListaPF='" + sValidarListaPF + "'", sPontoPrograma);

                            if (!bValidarLista)
                            {
                                sValidarListaPF = sValidarListaPF + "|" + sCodCliente;
                                sReativarListaPF = sReativarListaPF + infoCliente + "|";
                            }
                        }
                        else
                        {
                            sPontoPrograma = "90";
                            lstNaoEncontrado = lstNaoEncontrado + sCodCliente + "<quebra>";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Registrar_Reducao_Cliente='" + sCodCliente + "' - PROCESSO NÃO ENCONTRADO.", sPontoPrograma);
                        }
                        #endregion
                    }
                    else
                    {
                        if (totClientes == 1)
                        {
                            sPontoPrograma = "100";
                            rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                                "Simula_Registro: Lista de Clientes comunicados via BVK que terão seus limites reduzidos:", sPontoPrograma);
                        }
                        sPontoPrograma = "110";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                            "Lista_Reducao_Cliente: '" + sCodCliente + "', Data_BKV='" + sDataBVK + "'", sPontoPrograma);
                    }
                }

                #region REGISTRAR CLIENTES
                Int32 totConcluidos = 0;
                Int32 totSuspensos = 0;
                String lstRetorno = String.Empty;
                if (sReativarListaPF == String.Empty)
                {
                    bRegistrar = false;
                }
                if (bRegistrar)
                {
                    TOClienteProcBya toReativarListaPF = new TOClienteProcBya();
                    toReativarListaPF.ReativarProcessoLista = sReativarListaPF;
                    toReativarListaPF.GravaLogHTT = sGravaLogHTT;
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(toReativarListaPF);

                    sPontoPrograma = "120";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Chamada Blesrgxn.ReativarProcessoListaPF=" + sXmlDados, sPontoPrograma);
                    Retorno<TOClienteProcBya> retReativarLista = rnGenericas.ReativarProcessoListaPF(toReativarListaPF);
                    if (!retReativarLista.OK)
                    {
                        sPontoPrograma = "130";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                            "Falha Blesrgxn.ReativarProcessoListaPF. Motivo=" + retReativarLista.Mensagem.ParaUsuario, sPontoPrograma);
                        return this.Infra.RetornarFalha<TORegistroAutomatico>(retReativarLista.Mensagem);
                    }
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(retReativarLista.Dados);
                    sPontoPrograma = "140";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Retorno Blesrgxn.ReativarProcessoListaPF=" + sXmlDados, sPontoPrograma);
                    if (retReativarLista.Dados.LstRetornoRegistro.FoiSetado)
                    {
                        totConcluidos = retReativarLista.Dados.TotConcluidos;
                        totSuspensos = retReativarLista.Dados.TotSuspensos;
                        lstRetorno = retReativarLista.Dados.LstRetornoRegistro;
                    }
                }
                this.BvkRelatorioReducao(totConcluidos, totSuspensos, lstRetorno, lstNaoEncontrado);
                #endregion

                sPontoPrograma = "150";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim=" + sXmlDados, sPontoPrograma);
                return this.Infra.RetornarSucesso<TORegistroAutomatico>(toRegistroAutomatico, new OperacaoRealizadaMensagem("Retorno Proposta Ativa"));
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog,
                    String.Concat("InnerException='", ex.InnerException, "', StackTrace='", ex.StackTrace, "'"));
                return this.Infra.TratarExcecao<TORegistroAutomatico>(ex);
            }
        }
        #endregion

        #region METODOS ONBOARDING
        /// <summary>Obtém os indicadore BLE.</summary>
        /// <param name="toProcessoBuq">Transfer Object com os dados da chamada.</param>
        /// <returns>Retorna os indicadores do BLE</returns>
        public virtual Retorno<TOIndicadoresBle> ObterIndicadoresBle(TOIndicadoresBle toProcessoBuq)
        {
            String sChaveLog = "Blessexn_Obter_Indicadores_Ble";
            String sNomeRotina = "ObterIndicadoresBle";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toProcessoBuq.IdProcessoBuq.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOIndicadoresBle>(new CampoObrigatorioMensagem("Id_Processo"));
                }
                #endregion

                #region PARAMETROS_EXT - OBTER
                ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<ParametrosExt>();
                Retorno<TOParametrosExt> retParametrosObter = null;
                sPontoPrograma = "10";
                sXmlDados = Conversor.Serializar<TOIndicadoresBle>(toProcessoBuq);

                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GRAVA_LOG_HTT='" + sGravaLogHTT + "'. Inicio=" + sXmlDados, sPontoPrograma);
                TOParametrosExt toParametros = new TOParametrosExt();
                toParametros.Sistema = "BCG";
                toParametros.SeqSistema = 1;
                toParametros.Programa = "Blessexn_ServicosExternosWebService";
                toParametros.Metodo = "ObterIndicadoresBle";
                sXmlDados = Conversor.Serializar<TOParametrosExt>(toParametros);
                sPontoPrograma = "30";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blespexn.Obter=" + sXmlDados, sPontoPrograma);
                retParametrosObter = rnParametrosExt.Obter(toParametros);
                if (!retParametrosObter.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blespexn.Obter=" + retParametrosObter.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<TOIndicadoresBle>(retParametrosObter.Mensagem);
                }
                sPontoPrograma = "40";
                TOParametrosExt toRetObter = retParametrosObter.Dados;
                sXmlDados = Conversor.Serializar<TOParametrosExt>(toRetObter);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blespexn.Obter=" + sXmlDados, sPontoPrograma);

                sPontoPrograma = "50";
                sGravaLogHTT = toRetObter.GravaLogHtt;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "GRAVA_LOG_HTT=" + sGravaLogHTT, sPontoPrograma);
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                #endregion

                sPontoPrograma = "60";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Chamada ObterDadosContextoAtividadeAtual. IdProcessoBuq='" + toProcessoBuq.IdProcessoBuq.LerConteudoOuPadrao() + "'", sPontoPrograma);
                TOIndicadoresBle toIndicadoresBle = this.ObterDadosContextoAtividadeAtual(toProcessoBuq.IdProcessoBuq.LerConteudoOuPadrao());
                sXmlDados = Conversor.Serializar<TOIndicadoresBle>(toIndicadoresBle);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Retorno ObterDadosContextoAtividadeAtual=" + sXmlDados, sPontoPrograma);

                #region CAMPOS OBRIGATORIOS
                if (!toIndicadoresBle.CodCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOIndicadoresBle>(new CampoObrigatorioMensagem("Cod_Cliente"));
                }
                if (!toIndicadoresBle.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOIndicadoresBle>(new CampoObrigatorioMensagem("Tipo_Pessoa"));
                }
                #endregion

                sNumCliente = toIndicadoresBle.CodCliente.ToString().PadLeft(14, '0').Substring(3, 9);
                sNcCliente = toIndicadoresBle.CodCliente.ToString().PadLeft(14, '0').Substring(12, 2);
                sCodCliente = sNumCliente + sNcCliente;
                sPontoPrograma = "70";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "COD_CLIENTE_BUQ='" + sCodCliente + "'", sPontoPrograma);

                TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado()
                {
                    NumCliente = int.Parse(sNumCliente),
                    NcCliente = short.Parse(sNcCliente),
                    TipoPessoa = toIndicadoresBle.TipoPessoa,
                    Num2Cliente = 0,
                };

                TOClienteProcBya toClienteProcBya = new TOClienteProcBya()
                {
                    NumCliente = int.Parse(sNumCliente),
                    Num2Cliente = 0,
                    NcCliente = short.Parse(sNcCliente),
                    TipoPessoa = toIndicadoresBle.TipoPessoa,
                };
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                Comunicacao rnComunicacao = Infra.InstanciarRN<Comunicacao>();

                sPontoPrograma = "80";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoContar=" + sXmlDados, sPontoPrograma);
                var contarByaClienteProcesso = rnComunicacao.ByaClienteProcessoContar(toClienteProcBya);
                if (!contarByaClienteProcesso.OK)
                {
                    return Infra.RetornarFalha<TOIndicadoresBle>(contarByaClienteProcesso.Mensagem);
                }
                sPontoPrograma = "90";
                Int64 totProcesso = contarByaClienteProcesso.Dados;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoContar='" + totProcesso + "'", sPontoPrograma);

                if (totProcesso == 0)
                {
                    toIndicadoresBle.IndProcessoBya = "N";
                    toIndicadoresBle.IndProcessoBwa = "N";
                    toIndicadoresBle.IndProcessoBss = "N";
                }
                else
                {
                    toIndicadoresBle.IndProcessoBya = "S";

                    sPontoPrograma = "100";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sPontoPrograma);
                    Retorno<TOClienteProcBya> retObterProcesso = rnComunicacao.ByaClienteProcessoObter(toClienteProcBya);
                    if (!retObterProcesso.OK)
                    {
                        return Infra.RetornarFalha<TOIndicadoresBle>(retObterProcesso.Mensagem);
                    }
                    sPontoPrograma = "110";
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(retObterProcesso.Dados);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sPontoPrograma);

                    toLimiteNegociado.DthrNegociacaoLg = retObterProcesso.Dados.DthrInicioProc;

                    LimiteNegociado rnLimiteNegociado = Infra.InstanciarRN<LimiteNegociado>();

                    sPontoPrograma = "120";
                    sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Contar=" + sXmlDados, sPontoPrograma);
                    Retorno<Int64> retContarProposta = rnLimiteNegociado.Contar(toLimiteNegociado);
                    if (!retContarProposta.OK)
                    {
                        return Infra.RetornarFalha<TOIndicadoresBle>(retContarProposta.Mensagem);
                    }
                    sPontoPrograma = "130";
                    Int64 totProposta = retContarProposta.Dados;
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Contar='" + totProposta + "'", sPontoPrograma);

                    toIndicadoresBle.IndProcessoBwa = "N";
                    toIndicadoresBle.IndProcessoBss = "N";
                    if (totProposta > 0)
                    {
                        sPontoPrograma = "140";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Obter=" + sXmlDados, sPontoPrograma);
                        Retorno<TOLimiteNegociado> retObterProposta = rnLimiteNegociado.Obter(toLimiteNegociado);
                        if (!retObterProposta.OK)
                        {
                            return Infra.RetornarFalha<TOIndicadoresBle>(retObterProposta.Mensagem);
                        }
                        sPontoPrograma = "150";
                        sXmlDados = Conversor.Serializar<TOLimiteNegociado>(retObterProposta.Dados);
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Obter=" + sXmlDados, sPontoPrograma);

                        if (retObterProposta.Dados.CodAlcada > 0)
                        {
                            toIndicadoresBle.IndProcessoBwa = "S";
                        }
                        if (retObterProposta.Dados.LgCtSolicitado > retObterProposta.Dados.LgCtContratado)
                        {
                            toIndicadoresBle.IndProcessoBss = "S";
                        }
                    }
                }

                LimiteNegociadoGerenciar rnLimiteNegociadoGerenciar = Infra.InstanciarRN<LimiteNegociadoGerenciar>();
                sPontoPrograma = "160";
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Gerenciar.ObterPropostaAtiva=" + sXmlDados, sPontoPrograma);
                Retorno<TOLimiteNegociado> retObterPropostaAtiva = rnLimiteNegociadoGerenciar.ObterPropostaAtiva(toLimiteNegociado);
                if (!retObterPropostaAtiva.OK)
                {
                    return Infra.RetornarFalha<TOIndicadoresBle>(retObterPropostaAtiva.Mensagem);
                }
                sPontoPrograma = "170";
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(retObterPropostaAtiva.Dados);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Gerenciar.ObterPropostaAtiva=" + sXmlDados, sPontoPrograma);

                toIndicadoresBle.IndPropostaAtiva = retObterPropostaAtiva.Dados.Contratado.ToString();

                sPontoPrograma = "180";
                sXmlDados = Conversor.Serializar<TOIndicadoresBle>(toIndicadoresBle);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim=" + sXmlDados, sPontoPrograma);
                return this.Infra.RetornarSucesso<TOIndicadoresBle>(toIndicadoresBle, new OperacaoRealizadaMensagem("Retorno obter indicadores BLE"));
            }
            catch (Exception ex)
            {
                String msgRetorno = "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + msgRetorno, sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog, msgRetorno);
                string[] oRetorno = { "Falha ao Obter Indicadores BLE." };
                return this.Infra.RetornarFalha<TOIndicadoresBle>(new MensagensBLE(MensagensBLE.IdsRN.RetornarFalhaMensagem, oRetorno));
            }
        }

        /// <summary>Usado para finalizar o processo para PF.</summary>
        /// <param name="toLimiteNegociado">Transfer Object com os dados da chamada.</param>
        /// <returns>Retorna os indicadores do BLE</returns>
        public virtual Retorno<Int32> FinalizarProcesso(TOLimiteNegociado toLimiteNegociado)
        {
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            String sVersao = "UAS2428P-13/01/2026";
            String sChaveLog = "Blessexn_Finalizar_Processo";
            String sRotina = "FinalizarProcesso";
            sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.CodCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("COD_CLIENTE"));
                }
                if (!toLimiteNegociado.IdContratoBcg.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Int32>(new CampoObrigatorioMensagem("ID_CONTRATO_BCG"));
                }
                #endregion

                #region VALIDA_GRAVA_LOG_HTT
                if (toLimiteNegociado.GravaLogHTT.FoiSetado)
                {
                    sGravaLogHTT = toLimiteNegociado.GravaLogHTT;
                    if (sGravaLogHTT == "SIM")
                    {
                        sLogHTT = "«";
                    }
                }

                #region PARAMETROS_EXT - OBTER
                TOParametrosExt toParametrosExt = new TOParametrosExt();
                toParametrosExt.Sistema = "BCG";
                toParametrosExt.SeqSistema = 2;
                toParametrosExt.Programa = "Blessexn_ServicosExternosWebService";
                toParametrosExt.Metodo = "FinalizarProcesso";
                if (sGravaLogHTT == "NAO")
                {
                    Blespexn.ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<Blespexn.ParametrosExt>();
                    Retorno<TOParametrosExt> retParametros = rnParametrosExt.Obter(toParametrosExt);
                    if (!retParametros.OK)
                    {
                        return this.Infra.RetornarFalha<Int32>(retParametros.Mensagem);
                    }
                    toParametrosExt = retParametros.Dados;
                    sGravaLogHTT = toParametrosExt.GravaLogHtt;
                    if (sGravaLogHTT == "SIM")
                    {
                        sLogHTT = "«";
                    }
                }
                #endregion

                #endregion

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GRAVA_LOG_HTT='" + sGravaLogHTT + "'", sPontoPrograma);

                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Dados=" + sXmlDados, sPontoPrograma);

                sPontoPrograma = "05";
                sNumCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(14, '0').Substring(3, 9);
                sNcCliente = toLimiteNegociado.CodCliente.ToString().PadLeft(14, '0').Substring(12, 2);
                sCodCliente = sNumCliente + sNcCliente;

                TOLimiteNegociado toReativarPF = new TOLimiteNegociado();
                toReativarPF.NumCliente = int.Parse(sNumCliente);
                toReativarPF.NcCliente = short.Parse(sNcCliente);
                toReativarPF.Num2Cliente = 0;
                toReativarPF.IdContratoBcg = toLimiteNegociado.IdContratoBcg;
                toReativarPF.GravaLogHTT = sGravaLogHTT;
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toReativarPF);

                InterfaceBYA rnInterfaceBya = Infra.InstanciarRN<InterfaceBYA>();

                sPontoPrograma = "40";
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT +
                    "Chamada Blesyaxn.BcgReativarProcessoPF=" + sXmlDados, sPontoPrograma);
                Retorno<Int32> retReativar = rnInterfaceBya.BcgReativarProcessoPF(toParametrosExt, toReativarPF);
                if (!retReativar.OK)
                {
                    return Infra.RetornarFalha<Int32>(retReativar.Mensagem);
                }

                sPontoPrograma = "50";
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + "Fim.", sPontoPrograma);
                return this.Infra.RetornarSucesso(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                String mensagem = "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'";
                rnGenericas.GravaLogBle(sChaveLog, sRotina, sLogHTT + mensagem, sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-MP003", sChaveLog, mensagem);
                return this.Infra.TratarExcecao<Int32>(ex);
            }
        }

        /// <summary>Cancela 1 processo de PF.</summary>
        /// <param name="toLimiteNegociado">Transfer Object com os dados da chamada.</param>
        /// <returns>Retorna os indicadores do BLE</returns>
        public virtual Retorno<TOClienteProcBya> CancelarProcessoPF(TOLimiteNegociado toLimiteNegociado)
        {
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toLimiteNegociado.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOClienteProcBya>(new CampoObrigatorioMensagem("Num_Cliente"));
                }
                if (!toLimiteNegociado.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOClienteProcBya>(new CampoObrigatorioMensagem("Nc_Cliente"));
                }
                if (!toLimiteNegociado.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOClienteProcBya>(new CampoObrigatorioMensagem("Num2_Cliente"));
                }
                if (!toLimiteNegociado.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOClienteProcBya>(new CampoObrigatorioMensagem("Tipo_pessoa"));
                }
                #endregion

                TOMixProdutosPF toMixProdutosPF = new TOMixProdutosPF()
                {
                    NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao(),
                    NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao(),
                    Num2Cliente = toLimiteNegociado.Num2Cliente.LerConteudoOuPadrao(),
                    TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao(),
                    Usuario = "BCGMPF",
                    GravaLogHTT = "SIM" // TODO: remover pós testes
                };
                TOLimiteCalculado toLimiteCalculado = new TOLimiteCalculado();
                toLimiteCalculado.DthrCalculoLg = new DateTime(1, 1, 1);
                toMixProdutosPF.LimiteCalculado = toLimiteCalculado;

                TOClienteProcBya toTOClienteProcBya = new TOClienteProcBya
                {
                    NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao(),
                    NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao(),
                    Num2Cliente = toLimiteNegociado.Num2Cliente.LerConteudoOuPadrao(),
                    TipoPessoa = toLimiteNegociado.TipoPessoa.LerConteudoOuPadrao(),
                };
                Comunicacao rnComunicacao = Infra.InstanciarRN<Comunicacao>();
                Retorno<TOClienteProcBya> retByaClienteProcObter = rnComunicacao.ByaClienteProcessoObter(toTOClienteProcBya);
                if (!retByaClienteProcObter.OK)
                {
                    return Infra.RetornarFalha<TOClienteProcBya>(retByaClienteProcObter.Mensagem);
                }

                if (retByaClienteProcObter.Dados.EspContaCorr == 0 && retByaClienteProcObter.Dados.CtaContaCorr == 0)
                {
                    toMixProdutosPF.IndNaoCorrentista = "N";
                }
                else
                {
                    toMixProdutosPF.IndNaoCorrentista = "S";
                }

                Concessao rnConcessao = Infra.InstanciarRN<Concessao>();
                Retorno<TOClienteProcBya> retCancelar = rnConcessao.CancelarProcesso(toMixProdutosPF);
                if (!retCancelar.OK)
                {
                    return Infra.RetornarFalha<TOClienteProcBya>(retCancelar.Mensagem);
                }

                return this.Infra.RetornarSucesso(retCancelar.Dados, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                String sChaveLog = "Blessexn_Cancelar_Processo_PF";
                String sNomeRotina = "CancelarProcessoPF";

                sNumCliente = toLimiteNegociado.NumCliente.ToString().PadLeft(9, '0');
                sNcCliente = toLimiteNegociado.NcCliente.ToString().PadLeft(2, '0');
                sCodCliente = String.Concat(sNumCliente, sNcCliente);

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog,
                    String.Concat("InnerException='", ex.InnerException, "', StackTrace='", ex.StackTrace, "'"));
                return this.Infra.TratarExcecao<TOClienteProcBya>(ex);
            }
        }

        /// <summary>Obtém os indicadore BLE.</summary>
        /// <param name="toBcgDocumento">Transfer Object com os dados da chamada.</param>
        /// <returns>Retorna os indicadores do BLE</returns>
        public virtual Retorno<List<TOBcgDocumento>> ListarDocumentosParaOnboarding(TOBcgDocumento toBcgDocumento)
        {
            String sChaveLog = "Blessexn_Listar_Documentos_Para_Onboarding";
            String sNomeRotina = "ListarDocumentosParaOnboarding";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toBcgDocumento.CodCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOBcgDocumento>>(new CampoObrigatorioMensagem("Cod_Cliente"));
                }
                if (!toBcgDocumento.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<List<TOBcgDocumento>>(new CampoObrigatorioMensagem("Tipo_Pessoa"));
                }
                #endregion

                #region PARAMETROS_EXT - OBTER
                ParametrosExt rnParametrosExt = this.Infra.InstanciarRN<ParametrosExt>();
                Retorno<TOParametrosExt> retParametrosObter = null;
                sPontoPrograma = "10";
                sXmlDados = Conversor.Serializar<TOBcgDocumento>(toBcgDocumento);

                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio. Versao='" + sVersao + "', GRAVA_LOG_HTT='" + sGravaLogHTT + "'. Inicio=" + sXmlDados, sPontoPrograma);
                TOParametrosExt toParametros = new TOParametrosExt();
                toParametros.Sistema = "BCG";
                toParametros.SeqSistema = 3;
                toParametros.Programa = "Blessexn_ServicosExternosWebService";
                toParametros.Metodo = "ListarDocumentosParaOnboarding";
                sXmlDados = Conversor.Serializar<TOParametrosExt>(toParametros);
                sPontoPrograma = "30";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blespexn.Obter=" + sXmlDados, sPontoPrograma);
                retParametrosObter = rnParametrosExt.Obter(toParametros);
                if (!retParametrosObter.OK)
                {
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blespexn.Obter=" + retParametrosObter.Mensagem.ParaUsuario, sPontoPrograma);
                    return this.Infra.RetornarFalha<List<TOBcgDocumento>>(retParametrosObter.Mensagem);
                }
                sPontoPrograma = "40";
                TOParametrosExt toRetObter = retParametrosObter.Dados;
                sXmlDados = Conversor.Serializar<TOParametrosExt>(toRetObter);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blespexn.Obter=" + sXmlDados, sPontoPrograma);

                sPontoPrograma = "50";
                sGravaLogHTT = toRetObter.GravaLogHtt;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "GRAVA_LOG_HTT='" + sGravaLogHTT + "'", sPontoPrograma);
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                #endregion

                sPontoPrograma = "60";
                sXmlDados = Conversor.Serializar<TOBcgDocumento>(toBcgDocumento);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + sXmlDados, sPontoPrograma);

                #region VARIAVEIS_AUXILIARES
                sPontoPrograma = "70";
                List<TOBcgDocumento> lstDocs = new List<TOBcgDocumento>();
                sNumCliente = toBcgDocumento.CodCliente.ToString().PadLeft(14, '0').Substring(3, 9);
                sNcCliente = toBcgDocumento.CodCliente.ToString().PadLeft(14, '0').Substring(12, 2);
                sCodCliente = sNumCliente + sNcCliente;
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "sCodCliente='" + sCodCliente + "'", sPontoPrograma);

                TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado()
                {
                    NumCliente = int.Parse(sNumCliente),
                    NcCliente = short.Parse(sNcCliente),
                    TipoPessoa = toBcgDocumento.TipoPessoa.LerConteudoOuPadrao(),
                    Num2Cliente = 0,
                };

                TOClienteProcBya toClienteProcBya = new TOClienteProcBya()
                {
                    NumCliente = int.Parse(sNumCliente),
                    NcCliente = short.Parse(sNcCliente),
                    TipoPessoa = toBcgDocumento.TipoPessoa.LerConteudoOuPadrao(),
                    Num2Cliente = 0,
                };

                Comunicacao rnComunicacao = Infra.InstanciarRN<Comunicacao>();
                #endregion

                #region BYA.CLIENTE_PROCESSO - CONTAR
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                sPontoPrograma = "80";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Chamada Blesexxn.ByaClienteProcessoContar=" + sXmlDados, sPontoPrograma);
                var contarByaClienteProcesso = rnComunicacao.ByaClienteProcessoContar(toClienteProcBya);
                if (!contarByaClienteProcesso.OK)
                {
                    return Infra.RetornarFalha<List<TOBcgDocumento>>(contarByaClienteProcesso.Mensagem);
                }
                Int64 total = contarByaClienteProcesso.Dados;
                sPontoPrograma = "90";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Retorno Blesexxn.ByaClienteProcessoContar='" + total + "'", sPontoPrograma);
                #endregion

                if (total > 0)
                {
                    #region BYA.CLIENTE_PROCESSO - OBTER
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                    sPontoPrograma = "100";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Chamada Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sPontoPrograma);
                    Retorno<TOClienteProcBya> retObterProcesso = rnComunicacao.ByaClienteProcessoObter(toClienteProcBya);
                    if (!retObterProcesso.OK)
                    {
                        return Infra.RetornarFalha<List<TOBcgDocumento>>(retObterProcesso.Mensagem);
                    }
                    sXmlDados = Conversor.Serializar<TOClienteProcBya>(retObterProcesso.Dados);
                    sPontoPrograma = "110";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Retorno Blesexxn.ByaClienteProcessoObter=" + sXmlDados, sPontoPrograma);

                    toLimiteNegociado.DthrNegociacaoLg = retObterProcesso.Dados.DthrInicioProc;
                    #endregion

                    #region BLE.LIMITE_NEGOCIADO - OBTER
                    LimiteNegociado rnLimiteNegociado = Infra.InstanciarRN<LimiteNegociado>();

                    sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                    sPontoPrograma = "120";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Chamada Bleslnxn.Obter=" + sXmlDados, sPontoPrograma);
                    Retorno<TOLimiteNegociado> retObterProposta = rnLimiteNegociado.Obter(toLimiteNegociado);
                    if (!retObterProposta.OK)
                    {
                        return Infra.RetornarFalha<List<TOBcgDocumento>>(retObterProposta.Mensagem);
                    }
                    sXmlDados = Conversor.Serializar<TOLimiteNegociado>(retObterProposta.Dados);
                    sPontoPrograma = "130";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Retorno Bleslnxn.Obter=" + sXmlDados, sPontoPrograma);
                    #endregion  

                    #region BJP.GERAR_DOC_ASSINATURA
                    TOBjpMdAssinatura toBjpMdAssinatura = new TOBjpMdAssinatura();
                    toBjpMdAssinatura.CssID = retObterProposta.Dados.IdContratoBjp.ToString().Trim();
                    toBjpMdAssinatura.Hash = retObterProposta.Dados.IdContratoBjp.ToString().Trim();
                    toBjpMdAssinatura.ChaveLog = retObterProposta.Dados.IdContratoBjp.ToString().Trim();
                    toBjpMdAssinatura.Chave_M = toBcgDocumento.Chave_M.LerConteudoOuPadrao();
                    toBjpMdAssinatura.GravaLogHTT = sGravaLogHTT;
                    sXmlDados = Conversor.Serializar<TOBjpMdAssinatura>(toBjpMdAssinatura);

                    sPontoPrograma = "140";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "IdContratoBjp='" + retObterProposta.Dados.IdContratoBjp + "'", sPontoPrograma);

                    ComunicaBjp rnComunicaBjp = Infra.InstanciarRN<ComunicaBjp>();
                    sPontoPrograma = "150";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Chamada Blescpxn.GerarDocAssinaturaPelaChaveBjp=" + sXmlDados, sPontoPrograma);
                    Retorno<TOBjpMdAssinatura> retBjp = rnComunicaBjp.GerarDocAssinaturaPelaChaveBjp(toBjpMdAssinatura);
                    if (!retBjp.OK)
                    {
                        return Infra.RetornarFalha<List<TOBcgDocumento>>(retBjp.Mensagem);
                    }
                    TOBjpMdAssinatura toRetorno = retBjp.Dados;
                    sXmlDados = Conversor.Serializar<TOBjpMdAssinatura>(toRetorno);
                    sPontoPrograma = "160";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Retorno Blescpxn.GerarDocAssinaturaPelaChaveBjp='" + sXmlDados + "'", sPontoPrograma);
                    #endregion

                    #region BLE.LIMITE_NEGOCIADO - ALTERAR
                    TOLimiteNegociado toAlterar = new TOLimiteNegociado();
                    toAlterar = toLimiteNegociado;
                    toAlterar.CodOperadorAssin = this.Infra.Usuario.Matricula;
                    toAlterar.UltAtualizacao = retObterProposta.Dados.UltAtualizacao;
                    sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toAlterar);

                    sPontoPrograma = "170";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                        "Chamada Bleslnxn.Alterar=" + sXmlDados, sPontoPrograma);
                    Retorno<Int32> retAlterarProposta = rnLimiteNegociado.Alterar(toAlterar);
                    if (!retAlterarProposta.OK)
                    {
                        return Infra.RetornarFalha<List<TOBcgDocumento>>(retAlterarProposta.Mensagem);
                    }
                    sPontoPrograma = "180";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Alterar", sPontoPrograma);
                    #endregion  

                    #region BYA.REJEICAO_PROCESSO - OBTER DESCRIÇÃO CONTRATO
                    Blesyaxn.InterfaceBYA rnInterfaceBYA = this.Infra.InstanciarRN<Blesyaxn.InterfaceBYA>();
                    TOByaRejeicaoProcesso toByaRejeicaoProcesso = new TOByaRejeicaoProcesso();
                    toByaRejeicaoProcesso.CodRejeicao = 176;
                    toByaRejeicaoProcesso.GravaLogHTT = sGravaLogHTT;

                    sPontoPrograma = "200";
                    sXmlDados = Conversor.Serializar<TOByaRejeicaoProcesso>(toByaRejeicaoProcesso);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada rotina Blesyaxn.RejeicaoProcesso=" + sXmlDados, sPontoPrograma);
                    Retorno<TOByaRejeicaoProcesso> retRejeicao = rnInterfaceBYA.RejeicaoProcesso(toByaRejeicaoProcesso);
                    if (!retRejeicao.OK)
                    {
                        return Infra.RetornarFalha<List<TOBcgDocumento>>(retRejeicao.Mensagem);
                    }
                    toByaRejeicaoProcesso = retRejeicao.Dados;
                    sPontoPrograma = "210";
                    sXmlDados = Conversor.Serializar<TOByaRejeicaoProcesso>(toByaRejeicaoProcesso);
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno rotina Blesyaxn.RejeicaoProcesso=" + sXmlDados, sPontoPrograma);
                    String sDescrDocumento = toByaRejeicaoProcesso.DescrRejeicao.ToString().Trim();
                    #endregion

                    toBcgDocumento.ChaveLog = retObterProposta.Dados.IdContratoBjp;
                    toBcgDocumento.CssID = toBcgDocumento.ChaveLog;
                    toBcgDocumento.DescrDocumento = sDescrDocumento;
                    lstDocs.Add(toBcgDocumento);
                }
                sXmlDados = Conversor.Serializar<List<TOBcgDocumento>>(lstDocs);

                sPontoPrograma = "220";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT +
                    "Fim. total_lista='" + lstDocs.Count + "'. dados_lista=" + sXmlDados, sPontoPrograma);
                return this.Infra.RetornarSucesso<List<TOBcgDocumento>>(lstDocs, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                String msgRetorno = "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + msgRetorno, sPontoPrograma);
                rnGenericas.GravaBTR(sCodCliente, "BLE-E0003", sChaveLog, msgRetorno);
                string[] oRetorno = { "Falha ao Listar Documentos Para Onboarding." };
                return this.Infra.RetornarFalha<List<TOBcgDocumento>>(new MensagensBLE(MensagensBLE.IdsRN.RetornarFalhaMensagem, oRetorno));
            }
        }
        #endregion

        #region METODOS PROTEGIDOS
        /// <summary>ObterInstancia</summary>
        /// <param name="idProcesso"></param>
        /// <returns></returns>
        protected TOIndicadoresBle ObterDadosContextoAtividadeAtual(Int32 idProcesso)
        {
            TOBpmEstadoInstanciaProcesso toEstado = this.BuscarProcessoBpm(idProcesso);

            TOIndicadoresBle toProcessoOnboardingClienteRetorno = new TOIndicadoresBle();
            if (toEstado.AtividadeAtualExecutar != null)
            {
                toProcessoOnboardingClienteRetorno = Conversor.DeserializarJsonParaTO<TOIndicadoresBle>(toEstado.AtividadeAtualExecutar.DadosContextoAtividade);
            }

            return toProcessoOnboardingClienteRetorno;
        }

        internal virtual TOBpmEstadoInstanciaProcesso BuscarProcessoBpm(Int32 idProcesso)
        {
            return Infra.Produto.ProcessoExecucaoBpm.ObterInstanciaExistente(idProcesso);
        }
        #endregion

        #region METODOS PRIVADOS
        ///<summary>Rotina para gravar LOG dos clientes</summary>
        ///<param name="totConcluidos">Total de Clientes Registrados</param>
        ///<param name="totPendentes">Total de Clientes Pendentes</param>
        ///<param name="lstRegistro">Lista de retorno do registro de clientes</param>
        ///<param name="lstSemProc">Lista de clientes com processo NAO ENCONTRADO</param>
        private void BvkRelatorioReducao(Int32 totConcluidos, Int32 totPendentes, String lstRegistro, String lstSemProc)
        {
            String chaveLog = "Blessexn_Relatorio_Reducao_Bvk";
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            String informacao = String.Empty;
            Int16 maskItens = 6;
            StringBuilder informacaoConcatenada = new StringBuilder();

            #region GRAVA_LOG_HTT
            String sLogHTT = String.Empty;
            if (sGravaLogHTT == "SIM")
            {
                sLogHTT = "«";
            }
            #endregion

            String[] quebra = { "<quebra>" };
            String[] oRegistros = lstRegistro.Split(quebra, System.StringSplitOptions.None);
            Int32 totClientes = oRegistros.Length - 1;
            Int32 contConcluidos = 0;
            Int32 contPendentes = 0;

            String[] oSemProc = lstSemProc.Split(quebra, System.StringSplitOptions.None);
            Int32 totSemProc = oSemProc.Length - 1;

            informacao = "==========================================";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n")); // Gambia master para formatar corretamente, culpa da infra

            #region RELATORIO - CONCLUIDOS
            informacao = "RELATORIO BLEPDLA - " + totConcluidos.ToString().PadLeft(maskItens, '0') + " CONCLUIDOS";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));

            for (Int32 item = 1; item <= totClientes; item++)
            {
                String[] oDados = oRegistros[item - 1].Split(';');
                String cliente = oDados[0];
                String situacao = oDados[1];
                String codRet = oDados[2];
                String mensagem = oDados[3].ToUpper();
                if (situacao == "C")
                {
                    contConcluidos++;
                    if (contConcluidos == 1)
                    {
                        informacao = "------------------------------------------";
                        rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                        informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
                    }
                    informacao = "CLIENTE " + contConcluidos.ToString().PadLeft(maskItens, '0') + "='" + cliente + "'";
                    rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                    informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
                }
            }
            #endregion

            informacao = "==========================================";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));

            #region RELATORIO - PENDENTES
            informacao = "RELATORIO BLEPDLA - " + totPendentes.ToString().PadLeft(maskItens, '0') + " PENDENTES";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));

            for (Int32 item = 1; item <= totClientes; item++)
            {
                String[] oDados = oRegistros[item - 1].Split(';');
                String cliente = oDados[0];
                String situacao = oDados[1];
                String codRet = oDados[2];
                String mensagem = oDados[3].ToUpper();
                if (situacao == "P")
                {
                    contPendentes++;
                    if (contPendentes == 1)
                    {
                        informacao = "------------------------------------------";
                        rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                        informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
                    }
                    informacao = "CLIENTE " + contPendentes.ToString().PadLeft(maskItens, '0') + "='" + cliente + "'";
                    informacao = informacao + ". MOTIVO: " + mensagem;
                    rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                    informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
                }
            }
            #endregion

            informacao = "==========================================";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));

            #region RELATORIO - NAO ENCONTRADOS
            informacao = "RELATORIO BLEPDLA - " + totSemProc.ToString().PadLeft(maskItens, '0') + " NÃO ENCONTRADOS";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));

            for (Int32 contSemProc = 1; contSemProc <= totSemProc; contSemProc++)
            {
                if (contSemProc == 1)
                {
                    informacao = "------------------------------------------";
                    rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                    informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
                }
                String cliente = oSemProc[contSemProc - 1];
                informacao = "CLIENTE " + contSemProc.ToString().PadLeft(maskItens, '0') + "='" + cliente + "'";
                rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
                informacaoConcatenada.Append(String.Concat(informacao, "                            \n"));
            }
            #endregion

            informacao = "==========================================";
            rnGenericas.GravaPonto(chaveLog, sLogHTT + informacao);
            informacaoConcatenada.Append(String.Concat(informacao));

            TOEnviarEmail toEnviarEmail = new TOEnviarEmail();
            toEnviarEmail.Destinatarios = "CREDITO GESTAO LIMITES";
            toEnviarEmail.DestinatariosDesenv = "CREDITO GESTAO LIMITES; B35594;";
            toEnviarEmail.Titulo = "BLEPDLA-RELATORIO REDUCAO MASSIFICADA BLE-PF";
            toEnviarEmail.Mensagem = informacaoConcatenada.ToString();

            var retorno = rnGenericas.EnviarEmail(toEnviarEmail);
            if (!retorno.OK)
            {
                Referencia referencia = new Referencia(30, this.Infra.Usuario.Matricula.ToString().Trim().ToUpper());
                TOLogEvento toLogEvento = new TOLogEvento();
                toLogEvento.CodigoMensagem = "BLE-00088"; //Erro não previsto.
                toLogEvento.Referencia = referencia;
                toLogEvento.ComplementoMensagem.Add("E-MAIL", string.Concat("Erro ao enviar e-mail para gestor. Informacao do e-mail =", informacaoConcatenada.ToString()));
                this.Infra.Auditoria.LogarEvento(toLogEvento);
            }
        }

        ///<summary>Rotina para converter data hora BVK para char</summary>
        ///<param name="sDataBvk">Data BVK</param>
        ///<returns>Retorna data com 26 caracteres</returns>
        private String BvkConverterData(String sDataBvk)
        {
            String ano = sDataBvk.Substring(0, 4);
            String mes = sDataBvk.Substring(4, 2);
            String dia = sDataBvk.Substring(6, 2);
            String hora = sDataBvk.Substring(8, 2);
            String minuto = sDataBvk.Substring(10, 2);
            String segundos = sDataBvk.Substring(12, 2);
            String milesimos = String.Concat(sDataBvk.Substring(14, 3), "000");
            String dthrConvertida = String.Concat(ano, "-", mes, "-", dia, "-",
                hora, ".", minuto, ".", segundos, ".", milesimos);
            return dthrConvertida;
        }

        /// <summary></summary>
        /// <param name="sGravaLogHTT"></param>
        /// <param name="sCodCliente"></param>
        /// <param name="codPoliticaBov"></param>
        /// <returns></returns>
        private Retorno<Int16> BovAtualizaCodPoliticaCliProc(String sGravaLogHTT, String sCodCliente, Decimal codPoliticaBov)
        {
            String sNomeRotina = "BovAtualizaCodPoliticaCliProc";
            String sChaveLog = "Blessexn_BovAtualizar_CodPolitica_CliProc";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                Comunicacao rnComunicacao = this.Infra.InstanciarRN<Comunicacao>();
                LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<LimiteNegociado>();
                #endregion

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio", sPontoPrograma);
                TOClienteProcBya toClienteProcBya = PopularTOClienteProcBya(sCodCliente);
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteProcessoObterUltAtual" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<TOClienteProcBya> retByaClienteObter = rnComunicacao.ByaClienteProcessoObterUltAtual(toClienteProcBya);
                if (!retByaClienteObter.OK)
                {
                    return this.Infra.RetornarFalha<Int16>(retByaClienteObter.Mensagem);
                }
                sPontoPrograma = "20";
                toClienteProcBya = retByaClienteObter.Dados;
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);

                DateTime ultAtualizacao = DateTime.Today;
                Retorno<DateTime> retConverterToDateTime = rnGenericas.ConverterDtHrStringToDateTime(toClienteProcBya.CharUltAtualizacao);
                if (retConverterToDateTime.OK)
                {
                    ultAtualizacao = retConverterToDateTime.Dados;
                }

                TOClienteProcBya toAlterar = PopularTOClienteProcBya(sCodCliente);
                toAlterar.CodProcesso = toClienteProcBya.CodProcesso;
                toAlterar.UltAtualizacao = ultAtualizacao;
                toAlterar.CodPoliticaBov = codPoliticaBov;
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toAlterar);
                sPontoPrograma = "30";
                pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteProcessoAlterarUltAtual" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<int> retByaClienteAlterar = rnComunicacao.ByaClienteProcessoAlterarUltAtual(toAlterar);
                if (!retByaClienteAlterar.OK)
                {
                    return this.Infra.RetornarFalha<Int16>(retByaClienteAlterar.Mensagem);
                }
                sPontoPrograma = "40";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}", pontoChamada[1]), sPontoPrograma);
                sPontoPrograma = "50";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso<Int16>(1, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Int16>(ex);
            }
        }

        /// <summary></summary>
        /// <param name="sGravaLogHTT"></param>
        /// <param name="dadosCliente"></param>
        /// <param name="codRet"></param>
        /// <param name="toBovProposta"></param>
        /// <returns></returns>
        private Retorno<Boolean> BovRetornoMensagem(String sGravaLogHTT, String[] dadosCliente, Int32 codRet, TOBovProposta toBovProposta)
        {
            String sNomeRotina = "BovRetornoMensagem";
            String sChaveLog = "Blessexn_Bov_Retorno_Mensagem";
            RotinasGenericas rnGenericas = this.Infra.InstanciarRN<RotinasGenericas>();
            try
            {
                #region VARIAVEIS AUXILIARES
                if (sGravaLogHTT == "SIM")
                {
                    sLogHTT = "«";
                }
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: Início. codRet='" + codRet + "'", "10");

                switch (codRet)
                {
                    case 33:
                        {
                            String cpf = Convert.ToInt64(dadosCliente[0]).ToString(@"000\.000\.000\-00");
                            String perfil = dadosCliente[1].PadLeft(4, '0');
                            String risco = dadosCliente[2].PadLeft(2, '0');
                            string[] oArgumentos = { cpf, perfil, risco };
                            return this.Infra.RetornarFalha<Boolean>(new MensagensBLE(
                                Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.FalhaBrmPolitica, oArgumentos));
                        }
                    case 36:
                        {
                            Int32 totRestricoes = 0;
                            List<TOBrmTipoRestricao> lstRestricoes = new List<TOBrmTipoRestricao>();
                            if (toBovProposta.ListaRestricoes.FoiSetado)
                            {
                                lstRestricoes = toBovProposta.ListaRestricoes;
                                totRestricoes = lstRestricoes.Count;
                            }
                            if (totRestricoes > 0)
                            {
                                String sMensagem = String.Empty;
                                foreach (TOBrmTipoRestricao toBrmTipoRestricao in lstRestricoes)
                                {
                                    sMensagem = String.Concat(sMensagem, "|",
                                        toBrmTipoRestricao.CodRestricao, " - ", toBrmTipoRestricao.DescRestricao);
                                }
                                string[] oArgumentos = { sMensagem };
                                return this.Infra.RetornarFalha<Boolean>(new MensagensBLE(
                                    Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.FalhaBrmRestricoes, oArgumentos));
                            }
                            break;
                        }
                    default:
                        break;
                }
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada_BOV: Fim", "20");
                return this.Infra.RetornarSucesso<Boolean>(true, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }

        /// <summary></summary>
        /// <param name="codCliente"></param>
        /// <returns></returns>
        private TOClienteProcBya PopularTOClienteProcBya(String codCliente)
        {
            codCliente = codCliente.PadLeft(11, '0');
            Int32 numCliente = Convert.ToInt32(codCliente.Substring(0, 9));
            Int16 ncCliente = Convert.ToInt16(codCliente.Substring(9, 2));
            TOClienteProcBya toClienteProcBya = new TOClienteProcBya();
            toClienteProcBya.NumCliente = numCliente;
            toClienteProcBya.Num2Cliente = 0;
            toClienteProcBya.NcCliente = ncCliente;
            toClienteProcBya.TipoPessoa = TiposPessoa.Fisica;
            return toClienteProcBya;
        }

        /// <summary></summary>
        /// <param name="sCodCliente"></param>
        /// <param name="sGravaLogHTT"></param>
        /// <returns></returns>
        private TOBovProposta PopularTOChamadaBov(String sCodCliente, String sGravaLogHTT)
        {
            TOBovProposta toBovProposta = new TOBovProposta();
            toBovProposta.CpfCnpjCliente = Convert.ToDecimal(sCodCliente);
            toBovProposta.CodCanal = 20;
            toBovProposta.TipoPessoa = TiposPessoa.Fisica;
            toBovProposta.CodContaBib = "32100081";
            toBovProposta.SistemaOrigem = "BLE";
            toBovProposta.IndCalcularRisco = SimNao.Sim;
            toBovProposta.GravaLogHTT = sGravaLogHTT;
            return toBovProposta;
        }

        /// <summary>PopularTOChamadaBrm</summary>
        /// <param name="sCodCliente">codigo cliente</param>
        /// <param name="sGravaLogHTT">gravar LOG</param>
        /// <returns>Retorna TO</returns>
        private TOBrmCalcRiscoCliente PopularTOChamadaBrm(String sCodCliente, String sGravaLogHTT)
        {
            TOBrmCalcRiscoCliente toBrmCalcRiscoCliente = new TOBrmCalcRiscoCliente();
            toBrmCalcRiscoCliente.CodCliente = sCodCliente;
            toBrmCalcRiscoCliente.TipoPessoa = TiposPessoa.Fisica;
            toBrmCalcRiscoCliente.Produto = "32100081";
            toBrmCalcRiscoCliente.SistOrigem = "BLE";
            toBrmCalcRiscoCliente.NovaSolicita = SimNao.Sim;
            toBrmCalcRiscoCliente.GravaLogHTT = sGravaLogHTT;
            return toBrmCalcRiscoCliente;
        }

        /// <summary>PopularTORetornoBov</summary>
        /// <param name="toBov">Transfer Object dos dados</param>
        /// <returns>Retorna objeto populado</returns>
        private TOCalculoPerfilRisco PopularTORetornoBov(TOBovProposta toBov)
        {
            TOBovRiscoPerfil toBovRiscoPerfil = toBov.RiscoPerfil;
            TOCalculoPerfilRisco toCalculoPerfilRisco = new TOCalculoPerfilRisco();
            toCalculoPerfilRisco.CodTpPerfil = Convert.ToInt32(toBovRiscoPerfil.PerfilCliente);
            toCalculoPerfilRisco.ClassificRisco = Convert.ToInt16(toBovRiscoPerfil.ClassificRisco);
            toCalculoPerfilRisco.LimiteCalculado = Convert.ToDecimal(toBovRiscoPerfil.LimiteCalculado);
            toCalculoPerfilRisco.LimiteMax = Convert.ToDecimal(toBovRiscoPerfil.LimiteMax);
            toCalculoPerfilRisco.LimiteMin = Convert.ToDecimal(toBovRiscoPerfil.LimiteMin);
            toCalculoPerfilRisco.TipoCalcLim = Convert.ToString(toBovRiscoPerfil.TipoCalcLim);
            toCalculoPerfilRisco.DataHoraBrm = toBovRiscoPerfil.DataHoraGeracao;
            toCalculoPerfilRisco.IndCliEsp = toBovRiscoPerfil.IndCliEspecial;
            toCalculoPerfilRisco.TipoModelo = '0';
            toCalculoPerfilRisco.LimiteCartao = toBovRiscoPerfil.LimiteCartao;
            toCalculoPerfilRisco.LgCtCalculado = toBovRiscoPerfil.LimiteCartao;
            toCalculoPerfilRisco.LgCtMaxCalc = toBovRiscoPerfil.LimiteCartao;
            if (toBovRiscoPerfil.Limite_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Limite_Prospeccao = toBovRiscoPerfil.Limite_Prospeccao;
            }
            if (toBovRiscoPerfil.Risco_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Risco_Prospeccao = toBovRiscoPerfil.Risco_Prospeccao;
            }
            if (toBovRiscoPerfil.Perfil_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Perfil_Prospeccao = toBovRiscoPerfil.Perfil_Prospeccao;
            }
            if (toBovRiscoPerfil.Lim_Max_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Lim_Max_Prospeccao = toBovRiscoPerfil.Lim_Max_Prospeccao;
            }
            if (toBovRiscoPerfil.Lim_Min_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Lim_Min_Prospeccao = toBovRiscoPerfil.Lim_Min_Prospeccao;
            }
            return toCalculoPerfilRisco;
        }

        /// <summary></summary>
        /// <param name="toBrm"></param>
        /// <returns></returns>
        private TOCalculoPerfilRisco PopularTORetornoBrm(TOBrmCalcRiscoCliente toBrm)
        {
            TOCalculoPerfilRisco toCalculoPerfilRisco = new TOCalculoPerfilRisco();
            toCalculoPerfilRisco.CodTpPerfil = Convert.ToInt32(toBrm.Perfil_Cliente);
            toCalculoPerfilRisco.ClassificRisco = Convert.ToInt16(toBrm.Classific_Risco);
            toCalculoPerfilRisco.LimiteCalculado = Convert.ToDecimal(toBrm.Limite_Calculado);
            toCalculoPerfilRisco.LimiteMax = Convert.ToDecimal(toBrm.Limite_Max);
            toCalculoPerfilRisco.LimiteMin = Convert.ToDecimal(toBrm.Limite_Min);
            toCalculoPerfilRisco.TipoCalcLim = toBrm.Tipo_Calc_Lim;
            toCalculoPerfilRisco.DataHoraBrm = toBrm.DtHrGeracaoBrm;
            toCalculoPerfilRisco.IndCliEsp = toBrm.Ind_Cli_Esp;
            toCalculoPerfilRisco.TipoModelo = toBrm.Tipo_Modelo;
            toCalculoPerfilRisco.LimiteCartao = Convert.ToDecimal(toBrm.Limite_Cartao);
            toCalculoPerfilRisco.LgCtCalculado = Convert.ToDecimal(toBrm.Limite_Cartao);
            toCalculoPerfilRisco.LgCtMaxCalc = Convert.ToDecimal(toBrm.Limite_Cartao);
            if (toBrm.Limite_Especial.FoiSetado)
            {
                toCalculoPerfilRisco.Limite_Especial = toBrm.Limite_Especial;
            }
            if (toBrm.Limite_Especial_Max.FoiSetado)
            {
                toCalculoPerfilRisco.Limite_Especial_Max = toBrm.Limite_Especial_Max;
            }
            if (toBrm.Ind_Imped_Ocorrencia.FoiSetado)
            {
                toCalculoPerfilRisco.Ind_Imped_Ocorrencia = toBrm.Ind_Imped_Ocorrencia;
            }
            if (toBrm.Ind_Imped_Cadastro.FoiSetado)
            {
                toCalculoPerfilRisco.Ind_Imped_Cadastro = toBrm.Ind_Imped_Cadastro;
            }
            if (toBrm.Limite_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Limite_Prospeccao = toBrm.Limite_Prospeccao;
            }
            if (toBrm.Risco_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Risco_Prospeccao = toBrm.Risco_Prospeccao;
            }
            if (toBrm.Perfil_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Perfil_Prospeccao = toBrm.Perfil_Prospeccao;
            }
            if (toBrm.Lim_Max_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Lim_Max_Prospeccao = toBrm.Lim_Max_Prospeccao;
            }
            if (toBrm.Lim_Min_Prospeccao.FoiSetado)
            {
                toCalculoPerfilRisco.Lim_Min_Prospeccao = toBrm.Lim_Min_Prospeccao;
            }
            return toCalculoPerfilRisco;
        }

        ///<summary>PopularInfoCliente</summary>
        ///<param name="toProcesso">Dados do Processo</param>
        ///<returns>Retorna TO</returns>
        private String PopularInfoCliente(TOClienteProcBya toProcesso)
        {
            String infoCliente = String.Empty;
            infoCliente = infoCliente + toProcesso.SequenciaProc.ToString() + ";";
            infoCliente = infoCliente + toProcesso.NroDias.ToString() + ";";
            infoCliente = infoCliente + toProcesso.NomeCliente.ToString().Trim() + ";";
            infoCliente = infoCliente + toProcesso.AgenciaOperador.ToString() + ";";
            infoCliente = infoCliente + toProcesso.ClassificRisco.ToString() + ";";
            infoCliente = infoCliente + toProcesso.CodContaMae.ToString() + ";";
            infoCliente = infoCliente + toProcesso.LimiteCalculado.ToString() + ";";
            infoCliente = infoCliente + toProcesso.LimiteMaxCalc.ToString() + ";";
            infoCliente = infoCliente + toProcesso.LimiteMinCalc.ToString() + ";";
            infoCliente = infoCliente + toProcesso.AgeContaCorr.ToString() + ";";
            infoCliente = infoCliente + toProcesso.EspContaCorr.ToString() + ";";
            infoCliente = infoCliente + toProcesso.CtaContaCorr.ToString() + ";";
            infoCliente = infoCliente + toProcesso.TipoCalcLimite.ToString() + ";";
            infoCliente = infoCliente + toProcesso.DthrGravRisco.ToString() + ";";
            return infoCliente;
        }
        #endregion
    }
}
