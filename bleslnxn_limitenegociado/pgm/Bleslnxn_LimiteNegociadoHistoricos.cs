/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL: https://svnp/svn/ble/geral/branches/CRE2686P/CRE2686P/bleslnxn_limitenegociado/pgm/Bleslnxn_LimiteNegociadoHistoricos.cs $
* Revisao        - $Revision: 11926 $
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
    public class LimiteNegociadoHistoricos : AplicacaoRegraNegocio
    {
        #region METODOS PUBLICOS

        #region METODOS BYA
        /// <summary>Obtém registro da tabela LIMITE_NEGOCIADO.</summary>
        /// <param name="toClienteProcesso">Transfer Object de entrada referente tabela BYA.CLIENTE_PROCESSO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        public virtual Retorno<Boolean> ByaHistoricos(TOClienteProcBya toClienteProcesso)
        {
            String sChaveLog = "Bleslnxn_Bya_Historicos";
            String sGravaRotina = "ByaHistoricos";
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                #region CAMPOS OBRIGATORIOS
                if (!toClienteProcesso.NumCliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Boolean>(new CampoObrigatorioMensagem("NUM_CLIENTE"));
                }
                if (!toClienteProcesso.Num2Cliente.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Boolean>(new CampoObrigatorioMensagem("NUM2_CLIENTE"));
                }
                if (!toClienteProcesso.TipoPessoa.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Boolean>(new CampoObrigatorioMensagem("TIPO_PESSOA"));
                }
                if (!toClienteProcesso.CodProcesso.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Boolean>(new CampoObrigatorioMensagem("COD_PROCESSO"));
                }
                if (!toClienteProcesso.DthrInicioProc.FoiSetado)
                {
                    return this.Infra.RetornarFalha<Boolean>(new CampoObrigatorioMensagem("DTHR_INICIO_PROC"));
                }
                #endregion

                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                Blebtoxn.TOClienteCampoBya toClienteCampo = new Blebtoxn.TOClienteCampoBya();
                toClienteCampo.NumCliente = toClienteProcesso.NumCliente;
                toClienteCampo.Num2Cliente = toClienteProcesso.Num2Cliente;
                toClienteCampo.TipoPessoa = toClienteProcesso.TipoPessoa;
                toClienteCampo.CodProcesso = toClienteProcesso.CodProcesso;
                Blebtoxn.TOClienteProdBya toClienteProduto = new Blebtoxn.TOClienteProdBya();
                toClienteProduto.NumCliente = toClienteProcesso.NumCliente;
                toClienteProduto.Num2Cliente = toClienteProcesso.Num2Cliente;
                toClienteProduto.TipoPessoa = toClienteProcesso.TipoPessoa;
                toClienteProduto.CodProcesso = toClienteProcesso.CodProcesso;
                String xmlDados = String.Empty;
                Retorno<Boolean> retBoolean;
                #endregion

                #region MIGRAR DADOS PARA BYA.HISTORICO_CAMPO
                xmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toClienteCampo);
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Bleslnxn.ByaHistoricoCampo=" + xmlDados, sGravaPonto);
                retBoolean = this.ByaHistoricoCampo(toClienteProcesso.DthrInicioProc, toClienteCampo);
                if (!retBoolean.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Bleslnxn.ByaHistoricoCampo. Motivo=" + retBoolean.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retBoolean.Mensagem);
                }
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Bleslnxn.ByaHistoricoCampo", sGravaPonto);
                #endregion

                #region MIGRAR DADOS PARA BYA.HISTORICO_PRODUTO
                xmlDados = Conversor.Serializar<Blebtoxn.TOClienteProdBya>(toClienteProduto);
                sGravaPonto = "40";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Bleslnxn.ByaHistoricoProduto=" + xmlDados, sGravaPonto);
                retBoolean = this.ByaHistoricoProduto(toClienteProcesso.DthrInicioProc, toClienteProcesso.SequenciaProc, toClienteProduto);
                if (!retBoolean.OK)
                {
                    sGravaPonto = "50";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Bleslnxn.ByaHistoricoProduto. Motivo=" + retBoolean.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retBoolean.Mensagem);
                }
                sGravaPonto = "60";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Bleslnxn.ByaHistoricoProduto", sGravaPonto);
                #endregion

                sGravaPonto = "70";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso(true, new OperacaoRealizadaMensagem("Migrar Dados para Historico"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sGravaPonto);
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }
        #endregion

        #endregion

        #region METODOS PRIVADOS
        /// <summary>Incluir registros na tabela BYA.HISTORICO_CAMPO.</summary>
        /// <param name="dthrInicioProc">DTHR_INICIO_PROC da tabela BYA.CLIENTE_PROCESSO</param>
        /// <param name="toClienteCampo">Transfer Object de entrada referente tabela BYA.CLIENTE_CAMPO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        private Retorno<Boolean> ByaHistoricoCampo(DateTime dthrInicioProc, TOClienteCampoBya toClienteCampo)
        {
            String sChaveLog = "Bleslnxn_Bya_Historico_Campo";
            String sGravaRotina = "ByaHistoricoCampo";
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                String xmlDados = String.Empty;
                Int32 totInt32 = 0;
                Int64 totInt64 = 0;
                Retorno<Int32> retInt32;
                Retorno<Int64> retInt64;
                Blebtoxn.TOClienteCampoBya toChaves = new Blebtoxn.TOClienteCampoBya();
                toChaves.NumCliente = toClienteCampo.NumCliente;
                toChaves.Num2Cliente = toClienteCampo.Num2Cliente;
                toChaves.TipoPessoa = toClienteCampo.TipoPessoa;
                #endregion

                #region BYA.CLIENTE_CAMPO - LISTAR
                xmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toChaves);
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaClienteCampoListar=" + xmlDados, sGravaPonto);
                Retorno<List<Blebtoxn.TOClienteCampoBya>> retListar = rnComunicacao.ByaClienteCampoListar(toChaves);
                if (!retListar.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaClienteCampoListar. Motivo=" + retListar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retListar.Mensagem);
                }
                List<Blebtoxn.TOClienteCampoBya> lstDados = retListar.Dados;
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaClienteCampoListar'" + lstDados.Count + "'", sGravaPonto);
                #endregion

                #region BYA.HISTORICO_CAMPO - INCLUIR
                foreach (Blebtoxn.TOClienteCampoBya toDados in lstDados)
                {
                    Blebtoxn.TOByaHistoricoCampo toHistorico = new Blebtoxn.TOByaHistoricoCampo();
                    toHistorico.NumCliente = toDados.NumCliente;
                    toHistorico.Num2Cliente = toDados.Num2Cliente;
                    toHistorico.TipoPessoa = toDados.TipoPessoa;
                    toHistorico.CodProcesso = toDados.CodProcesso;
                    toHistorico.CodProdCred = toDados.CodProdCred;
                    toHistorico.CodSeqCampo = toDados.CodSeqCampo;
                    toHistorico.DthrInicioProc = dthrInicioProc;
                    xmlDados = Conversor.Serializar<Blebtoxn.TOByaHistoricoCampo>(toHistorico);

                    sGravaPonto = "40";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaHistoricoCampoContar=" + xmlDados, sGravaPonto);
                    retInt64 = rnComunicacao.ByaHistoricoCampoContar(toHistorico);
                    if (!retInt64.OK)
                    {
                        sGravaPonto = "50";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaHistoricoCampoContar. Motivo=" + retInt64.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Boolean>(retInt64.Mensagem);
                    }
                    totInt64 = retInt64.Dados;
                    sGravaPonto = "60";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaHistoricoCampoContar=" + totInt64, sGravaPonto);

                    if (totInt64 == 0)
                    {
                        toHistorico.Conteudo = toDados.Conteudo;
                        if (toDados.IndEnviaCanal.FoiSetado)
                        {
                            if (toDados.IndEnviaCanal.Conteudo != null)
                            {
                                toHistorico.IndEnviaCanal = toDados.IndEnviaCanal.Conteudo.ToString();
                            }
                        }

                        sGravaPonto = "70";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaHistoricoCampoIncluir=" + xmlDados, sGravaPonto);
                        retInt32 = rnComunicacao.ByaHistoricoCampoIncluir(toHistorico);
                        if (!retInt32.OK)
                        {
                            sGravaPonto = "80";
                            rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaHistoricoCampoIncluir. Motivo=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                            return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                        }
                        totInt32 = retInt32.Dados;
                        sGravaPonto = "90";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaHistoricoCampoIncluir=" + totInt32, sGravaPonto);
                    }
                }
                #endregion

                #region BYA.CLIENTE_CAMPO - EXCLUIR
                foreach (Blebtoxn.TOClienteCampoBya toCampo in lstDados)
                {
                    Blebtoxn.TOClienteCampoBya toExcluir = new Blebtoxn.TOClienteCampoBya();
                    toExcluir.NumCliente = toCampo.NumCliente;
                    toExcluir.Num2Cliente = toCampo.Num2Cliente;
                    toExcluir.TipoPessoa = toCampo.TipoPessoa;
                    toExcluir.CodProcesso = toCampo.CodProcesso;
                    toExcluir.CodProdCred = toCampo.CodProdCred;
                    toExcluir.CodSeqCampo = toCampo.CodSeqCampo;
                    toExcluir.UltAtualizacao = toCampo.UltAtualizacao;
                    xmlDados = Conversor.Serializar<Blebtoxn.TOClienteCampoBya>(toExcluir);

                    sGravaPonto = "100";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaClienteCampoExcluir=" + xmlDados, sGravaPonto);
                    retInt32 = rnComunicacao.ByaClienteCampoExcluir(toExcluir);
                    if (!retInt32.OK)
                    {
                        sGravaPonto = "110";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaClienteCampoExcluir. Motivo=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                    }
                    totInt32 = retInt32.Dados;
                    sGravaPonto = "120";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaClienteCampoExcluir=" + totInt32, sGravaPonto);
                }
                #endregion

                sGravaPonto = "130";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso(true, new OperacaoRealizadaMensagem("Migrar Dados para Historico Campo"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sGravaPonto);
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }

        /// <summary>Incluir registros na tabela BYA.HISTORICO_PRODUTO.</summary>
        /// <param name="dthrInicioProc">DTHR_INICIO_PROC da tabela BYA.CLIENTE_PROCESSO</param>
        /// <param name="seqProcesso">SEQ_PROCESSO da tabela BYA.CLIENTE_PROCESSO</param>
        /// <param name="toClienteProduto">Transfer Object de entrada referente tabela BYA.CLIENTE_PRODUTO.</param>
        /// <returns>Classe de retorno contendo as informações de resposta ou as informações de erro.</returns>
        private Retorno<Boolean> ByaHistoricoProduto(DateTime dthrInicioProc, Int16 seqProcesso, TOClienteProdBya toClienteProduto)
        {
            String sChaveLog = "Bleslnxn_Bya_Historico_Produto";
            String sGravaRotina = "ByaHistoricoProduto";
            String sGravaPonto = String.Empty;
            Ble.Blesrgxn.RotinasGenericas rnRotinasGenericas = this.Infra.InstanciarRN<Ble.Blesrgxn.RotinasGenericas>();
            try
            {
                sGravaPonto = "00";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Inicio", sGravaPonto);

                #region DECLARACAO VARIAVEIS
                Blesexxn.Comunicacao rnComunicacao = this.Infra.InstanciarRN<Blesexxn.Comunicacao>();
                String xmlDados = String.Empty;
                Int32 totInt32 = 0;
                Retorno<Int32> retInt32;
                Blebtoxn.TOClienteProdBya toChaves = new Blebtoxn.TOClienteProdBya();
                toChaves.NumCliente = toClienteProduto.NumCliente;
                toChaves.Num2Cliente = toClienteProduto.Num2Cliente;
                toChaves.TipoPessoa = toClienteProduto.TipoPessoa;
                #endregion

                #region BYA.CLIENTE_PRODUTO - LISTAR
                xmlDados = Conversor.Serializar<Blebtoxn.TOClienteProdBya>(toChaves);
                sGravaPonto = "10";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaClienteProdutoListar=" + xmlDados, sGravaPonto);
                Retorno<List<Blebtoxn.TOClienteProdBya>> retListar = rnComunicacao.ByaClienteProdutoListar(toChaves);
                if (!retListar.OK)
                {
                    sGravaPonto = "20";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaClienteProdutoListar. Motivo=" + retListar.Mensagem.ParaUsuario, sGravaPonto);
                    return this.Infra.RetornarFalha<Boolean>(retListar.Mensagem);
                }
                List<Blebtoxn.TOClienteProdBya> lstDados = retListar.Dados;
                sGravaPonto = "30";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaClienteProdutoListar='" + lstDados.Count + "'", sGravaPonto);
                #endregion

                #region BYA.HISTORICO_PRODUTO - INCLUIR
                foreach (Blebtoxn.TOClienteProdBya toDados in lstDados)
                {
                    Blebtoxn.TOByaHistoricoProduto toHistorico = new Blebtoxn.TOByaHistoricoProduto();
                    toHistorico.NumCliente = toDados.NumCliente;
                    toHistorico.Num2Cliente = toDados.Num2Cliente;
                    toHistorico.TipoPessoa = toDados.TipoPessoa;
                    toHistorico.CodProcesso = toDados.CodProcesso;
                    toHistorico.CodProdCred = toDados.CodProdCred;
                    toHistorico.SeqProdCred = toDados.SeqProdCred;
                    toHistorico.DthrInicioProc = dthrInicioProc;
                    toHistorico.SeqProcesso = toDados.SeqProcesso;
                    toHistorico.SeqProduto = toDados.SeqProduto;
                    toHistorico.SeqProcesso = seqProcesso;
                    toHistorico.SeqProduto = 0;
                    xmlDados = Conversor.Serializar<Blebtoxn.TOByaHistoricoProduto>(toHistorico);

                    sGravaPonto = "70";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaHistoricoProdIncluir=" + xmlDados, sGravaPonto);
                    retInt32 = rnComunicacao.ByaHistoricoProdIncluir(toHistorico);
                    if (!retInt32.OK)
                    {
                        sGravaPonto = "80";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaHistoricoProdIncluir. Motivo=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                    }
                    totInt32 = retInt32.Dados;
                    sGravaPonto = "90";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaHistoricoProdIncluir=" + totInt32, sGravaPonto);
                }
                #endregion

                #region BYA.CLIENTE_PRODUTO - EXCLUIR
                foreach (Blebtoxn.TOClienteProdBya toCampo in lstDados)
                {
                    Blebtoxn.TOClienteProdBya toExcluir = new Blebtoxn.TOClienteProdBya();
                    toExcluir.NumCliente = toCampo.NumCliente;
                    toExcluir.Num2Cliente = toCampo.Num2Cliente;
                    toExcluir.TipoPessoa = toCampo.TipoPessoa;
                    toExcluir.CodProcesso = toCampo.CodProcesso;
                    toExcluir.CodProdCred = toCampo.CodProdCred;
                    toExcluir.SeqProdCred = toCampo.SeqProdCred;
                    toExcluir.UltAtualizacao = toCampo.UltAtualizacao;
                    xmlDados = Conversor.Serializar<Blebtoxn.TOClienteProdBya>(toExcluir);

                    sGravaPonto = "100";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Chamada da rotina Blesexxn.ByaClienteProdutoExcluir=" + xmlDados, sGravaPonto);
                    retInt32 = rnComunicacao.ByaClienteProdutoExcluir(toExcluir);
                    if (!retInt32.OK)
                    {
                        sGravaPonto = "110";
                        rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Erro da rotina Blesexxn.ByaClienteProdutoExcluir. Motivo=" + retInt32.Mensagem.ParaUsuario, sGravaPonto);
                        return this.Infra.RetornarFalha<Boolean>(retInt32.Mensagem);
                    }
                    totInt32 = retInt32.Dados;
                    sGravaPonto = "120";
                    rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Retorno da rotina Blesexxn.ByaClienteProdutoExcluir=" + totInt32, sGravaPonto);
                }
                #endregion

                sGravaPonto = "130";
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "Fim", sGravaPonto);
                return this.Infra.RetornarSucesso(true, new OperacaoRealizadaMensagem("Migrar Dados para Historico Produto"));
            }
            catch (Exception ex)
            {
                rnRotinasGenericas.GravaLogBle(sChaveLog, sGravaRotina, "InnerException='" + ex.InnerException + "', StackTrace='" + ex.StackTrace + "'", sGravaPonto);
                return this.Infra.TratarExcecao<Boolean>(ex);
            }
        }
        #endregion
    }
}