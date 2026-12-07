/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Relatorios;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using System;
using System.Collections.Generic;
using System.Text;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using Bergs.Ble.Blesmsxn;
using Bergs.Pwx.Pwxoiexn.MM3;
using System.IO;
using System.Security.Cryptography;

namespace Bergs.Ble.Blesmpxn
{
    /// <summary>Classe que possui as regras de negócio para o acesso da tabela LIMITE_NEGOCIADO da base de dados BLE.</summary>
    public class TermoBjp : AplicacaoRegraNegocio
    {
        String sGravaLogHTT = "NAO";
        String sLogHTT = String.Empty;
        String sCssIdBxf = String.Empty;

        #region VARIAVEIS GLOBAIS
        string[] pontoChamada;
        TOGravaLogBle toGravaLogBle = new TOGravaLogBle();
        TOGravaBTR toGravaBTR = new TOGravaBTR();
        TOGravaLogBleBtr toGravaLogBleBtr = new TOGravaLogBleBtr();

        String sMensagem = String.Empty;
        String sIdentificador = String.Empty;

        String sNumCliente = String.Empty;
        String sNcCliente = String.Empty;
        String sCodCliente = String.Empty;
        #endregion

        #region MÉTODOS PÚBLICOS
        /// <summary>Rotina quando operador clicar no botão INICIAR CONCESSÃO (tela de filtro).</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados da concessão de limites PF</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMixProdutosPF> CarregarDados(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "TermoBjp";
            String sChaveLog = "Blesmpxn_TermoBjp_Carregar_Dados";
            String sPontoPrograma = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVES LOCAIS
                Blesmpxn.Rotinas rnRotinas = this.Infra.InstanciarRN<Blesmpxn.Rotinas>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                Blesplxn.ProdutoLimNegoc rnProdutoLimNegoc = this.Infra.InstanciarRN<Blesplxn.ProdutoLimNegoc>();
                String sXMLDados = String.Empty;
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
                #endregion

                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF), sPontoPrograma);

                #region BYA.CLIENTE_PROCESSO - OBTER
                TOClienteProcBya toClienteProcBya = this.PopularTOClienteProcBya(toMixProdutosPF);
                sXMLDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoObterUltAtual=" + sXMLDados, sPontoPrograma);
                Retorno<TOClienteProcBya> retCliProcObter = rnComunicacao.ByaClienteProcessoObterUltAtual(toClienteProcBya);
                if (!retCliProcObter.OK)
                {
                    sPontoPrograma = "20";
                    sMensagem = retCliProcObter.Mensagem.ParaOperador;
                    sIdentificador = retCliProcObter.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesexxn.ByaClienteProcessoObterUltAtual. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Blesexxn.ByaClienteProcessoObterUltAtual" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "30";
                toClienteProcBya = retCliProcObter.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoObterUltAtual=" + Conversor.Serializar<TOClienteProcBya>(toClienteProcBya), sPontoPrograma);
                toMixProdutosPF.ClienteProcBya = toClienteProcBya;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                TOLimiteNegociado toLimiteNegociado = new TOLimiteNegociado();
                toLimiteNegociado.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                toLimiteNegociado.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                toLimiteNegociado.TipoPessoa = toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao();
                toLimiteNegociado.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc.LerConteudoOuPadrao();
                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);

                sPontoPrograma = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Obter=" + sXMLDados, sPontoPrograma);
                Retorno<TOLimiteNegociado> retLimiteNegoc = rnLimiteNegociado.Obter(toLimiteNegociado);
                if (!retLimiteNegoc.OK)
                {
                    sPontoPrograma = "50";
                    sMensagem = retLimiteNegoc.Mensagem.ParaOperador;
                    sIdentificador = retLimiteNegoc.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleslnxn.Obter. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Bleslnxn.Obter" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "60";
                toLimiteNegociado = retLimiteNegoc.Dados;
                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Obter=" + sXMLDados, sPontoPrograma);
                toMixProdutosPF.LimiteNegociado = toLimiteNegociado;
                #endregion

                #region BYA.CLIENTE_CAMPO - LISTAR
                TOClienteCampoBya toClienteCampoBya = this.PopularTOClienteCampoBya(toMixProdutosPF);
                toClienteCampoBya.CodProdCred = 1;
                sXMLDados = Conversor.Serializar<TOClienteCampoBya>(toClienteCampoBya);
                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteCampoListar=" + sXMLDados, sPontoPrograma);
                Retorno<List<TOClienteCampoBya>> retByaListar = rnComunicacao.ByaClienteCampoListar(toClienteCampoBya);
                if (!retByaListar.OK)
                {
                    sPontoPrograma = "80";
                    sMensagem = retByaListar.Mensagem.ParaOperador;
                    sIdentificador = retByaListar.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesexxn.ByaClienteCampoListar. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Blesexxn.ByaClienteCampoListar" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                List<TOClienteCampoBya> listaCampos = retByaListar.Dados;
                sPontoPrograma = "90";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteCampoListar", sPontoPrograma);
                String codPlanoAtual = String.Empty;
                String codPlanoSolicitado = String.Empty;
                toMixProdutosPF.IndTrocaTEB = "N";
                foreach (TOClienteCampoBya toCampos in listaCampos)
                {
                    if (toCampos.CodSeqCampo.Equals(149))
                    {
                        codPlanoAtual = toCampos.Conteudo.ToString().Trim();
                    }
                    if (toCampos.CodSeqCampo.Equals(150))
                    {
                        codPlanoSolicitado = toCampos.Conteudo.ToString().Trim();
                    }
                }
                if (!codPlanoAtual.Equals(codPlanoSolicitado))
                {
                    toMixProdutosPF.IndTrocaTEB = "S";
                }
                sPontoPrograma = "100";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "codPlanoAtual='" + codPlanoAtual + "', codPlanoSolicitado='" + codPlanoSolicitado + "', IndTrocaTEB='" + toMixProdutosPF.IndTrocaTEB + "'", sPontoPrograma);
                #endregion

                sPontoPrograma = "110";
                sXMLDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim=" + sXMLDados, sPontoPrograma);
                return this.Infra.RetornarSucesso(toMixProdutosPF, new OperacaoRealizadaMensagem(""));
            }
            catch (Exception ex)
            {
                sMensagem = "Exception. InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", PontoPrograma=" + sPontoPrograma;
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP003", "Exception", sMensagem);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + sMensagem, sPontoPrograma);
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Rotina quando operador clicar no botão INICIAR CONCESSÃO (tela de filtro).</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados da concessão de limites PF</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMixProdutosPF> ImprimirContrato(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "ImprimirContrato";
            String sChaveLog = "Blesmpxn_TermoBjp_Imprimir_Contrato";
            String sPontoPrograma = String.Empty;
            Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVES LOCAIS
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                String sXMLDados = String.Empty;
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
                #endregion

                sPontoPrograma = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF), sPontoPrograma);

                #region BYA.CLIENTE_PROCESSO - OBTER
                TOClienteProcBya toClienteProcBya = this.PopularTOClienteProcBya(toMixProdutosPF);
                sXMLDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                sPontoPrograma = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteProcessoObterUltAtual=" + sXMLDados, sPontoPrograma);
                Retorno<TOClienteProcBya> retCliProcObter = rnComunicacao.ByaClienteProcessoObterUltAtual(toClienteProcBya);
                if (!retCliProcObter.OK)
                {
                    sMensagem = retCliProcObter.Mensagem.ParaOperador;
                    sIdentificador = retCliProcObter.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesexxn.ByaClienteProcessoObterUltAtual. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Blesexxn.ByaClienteProcessoObterUltAtual" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "20";
                toClienteProcBya = retCliProcObter.Dados;
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteProcessoObterUltAtual=" + Conversor.Serializar<TOClienteProcBya>(toClienteProcBya), sPontoPrograma);
                toMixProdutosPF.ClienteProcBya = toClienteProcBya;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                TOLimiteNegociado toObterLimNegoc = new TOLimiteNegociado();
                toObterLimNegoc.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                toObterLimNegoc.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                toObterLimNegoc.TipoPessoa = toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao();
                toObterLimNegoc.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc.LerConteudoOuPadrao();
                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toObterLimNegoc);

                sPontoPrograma = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Obter=" + sXMLDados, sPontoPrograma);
                Retorno<TOLimiteNegociado> retLimiteNegoc = rnLimiteNegociado.Obter(toObterLimNegoc);
                if (!retLimiteNegoc.OK)
                {
                    sMensagem = retLimiteNegoc.Mensagem.ParaOperador;
                    sIdentificador = retLimiteNegoc.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleslnxn.Obter. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Bleslnxn.Obter" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Obter", sPontoPrograma);
                #endregion

                #region IMPRIMIR_CONTRATO_BJP
                TOBjpContrato toBjpContrato = this.PopularTOBjpContrato(retLimiteNegoc.Dados);
                toBjpContrato.GravaLogHTT = sGravaLogHTT;
                sXMLDados = Conversor.Serializar<TOBjpContrato>(toBjpContrato);

                sPontoPrograma = "50";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesrgxn.BjpImprimirContrato=" + sXMLDados, sPontoPrograma);
                Retorno<String> bjpImprimirContrato = rnRotinasGenericas.BjpImprimirContrato(toBjpContrato);
                if (!bjpImprimirContrato.OK)
                {
                    sMensagem = bjpImprimirContrato.Mensagem.ParaOperador;
                    sIdentificador = bjpImprimirContrato.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Blesrgxn.BjpImprimirContrato. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Blesrgxn.BjpImprimirContrato" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesrgxn.BjpImprimirContrato=" + bjpImprimirContrato.Dados, sPontoPrograma);
                toMixProdutosPF.StringBJP = bjpImprimirContrato.Dados;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                sXMLDados = Conversor.Serializar<TOLimiteNegociado>(toObterLimNegoc);

                sPontoPrograma = "50";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Obter=" + sXMLDados, sPontoPrograma);
                retLimiteNegoc = rnLimiteNegociado.Obter(toObterLimNegoc);
                if (!retLimiteNegoc.OK)
                {
                    sMensagem = retLimiteNegoc.Mensagem.ParaOperador;
                    sIdentificador = retLimiteNegoc.Mensagem.Identificador;
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Falha Bleslnxn.Obter. Mensagem='" + sMensagem + "', Identificador='" + sIdentificador + "'", sPontoPrograma);
                    string[] oArgumentos = { sMensagem, sIdentificador, sChaveLog, sPontoPrograma, "Bleslnxn.Obter" };
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Obter", sPontoPrograma);
                toMixProdutosPF.LimiteNegociado = retLimiteNegoc.Dados;
                #endregion

                sPontoPrograma = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(toMixProdutosPF, new OperacaoRealizadaMensagem(""));
            }
            catch (Exception ex)
            {
                sMensagem = "Exception. InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", PontoPrograma=" + sPontoPrograma;
                rnRotinasGenericas.GravaBTR(sCodCliente, "BLE-MP003", "Exception", sMensagem);
                rnRotinasGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + sMensagem, sPontoPrograma);
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Prepara os dados da concessao Mix PF para o Termo Unico do BCG.</summary>
        /// <param name="toMixProdutosPF">Dados da concessao de limites PF.</param>
        /// <returns>Dados do processo BYA e da proposta vinculada, ou falha da consulta.</returns>
        public virtual Retorno<TOMixProdutosPF> PrepararConcessaoTermoUnico(TOMixProdutosPF toMixProdutosPF)
        {
            try
            {
                if (toMixProdutosPF == null)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("MIX_PRODUTOS_PF"));
                }
                if (!toMixProdutosPF.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toMixProdutosPF.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toMixProdutosPF.NcCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("NC_CLIENTE"));
                }
                if (!toMixProdutosPF.TipoPessoa.FoiSetado ||
                    toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao() != TiposPessoa.Fisica)
                {
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new CampoObrigatorioMensagem("TIPO_PESSOA_FISICA"));
                }

                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                TOClienteProcBya filtroProcesso = this.PopularTOClienteProcBya(toMixProdutosPF);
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
                    NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao(),
                    Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao(),
                    TipoPessoa = toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao(),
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

                toMixProdutosPF.ClienteProcBya = processo.Dados;
                toMixProdutosPF.LimiteNegociado = proposta.Dados;
                toMixProdutosPF.StringBJP = String.Empty;
                return this.Infra.RetornarSucesso(toMixProdutosPF, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Rotina quando operador clicar no botão INICIAR CONCESSÃO (tela de filtro).</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados da concessão de limites PF</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<TOMixProdutosPF> ImprimirTermoBxf(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "ImprimirTermoBxf";
            String sChaveLog = "Blesmpxn_TermoBjp_Imprimir_BXF";
            String sPontoPrograma = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVES LOCAIS
                Blesmpxn.Rotinas rnRotinas = this.Infra.InstanciarRN<Blesmpxn.Rotinas>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Blesxfxn.ComunicaBxf rnComunicaBxf = this.Infra.InstanciarRN<Blesxfxn.ComunicaBxf>();
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                String sXmlDados = String.Empty;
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
                #endregion

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF), sPontoPrograma);

                #region BYA.CLIENTE_PROCESSO - OBTER
                TOClienteProcBya toClienteProcBya = this.PopularTOClienteProcBya(toMixProdutosPF);
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteProcessoObterUltAtual" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<TOClienteProcBya> retCliProcObter = rnComunicacao.ByaClienteProcessoObterUltAtual(toClienteProcBya);
                if (!retCliProcObter.OK)
                {
                    //{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]
                    string[] logBle = { retCliProcObter.Mensagem.ParaOperador, retCliProcObter.Mensagem.Identificador, sChaveLog, pontoChamada[0], pontoChamada[1] };
                    toGravaLogBle = this.PopularTOGravaLogBle(logBle);
                    TOGravaLogBleBtr toLog = this.PopularTOGravaLogBleBtr(true, false, toGravaLogBle, toGravaBTR);
                    string[] oArgumentos = rnRotinas.Grava_LogBle_LogBtr(toLog);
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "20";
                toClienteProcBya = retCliProcObter.Dados;
                sXmlDados = Conversor.Serializar<TOClienteProcBya>(toClienteProcBya);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);
                toMixProdutosPF.ClienteProcBya = toClienteProcBya;

                sPontoPrograma = "25";
                sXmlDados = Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF);
                pontoChamada = new string[] { sPontoPrograma, "Blesmpxn.PopularTOBxfGerarDocTeb" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                TOBxfGerarDocTeb toBxfGerarDocTeb = this.PopularTOBxfGerarDocTeb(toMixProdutosPF);
                #endregion

                #region IMPRIMIR_CONTRATO_BXF
                sXmlDados = Conversor.Serializar<TOBxfGerarDocTeb>(toBxfGerarDocTeb);
                sPontoPrograma = "30";
                pontoChamada = new string[] { sPontoPrograma, "Blesxfxn.GerarDocumento" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<TOBxfDocumentoTeb> retGerarDocumento = rnComunicaBxf.GerarDocumento(toBxfGerarDocTeb);
                if (!retGerarDocumento.OK)
                {
                    //{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]
                    string[] logBle = { retGerarDocumento.Mensagem.ParaOperador, retGerarDocumento.Mensagem.Identificador, sChaveLog, pontoChamada[0], pontoChamada[1] };
                    toGravaLogBle = this.PopularTOGravaLogBle(logBle);
                    TOGravaLogBleBtr toLog = this.PopularTOGravaLogBleBtr(true, false, toGravaLogBle, toGravaBTR);
                    string[] oArgumentos = rnRotinas.Grava_LogBle_LogBtr(toLog);
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sCssIdBxf = retGerarDocumento.Dados.CssId;
                String sCssId = retGerarDocumento.Dados.CssId;
                String sIdContratoBxf = retGerarDocumento.Dados.ChaveBJP.ToString().Trim();
                sPontoPrograma = "35";
                pontoChamada = new string[] { sPontoPrograma, "Blesxfxn.GerarDocumento" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}. sCssIdBxf='{1}'", pontoChamada[1], sCssIdBxf), pontoChamada[0]);
                #endregion

                #region BYA.CLIENTE_CAMPO - INSERIR CSS_ID_BXF
                sPontoPrograma = "40";
                pontoChamada = new string[] { sPontoPrograma, "Blesmpxn.TermoBjp.InsertByaCliCampo" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<Boolean> retInserirClienteCampo = this.InsertByaCliCampo(1, 152, sCssId, toClienteProcBya);
                if (!retInserirClienteCampo.OK)
                {
                    //{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]
                    string[] logBle = { retInserirClienteCampo.Mensagem.ParaOperador, retInserirClienteCampo.Mensagem.Identificador, sChaveLog, pontoChamada[0], pontoChamada[1] };
                    toGravaLogBle = this.PopularTOGravaLogBle(logBle);
                    TOGravaLogBleBtr toLog = this.PopularTOGravaLogBleBtr(true, false, toGravaLogBle, toGravaBTR);
                    string[] oArgumentos = rnRotinas.Grava_LogBle_LogBtr(toLog);
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "50";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}", pontoChamada[1]), pontoChamada[0]);
                #endregion

                #region BLE.LIMITE_NEGOCIADO - OBTER
                TOLimiteNegociado toObter = new TOLimiteNegociado();
                toObter.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
                toObter.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
                toObter.TipoPessoa = toMixProdutosPF.TipoPessoa.LerConteudoOuPadrao();
                toObter.DthrNegociacaoLg = toClienteProcBya.DthrInicioProc.LerConteudoOuPadrao();
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toObter);

                sPontoPrograma = "80";
                pontoChamada = new string[] { sPontoPrograma, "Bleslnxn.Obter" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<TOLimiteNegociado> retLimiteNegoc = rnLimiteNegociado.Obter(toObter);
                if (!retLimiteNegoc.OK)
                {
                    //{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]
                    string[] logBle = { retLimiteNegoc.Mensagem.ParaOperador, retLimiteNegoc.Mensagem.Identificador, sChaveLog, pontoChamada[0], pontoChamada[1] };
                    toGravaLogBle = this.PopularTOGravaLogBle(logBle);
                    TOGravaLogBleBtr toLog = this.PopularTOGravaLogBleBtr(true, false, toGravaLogBle, toGravaBTR);
                    string[] oArgumentos = rnRotinas.Grava_LogBle_LogBtr(toLog);
                    return this.Infra.RetornarFalha<TOMixProdutosPF>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                sPontoPrograma = "90";
                TOLimiteNegociado toLimiteNegociado = retLimiteNegoc.Dados;
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toLimiteNegociado);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], sXmlDados), sPontoPrograma);
                toMixProdutosPF.LimiteNegociado = toLimiteNegociado;
                #endregion

                #region BLE.LIMITE_NEGOCIADO - ALTERAR
                TOLimiteNegociado toAlterar = toObter;
                toAlterar.UltAtualizacao = retLimiteNegoc.Dados.UltAtualizacao;
                toAlterar.IdContratoBxf = sIdContratoBxf;
                sXmlDados = Conversor.Serializar<TOLimiteNegociado>(toAlterar);

                using (EscopoTransacional escopo = this.Infra.CriarEscopoTransacional())
                {
                    sPontoPrograma = "100";
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Bleslnxn.Alterar=" + sXmlDados, sPontoPrograma);
                    Retorno<Int32> retAlterar = rnLimiteNegociado.Alterar(toAlterar);
                    if (!retAlterar.OK)
                    {
                        return this.Infra.RetornarFalha<TOMixProdutosPF>(retAlterar.Mensagem);
                    }
                    escopo.EfetivarTransacao();
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Bleslnxn.Alterar", sPontoPrograma);
                }
                #endregion

                toMixProdutosPF.StringBXF = retGerarDocumento.Dados.Caminho.ToString().Trim();
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);
                return this.Infra.RetornarSucesso(toMixProdutosPF, new OperacaoRealizadaMensagem(""));
            }
            catch (Exception ex)
            {
                sMensagem = "Exception. InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", PontoPrograma=" + sPontoPrograma;
                rnGenericas.GravaBTR(sCodCliente, "BLE-MP003", "Exception", sMensagem);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + sMensagem, sPontoPrograma);
                return this.Infra.TratarExcecao<TOMixProdutosPF>(ex);
            }
        }

        /// <summary>Rotina quando operador clicar no botão INICIAR CONCESSÃO (tela de filtro).</summary>
        /// <param name="toMixProdutosPF">Transfer Object de entrada referente aos dados da concessão de limites PF</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<String> GravarTermoBxf(TOMixProdutosPF toMixProdutosPF)
        {
            String sNomeRotina = "GravarTermoBxf";
            String sChaveLog = "Blesmpxn_TermoBjp_Gravar_BXF";
            String sPontoPrograma = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                #region VARIAVES LOCAIS
                Blesmpxn.Rotinas rnRotinas = this.Infra.InstanciarRN<Blesmpxn.Rotinas>();
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Blesxfxn.ComunicaBxf rnComunicaBxf = this.Infra.InstanciarRN<Blesxfxn.ComunicaBxf>();
                Bleslnxn.LimiteNegociado rnLimiteNegociado = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociado>();
                String sXmlDados = String.Empty;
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
                #endregion

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio=" + Conversor.Serializar<TOMixProdutosPF>(toMixProdutosPF), sPontoPrograma);

                #region IMPRIMIR_TERMO_BXF
                TOBxfGerarDocTeb toBxfGerarDocTeb = this.PopularTOBxfGerarDocTeb(toMixProdutosPF);
                sXmlDados = Conversor.Serializar<TOBxfGerarDocTeb>(toBxfGerarDocTeb);
                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Blesmpxn.ImprimirTermoBxf" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<TOMixProdutosPF> retImprimirTermo = this.ImprimirTermoBxf(toMixProdutosPF);
                if (!retImprimirTermo.OK)
                {
                    sPontoPrograma = "20";
                    //{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]
                    string[] logBle = { retImprimirTermo.Mensagem.ParaOperador, retImprimirTermo.Mensagem.Identificador, sChaveLog, pontoChamada[0], pontoChamada[1] };
                    toGravaLogBle = this.PopularTOGravaLogBle(logBle);
                    TOGravaLogBleBtr toLog = this.PopularTOGravaLogBleBtr(true, false, toGravaLogBle, toGravaBTR);
                    string[] oArgumentos = rnRotinas.Grava_LogBle_LogBtr(toLog);
                    return this.Infra.RetornarFalha<String>(new MensagensBLE(Bergs.Ble.Blesmsxn.MensagensBLE.IdsRN.ConcessaoBleFalha, oArgumentos));
                }
                #endregion

                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim. CSS_ID_BXF='" + sCssIdBxf + "'", sPontoPrograma);
                return this.Infra.RetornarSucesso<String>(sCssIdBxf, new OperacaoRealizadaMensagem(""));
            }
            catch (Exception ex)
            {
                sMensagem = "Exception. InnerException=" + ex.InnerException + ", StackTrace=" + ex.StackTrace + ", PontoPrograma=" + sPontoPrograma;
                rnGenericas.GravaBTR(sCodCliente, "BLE-MP003", "Exception", sMensagem);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + sMensagem, sPontoPrograma);
                return this.Infra.TratarExcecao<String>(ex);
            }
        }
        #endregion

        #region MÉTODOS PRIVADOS
        /// <summary>Rotina para incluir dados complementares da concessão em BYA.CLIENTE_CAMPO.</summary>
        ///<param name="codProdCred">COD_PROD_CRED para inserir na base</param>
        ///<param name="codSeqCampo">Código do campo a ser inserido</param>
        /// <param name="conteudo">Conteudo para inserir na base.</param>
        /// <param name="toClienteProcBya">Transfer Object contendo os campos da tabela BYA.CLIENTE_PROCESSO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        private Retorno<Boolean> InsertByaCliCampo(Int16 codProdCred, Int16 codSeqCampo, String conteudo, TOClienteProcBya toClienteProcBya)
        {
            String sNomeRotina = "InsertByaCliCampo";
            String sChaveLog = "Blesmpxn_TermoBjp_Insert_ByaCliCampo";
            String sPontoPrograma = String.Empty;
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Retorno<Int32> retIncluir = null;
                Boolean retorno = false;

                sPontoPrograma = "00";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Inicio. codSeqCampo='" + codSeqCampo + "', conteudo='" + conteudo + "'", sPontoPrograma);

                #region BYA.CLIENTE_CAMPO - CONTAR
                TOClienteCampoBya toClienteCampoBya = this.PopularTOClienteCampoBya(toClienteProcBya, codProdCred, codSeqCampo, conteudo, false);
                String sXmlDados = Conversor.Serializar<TOClienteCampoBya>(toClienteCampoBya);

                sPontoPrograma = "10";
                pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteCampoContar" };
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                Retorno<Int64> retCliCampoContar = rnComunicacao.ByaClienteCampoContar(toClienteCampoBya);
                if (!retCliCampoContar.OK)
                {
                    return this.Infra.RetornarFalha<Boolean>(retCliCampoContar.Mensagem);
                }
                sPontoPrograma = "20";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}='{1}'", pontoChamada[1], retCliCampoContar.Dados), pontoChamada[0]);
                if (retCliCampoContar.Dados > 0)
                {
                    sPontoPrograma = "30";
                    pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteCampoObter" };
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                    Retorno<TOClienteCampoBya> retCliCampoObter = rnComunicacao.ByaClienteCampoObter(toClienteCampoBya);
                    if (!retCliCampoObter.OK)
                    {
                        return this.Infra.RetornarFalha<Boolean>(retCliCampoObter.Mensagem);
                    }
                    sPontoPrograma = "40";
                    toClienteCampoBya = retCliCampoObter.Dados;
                    rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], retCliCampoObter.Dados), pontoChamada[0]);
                    if (toClienteCampoBya.Conteudo != conteudo)
                    {
                        sPontoPrograma = "50";
                        pontoChamada = new string[] { sPontoPrograma, "Blesexxn.ByaClienteCampoObter" };
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Chamada {0}={1}", pontoChamada[1], sXmlDados), pontoChamada[0]);
                        Retorno<Int32> retCliCampoExcluir = rnComunicacao.ByaClienteCampoExcluir(toClienteCampoBya);
                        if (!retCliCampoExcluir.OK)
                        {
                            return this.Infra.RetornarFalha<Boolean>(retCliCampoExcluir.Mensagem);
                        }
                        sPontoPrograma = "60";
                        rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + String.Format("Retorno {0}={1}", pontoChamada[1], retCliCampoExcluir.Dados), pontoChamada[0]);
                    }
                }
                #endregion

                #region BYA.CLIENTE_CAMPO - INCLUIR
                sPontoPrograma = "70";
                TOClienteCampoBya toIncluir = this.PopularTOClienteCampoBya(toClienteProcBya, codProdCred, codSeqCampo, conteudo, true);
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Chamada Blesexxn.ByaClienteCampoIncluir=" + Conversor.Serializar<TOClienteCampoBya>(toIncluir), sPontoPrograma);
                retIncluir = rnComunicacao.ByaClienteCampoIncluir(toIncluir);
                if (!retIncluir.OK)
                {
                    return this.Infra.RetornarFalha<Boolean>(retIncluir.Mensagem);
                }
                sPontoPrograma = "80";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Retorno Blesexxn.ByaClienteCampoIncluir", sPontoPrograma);
                #endregion

                sPontoPrograma = "90";
                rnGenericas.GravaLogBle(sChaveLog, sNomeRotina, sLogHTT + "Fim", sPontoPrograma);

                return this.Infra.RetornarSucesso(retorno, new OperacaoRealizadaMensagem());
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }

        /// <summary>Dados Tela</summary>
        ///<param name="toClienteProcBya">Transfer Object da tela de concessão</param>
        ///<param name="codProdCred">Produto a ser inserido</param>
        ///<param name="codSeqCampo">Código do campo a ser inserido</param>
        ///<param name="conteudo">Valor do campo a ser inserido</param>
        ///<param name="popular">Popular conteudo no TO</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOClienteCampoBya PopularTOClienteCampoBya(TOClienteProcBya toClienteProcBya, Int16 codProdCred, Int16 codSeqCampo, String conteudo, Boolean popular)
        {
            Blebtoxn.TOClienteCampoBya toClienteCampoBya = new Blebtoxn.TOClienteCampoBya();
            toClienteCampoBya.NumCliente = toClienteProcBya.NumCliente.LerConteudoOuPadrao();
            toClienteCampoBya.Num2Cliente = toClienteProcBya.Num2Cliente.LerConteudoOuPadrao();
            toClienteCampoBya.NcCliente = toClienteProcBya.NcCliente.LerConteudoOuPadrao();
            toClienteCampoBya.TipoPessoa = toClienteProcBya.TipoPessoa.LerConteudoOuPadrao();
            toClienteCampoBya.CodProdCred = codProdCred;
            toClienteCampoBya.CodSeqCampo = codSeqCampo;
            toClienteCampoBya.CodProcesso = 10;
            if (popular)
            {
                toClienteCampoBya.Conteudo = conteudo;
            }
            return toClienteCampoBya;
        }

        /// <summary>Dados Tela</summary>
        ///<param name="toMixProdutosPF">Transfer Object da tela de concessão</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOClienteCampoBya PopularTOClienteCampoBya(TOMixProdutosPF toMixProdutosPF)
        {
            Blebtoxn.TOClienteCampoBya toPopular = new Blebtoxn.TOClienteCampoBya();
            toPopular.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
            toPopular.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
            toPopular.TipoPessoa = TiposPessoa.Fisica;
            toPopular.CodProcesso = 10;
            return toPopular;
        }

        /// <summary>Dados Tela</summary>
        ///<param name="toMixProdutosPF">Transfer Object da tela de concessão</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOClienteProcBya PopularTOClienteProcBya(TOMixProdutosPF toMixProdutosPF)
        {
            Blebtoxn.TOClienteProcBya toPopular = new Blebtoxn.TOClienteProcBya();
            toPopular.NumCliente = toMixProdutosPF.NumCliente.LerConteudoOuPadrao();
            toPopular.Num2Cliente = toMixProdutosPF.Num2Cliente.LerConteudoOuPadrao();
            toPopular.NcCliente = toMixProdutosPF.NcCliente.LerConteudoOuPadrao();
            toPopular.TipoPessoa = TiposPessoa.Fisica;
            return toPopular;
        }

        /// <summary>Dados Tela</summary>
        ///<param name="toLimiteNegociado">Transfer Object da tela de concessão</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOBjpContrato PopularTOBjpContrato(TOLimiteNegociado toLimiteNegociado)
        {
            Blebtoxn.TOBjpContrato toBjpContrato = new Blebtoxn.TOBjpContrato();
            toBjpContrato.NumCliente = toLimiteNegociado.NumCliente.LerConteudoOuPadrao();
            toBjpContrato.Num2Cliente = toLimiteNegociado.Num2Cliente.LerConteudoOuPadrao();
            toBjpContrato.NcCliente = toLimiteNegociado.NcCliente.LerConteudoOuPadrao();
            toBjpContrato.DthrNegociacaoLg = toLimiteNegociado.DthrNegociacaoLg.LerConteudoOuPadrao();
            toBjpContrato.UltAtualizacao = toLimiteNegociado.UltAtualizacao.LerConteudoOuPadrao();
            toBjpContrato.TipoPessoa = TiposPessoa.Fisica;
            toBjpContrato.CodDoc = "CREMIXPF";
            toBjpContrato.IndReimpressao = "N";
            return toBjpContrato;
        }

        /// <summary>Dados Tela</summary>
        ///<param name="toMixProdutosPF">Transfer Object da tela de concessão</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOBxfGerarDocTeb PopularTOBxfGerarDocTeb(TOMixProdutosPF toMixProdutosPF)
        {
            Int16 ageContaCorr = 0;
            if (toMixProdutosPF.AgeContaCorr.FoiSetado)
            {
                ageContaCorr = toMixProdutosPF.AgeContaCorr.LerConteudoOuPadrao();
            }
            if (ageContaCorr == 0)
            {
                ageContaCorr = toMixProdutosPF.ClienteProcBya.LerConteudoOuPadrao().AgeContaCorr;
            }
            Int16 espContaCorr = 0;
            if (toMixProdutosPF.EspContaCorr.FoiSetado)
            {
                espContaCorr = toMixProdutosPF.EspContaCorr.LerConteudoOuPadrao();
            }
            if (espContaCorr == 0)
            {
                espContaCorr = toMixProdutosPF.ClienteProcBya.LerConteudoOuPadrao().EspContaCorr;
            }
            Int32 ctaContaCorr = 0;
            if (toMixProdutosPF.CtaContaCorr.FoiSetado)
            {
                ctaContaCorr = toMixProdutosPF.CtaContaCorr.LerConteudoOuPadrao();
            }
            if (ctaContaCorr == 0)
            {
                ctaContaCorr = toMixProdutosPF.ClienteProcBya.LerConteudoOuPadrao().CtaContaCorr;
            }
            Blebtoxn.TOBxfGerarDocTeb toBxfGerarDocTeb = new Blebtoxn.TOBxfGerarDocTeb();
            toBxfGerarDocTeb.CodAgencia = ageContaCorr;
            toBxfGerarDocTeb.CodEspecie = espContaCorr;
            toBxfGerarDocTeb.CodConta = ctaContaCorr;
            toBxfGerarDocTeb.CodPlano = toMixProdutosPF.CodPlanoTarifa.LerConteudoOuPadrao();
            toBxfGerarDocTeb.IndCobrAdtoDep = toMixProdutosPF.IndAutorizaBxf.LerConteudoOuPadrao();
            toBxfGerarDocTeb.CodCanal = 10;
            toBxfGerarDocTeb.IndOrigemAssinatura = "A";
            toBxfGerarDocTeb.SistemaOrigem = "BLE";
            toBxfGerarDocTeb.GravaLogHTT = toMixProdutosPF.GravaLogHTT;
            return toBxfGerarDocTeb;
        }

        /// <summary>Parametros para Gravar LOG BLE</summary>
        ///<param name="parametros">{0}[Informacao], {1}[Identificador], {2}[ChaveLog], {3}[Ponto], {4}[Origem]</param>
        /// <returns>Transfer Object GRAVA LOG BLE</returns>
        private Blebtoxn.TOGravaLogBle PopularTOGravaLogBle(string[] parametros)
        {
            Blebtoxn.TOGravaLogBle toPopular = new Blebtoxn.TOGravaLogBle();
            toPopular.Informacao = parametros[0];
            toPopular.Identificador = parametros[1];
            toPopular.ChaveLog = parametros[2];
            toPopular.Ponto = parametros[3];
            toPopular.Rotina = parametros[4];
            toPopular.Origem = parametros[4];
            return toPopular;
        }

        /// <summary>Parametros para Gravar LOG BLE e LOG BTR</summary>
        ///<param name="bLogBle">Parametro para gravar LOG BLE</param>
        ///<param name="bLogBtr">Parametro para gravar LOG BLE</param>
        ///<param name="toGravaLogBle">Transfer Object para gravar LOG BLE</param>
        ///<param name="toGravaBTR">Transfer Object para gravar LOG BTR</param>
        /// <returns>Transfer Object com os dados da tela</returns>
        private Blebtoxn.TOGravaLogBleBtr PopularTOGravaLogBleBtr(Boolean bLogBle, Boolean bLogBtr, TOGravaLogBle toGravaLogBle, TOGravaBTR toGravaBTR)
        {
            Blebtoxn.TOGravaLogBleBtr toPopular = new Blebtoxn.TOGravaLogBleBtr();
            toPopular.GravaLogBle = bLogBle;
            toPopular.GravaLogBtr = bLogBtr;
            toPopular.TOGravaLogBle = toGravaLogBle;
            toPopular.TOGravaBTR = toGravaBTR;
            return toPopular;
        }
        #endregion
    }
}
