/************ ATENCAO - NAO ALTERE A DOCUMENTACAO *******************
* Arquivo Origem - $URL$
* Revisao        - $Revision$
*/
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesmsxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Btr;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using System;
using System.Collections.Generic;
using System.Xml;

namespace Bergs.Ble.Blessexn
{
    /// <summary>Prepara os parametros da proposta para o Termo Unico.</summary>
    public class TermoUnico : AplicacaoRegraNegocio
    {
        private const String CHAVE_LOG = "Blessexn_Termo_Unico";
        private const String ROTINA_LOG = "BcgParametrosTermoUnico";
        private const String CODIGO_LOG_EVENTO = "BLE-00230";

        /// <summary>Monta os parametros do Mix PF para o BCG.</summary>
        /// <param name="proposta">Proposta consultada pelo BLE.</param>
        /// <param name="produtos">Produtos vinculados a proposta.</param>
        /// <returns>Parametros do documento ou falha no calculo.</returns>
        public virtual Retorno<List<TODocumentoTermoUnicoRetornoParametro>> BcgParametrosTermoUnico(
            TOLimiteNegociado proposta, List<TOProdutoLimNegoc> produtos)
        {
            try
            {
                TOBjpContrato contrato = new TOBjpContrato
                {
                    NumCliente = proposta.NumCliente,
                    Num2Cliente = proposta.Num2Cliente,
                    NcCliente = proposta.NcCliente,
                    TipoPessoa = proposta.TipoPessoa.LerConteudoOuPadrao(),
                    DthrNegociacaoLg = proposta.DthrNegociacaoLg,
                    TOLimiteNegociado = proposta,
                    ProdutosPF = produtos,
                    OrigemChamada = "BcgParametrosTermoUnico"
                };

                return this.MontarParametros(contrato);
            }
            catch (Exception ex)
            {
                return this.Infra.TratarExcecao<List<TODocumentoTermoUnicoRetornoParametro>>(ex);
            }
        }

        /// <summary>Escreve o retorno de sucesso no leiaute XML do BCG.</summary>
        /// <param name="retorno">Documento com os parametros calculados pelo BLE.</param>
        /// <param name="mensagem">Mensagem de sucesso da Infra.</param>
        /// <returns>XML com status e dados do documento.</returns>
        protected internal static XmlDocument MontarXmlSucesso(TODocumentoTermoUnicoRetorno retorno, String mensagem)
        {
            const String ELEMENTO_LISTA_PARAMETROS = "lista_parametros_documento";
            XmlDocument xml = new XmlDocument();
            xml.AppendChild(xml.CreateXmlDeclaration("1.0", "utf-8", null));
            XmlElement raiz = xml.CreateElement("xml");
            xml.AppendChild(raiz);

            XmlElement status = xml.CreateElement("status");
            status.SetAttribute("codigoretorno", "00");
            status.SetAttribute("codigomensagem", String.Empty);
            status.SetAttribute("mensagem", mensagem);
            raiz.AppendChild(status);

            XmlElement dados = xml.CreateElement("dados");
            raiz.AppendChild(dados);
            XmlElement registro = xml.CreateElement("registrousuario");
            registro.SetAttribute("sistema_origem", retorno.SistemaOrigem.LerConteudoOuPadrao());
            registro.SetAttribute("modelo_documento", retorno.ModeloDocumento.LerConteudoOuPadrao());
            registro.SetAttribute("descr_documento", retorno.DescrDocumento.LerConteudoOuPadrao());
            dados.AppendChild(registro);

            XmlElement lista = xml.CreateElement(ELEMENTO_LISTA_PARAMETROS);
            registro.AppendChild(lista);
            List<TODocumentoTermoUnicoRetornoParametro> parametros = retorno.ListaParametrosDocumento.LerConteudoOuPadrao();
            if (parametros != null)
            {
                foreach (TODocumentoTermoUnicoRetornoParametro parametro in parametros)
                {
                    XmlElement item = xml.CreateElement(ELEMENTO_LISTA_PARAMETROS);
                    item.SetAttribute("tag", parametro.Tag.LerConteudoOuPadrao());
                    item.SetAttribute("valor", parametro.Valor.LerConteudoOuPadrao());
                    lista.AppendChild(item);
                }
            }

            return xml;
        }

        /// <summary>Converte a data calculada pelo BLU (aaaa-mm-dd) para o formato do termo (dd/mm/aaaa).</summary>
        /// <param name="dataCalculada">Data devolvida pela rotina de calculo de vencimento.</param>
        /// <returns>Data no formato dd/mm/aaaa.</returns>
        protected static String FormatarDataCalculada(String dataCalculada)
        {
            return String.Concat(
                dataCalculada.Substring(8, 2), "/", dataCalculada.Substring(5, 2), "/", dataCalculada.Substring(0, 4));
        }

        /// <summary>Formata o limite devolvido pelo BPV com duas casas decimais.</summary>
        /// <param name="valor">Limite calculado pelo BPV.</param>
        /// <returns>Valor com virgula e duas casas decimais.</returns>
        protected static String FormatarValorBpv(Decimal valor)
        {
            String[] partes = valor.ToString().Split(',');
            String parteDecimal = "00";
            if (partes.Length > 1)
            {
                parteDecimal = partes[1].PadRight(2, '0');
            }
            return String.Concat(partes[0], ",", parteDecimal);
        }

        /// <summary>Calcula e formata os parametros de emissao do Mix PF.</summary>
        /// <param name="toBjpContrato">Dados da concessao.</param>
        /// <returns>Parametros do documento ou falha no calculo.</returns>
        private Retorno<List<TODocumentoTermoUnicoRetornoParametro>> MontarParametros(TOBjpContrato toBjpContrato)
        {
            Blesrgxn.RotinasGenericas rnGenericas = this.Infra.InstanciarRN<Blesrgxn.RotinasGenericas>();
            try
            {
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Inicio da montagem", "00");
                ContextoMontagem contexto = this.CriarContextoMontagem(toBjpContrato, rnGenericas);
                List<TOProdutoLimNegoc> produtos = toBjpContrato.ProdutosPF;
                foreach (TOProdutoLimNegoc produto in produtos)
                {
                    if (produto.SitProduto == "N" || produto.SitProduto == "I")
                    {
                        continue;
                    }

                    switch (produto.CodProdCred.ToString())
                    {
                        case "1":
                            this.CalcularChequeEspecial(produto, contexto);
                            break;
                        case "2":
                            this.CalcularCreditoUmMinuto(toBjpContrato, produto, contexto);
                            break;
                        case "31":
                            Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem falha =
                                this.CalcularCreditoParcelado(toBjpContrato, produto, contexto);
                            if (falha != null)
                            {
                                return this.Infra.RetornarFalha<List<TODocumentoTermoUnicoRetornoParametro>>(falha);
                            }
                            break;
                    }
                }

                return this.ConcluirMontagem(contexto);
            }
            catch (Exception ex)
            {
                rnGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "EXCEPTION=" + ex.InnerException, String.Empty);
                return this.Infra.TratarExcecao<List<TODocumentoTermoUnicoRetornoParametro>>(ex);
            }
        }

        /// <summary>Inicializa as dependencias e os dados comuns aos produtos da proposta.</summary>
        /// <param name="contrato">Dados da concessao.</param>
        /// <param name="rotinasGenericas">Rotinas utilizadas para log e calculo de vencimento.</param>
        /// <returns>Contexto de uma montagem.</returns>
        private ContextoMontagem CriarContextoMontagem(TOBjpContrato contrato, Blesrgxn.RotinasGenericas rotinasGenericas)
        {
            TOLimiteNegociado proposta = contrato.TOLimiteNegociado.LerConteudoOuPadrao();
            ContextoMontagem contexto = new ContextoMontagem
            {
                RotinasGenericas = rotinasGenericas,
                RotinasLimite = this.Infra.InstanciarRN<Bleslnxn.LimiteNegociadoRotinas>(),
                ChamadasMm3 = this.Infra.InstanciarRN<Blesm3xn.ChamadasMm3>(),
                ComunicacaoBya = this.Infra.InstanciarRN<Blesexxn.Comunicacao>(),
                DataContrato = proposta.DthrNegociacaoLg.LerConteudoOuPadrao()
            };
            contexto.CalculoVencimento = new TOBluCalculaVencimento
            {
                CodAgencia = Convert.ToString(proposta.AgeContaCorr),
                DtInicioCalculo = contexto.DataContrato.ToString().Substring(0, 10)
            };
            return contexto;
        }

        /// <summary>Calcula os limites de cheque especial e Banricompras e o vencimento do cheque.</summary>
        /// <param name="toProdutoLimNegoc">Produto negociado.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        private void CalcularChequeEspecial(TOProdutoLimNegoc toProdutoLimNegoc, ContextoMontagem contexto)
        {
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "20");

            Decimal valorContratado = toProdutoLimNegoc.VlrContratado;
            Decimal valorSolicitado = toProdutoLimNegoc.VlrNegociado;
            contexto.LimiteContratadoCheque = FormatarValor(contexto, Convert.ToString(valorContratado));
            contexto.LimiteSolicitadoCheque = FormatarValor(contexto, Convert.ToString(valorSolicitado));
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "valorSolicitado='" + valorSolicitado + "'", "30");

            if (valorSolicitado > 0)
            {
                contexto.LimiteBanricompras = Convert.ToString(valorContratado);
                contexto.VencimentoCheque = this.CalcularVencimento(
                    toProdutoLimNegoc, contexto, "BcgParametrosTermoUnico: Ponto 15", "40");
            }
        }

        /// <summary>Calcula os limites, vencimento e dia de pagamento do Credito Um Minuto.</summary>
        /// <param name="toBjpContrato">Dados da concessao.</param>
        /// <param name="toProdutoLimNegoc">Produto negociado.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        private void CalcularCreditoUmMinuto(
            TOBjpContrato toBjpContrato, TOProdutoLimNegoc toProdutoLimNegoc, ContextoMontagem contexto)
        {
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "60");

            Decimal valorSolicitado = toProdutoLimNegoc.VlrNegociado;
            contexto.LimiteContratadoCredito = FormatarValor(contexto, Convert.ToString(toProdutoLimNegoc.VlrContratado));
            contexto.LimiteSolicitadoCredito = FormatarValor(contexto, Convert.ToString(valorSolicitado));

            if (valorSolicitado > 0)
            {
                contexto.VencimentoCredito = this.CalcularVencimento(
                    toProdutoLimNegoc, contexto, "BcgParametrosTermoUnico: Ponto 50", "70");
                if (toProdutoLimNegoc.DiaVcto == 0)
                {
                    contexto.DiaCredito = this.ObterDiaVencimentoBya(toBjpContrato, contexto);
                }
                else
                {
                    contexto.DiaCredito = Convert.ToString(toProdutoLimNegoc.DiaVcto);
                }
            }
        }

        /// <summary>Busca no BYA o dia de pagamento do Credito Um Minuto quando o produto nao o informa.</summary>
        /// <param name="toBjpContrato">Dados da concessao.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        /// <returns>Dia de pagamento com dois digitos, ou "00" quando o BYA nao o devolve.</returns>
        private String ObterDiaVencimentoBya(TOBjpContrato toBjpContrato, ContextoMontagem contexto)
        {
            TOClienteCampoBya toClienteCampoBya = new TOClienteCampoBya();
            toClienteCampoBya.NumCliente = toBjpContrato.NumCliente;
            toClienteCampoBya.Num2Cliente = toBjpContrato.Num2Cliente;
            toClienteCampoBya.TipoPessoa = toBjpContrato.TipoPessoa;
            toClienteCampoBya.CodProcesso = 10;
            toClienteCampoBya.CodProdCred = 2;
            toClienteCampoBya.CodSeqCampo = 1;

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Chamada da rotina Blesexxn.ByaClienteCampoObter", "190");
            Retorno<TOClienteCampoBya> retObterClienteCampo = contexto.ComunicacaoBya.ByaClienteCampoObter(toClienteCampoBya);
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Retorno da rotina Blesexxn.ByaClienteCampoObter", "200");
            if (!retObterClienteCampo.OK)
            {
                String msgAuxiliar = "MSG=" + retObterClienteCampo.Mensagem.ParaOperador;
                msgAuxiliar = msgAuxiliar + "; METODO=contexto.ComunicacaoBya.ByaClienteCampoObter";
                msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toClienteCampoBya.NumCliente;
                msgAuxiliar = msgAuxiliar + "; COD_PROCESSO=" + toClienteCampoBya.CodProcesso;
                msgAuxiliar = msgAuxiliar + "; COD_PROD_CRED=" + toClienteCampoBya.CodProdCred;
                msgAuxiliar = msgAuxiliar + "; COD_SEQ_CAMPO=" + toClienteCampoBya.CodSeqCampo;
                contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, msgAuxiliar, "210");
                this.RegistrarEventoFalha(retObterClienteCampo.Mensagem.Identificador, msgAuxiliar);
                return "00";
            }
            return retObterClienteCampo.Dados.Conteudo.ToString().Trim().PadLeft(2, '0');
        }

        /// <summary>Calcula os limites e o vencimento do credito parcelado.</summary>
        /// <param name="toBjpContrato">Dados da concessao.</param>
        /// <param name="toProdutoLimNegoc">Produto negociado.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        /// <returns>Mensagem da falha no BPV ou nulo em caso de sucesso.</returns>
        private Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem CalcularCreditoParcelado(
            TOBjpContrato toBjpContrato, TOProdutoLimNegoc toProdutoLimNegoc, ContextoMontagem contexto)
        {
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Inicio Produto (" + toProdutoLimNegoc.CodProdCred + ")", "290");

            Decimal limiteContratado = toProdutoLimNegoc.LimiteContratado;
            contexto.LimiteContratadoParcelado = FormatarValor(contexto, Convert.ToString(limiteContratado));
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                "limiteContratado='" + limiteContratado + "', vlrCParc='" + contexto.LimiteContratadoParcelado + "' (" + toProdutoLimNegoc.CodProdCred + ")", "295");

            #region LIMITE PMT - BLE.DIVISAO_LIM_NEGOC
            Blesdlxn.DivisaoLimNegoc rnDivisaoLimNegoc = this.Infra.InstanciarRN<Blesdlxn.DivisaoLimNegoc>();
            Blebtoxn.TODivisaoLimNegoc toDivisaoLimNegoc = new Blebtoxn.TODivisaoLimNegoc();
            toDivisaoLimNegoc.NumCliente = toBjpContrato.NumCliente;
            toDivisaoLimNegoc.Num2Cliente = toBjpContrato.Num2Cliente;
            toDivisaoLimNegoc.TipoPessoa = toBjpContrato.TipoPessoa.Conteudo.ToString();
            toDivisaoLimNegoc.DthrNegociacaoLg = toBjpContrato.DthrNegociacaoLg;
            toDivisaoLimNegoc.TipoProdCred = "P";

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Chamada da rotina Blesdlxn.Obter", "300");
            Retorno<Blebtoxn.TODivisaoLimNegoc> obterDivLimNegoc = rnDivisaoLimNegoc.Obter(toDivisaoLimNegoc);
            #endregion

            if (!obterDivLimNegoc.OK)
            {
                contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Falha da rotina Blesdlxn.Obter. Msg=" + obterDivLimNegoc.Mensagem.ParaUsuario, "310");
                return this.CalcularParcelaPeloBpv(toBjpContrato, contexto);
            }

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Retorno da rotina Blesdlxn.Obter", "320");
            contexto.LimiteSolicitadoParcelado = FormatarValor(contexto, Convert.ToString(toProdutoLimNegoc.LimiteProdCred));
            if (Convert.ToDecimal(contexto.LimiteSolicitadoParcelado) > 0)
            {
                contexto.LimiteSolicitadoParcelado = FormatarValor(contexto, contexto.LimiteSolicitadoParcelado);
                contexto.VencimentoParcelado = this.CalcularVencimento(
                    toProdutoLimNegoc, contexto, "BcgParametrosTermoUnico: Ponto 300", "360");
            }
            return null;
        }

        /// <summary>Busca no BPV o limite PMT do credito parcelado quando a proposta nao tem divisao de limite.</summary>
        /// <param name="toBjpContrato">Dados da concessao.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        /// <returns>Mensagem da falha no BPV ou nulo em caso de sucesso.</returns>
        private Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem CalcularParcelaPeloBpv(TOBjpContrato toBjpContrato, ContextoMontagem contexto)
        {
            TOLimiteNegociado proposta = toBjpContrato.TOLimiteNegociado.LerConteudoOuPadrao();
            TOBpvLimites toBpvSolicitado = new TOBpvLimites();
            toBpvSolicitado.NumCliente = toBjpContrato.NumCliente;
            toBpvSolicitado.Num2Cliente = toBjpContrato.Num2Cliente;
            toBpvSolicitado.NcCliente = toBjpContrato.NcCliente;
            toBpvSolicitado.TipoPessoa = toBjpContrato.TipoPessoa;
            toBpvSolicitado.ClassificRisco = proposta.ClassificRisco;
            toBpvSolicitado.ValorParcela = 0;
            toBpvSolicitado.ClassifRiscoMix = proposta.ClassifRiscoMix;
            toBpvSolicitado.CodTpPerfilMix = proposta.CodTpPerfilMix;
            toBpvSolicitado.CodTpPerfil = proposta.CodTpPerfil;
            toBpvSolicitado.CodContaMae = proposta.CodContaMae;
            toBpvSolicitado.TipoConsulta = "C";

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Chamada da rotina Blesm3xn.BpvLimitePmt", "330");
            Retorno<TOBpvLimites> retornoBpv = contexto.ChamadasMm3.BpvLimitePmt(toBpvSolicitado);
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Retorno da rotina Blesm3xn.BpvLimitePmt", "340");
            if (!retornoBpv.OK)
            {
                String msgAuxiliar = "MSG=" + retornoBpv.Mensagem.ParaOperador;
                msgAuxiliar = msgAuxiliar + "; METODO=blesm3xn.BpvLimitePmt";
                msgAuxiliar = msgAuxiliar + "; NUM_CLIENTE=" + toBpvSolicitado.NumCliente;
                msgAuxiliar = msgAuxiliar + "; NC_CLIENTE=" + toBpvSolicitado.NcCliente;
                msgAuxiliar = msgAuxiliar + "; CLASSIFIC_RISCO=" + toBpvSolicitado.ClassificRisco;
                msgAuxiliar = msgAuxiliar + "; VALOR_PARCELA=" + toBpvSolicitado.ValorParcela;
                msgAuxiliar = msgAuxiliar + "; CLASSIF_RISCO_MIX=" + toBpvSolicitado.ClassifRiscoMix;
                msgAuxiliar = msgAuxiliar + "; COD_TP_PERFIL_MIX=" + toBpvSolicitado.CodTpPerfilMix;
                contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, msgAuxiliar, "350");
                this.RegistrarEventoFalha(retornoBpv.Mensagem.Identificador, msgAuxiliar);
                return retornoBpv.Mensagem;
            }
            contexto.LimiteSolicitadoParcelado = FormatarValorBpv(retornoBpv.Dados.ValorLimite);
            return null;
        }

        /// <summary>Calcula o vencimento do produto pela rotina do BLU, com o prazo da proposta como alternativa.</summary>
        /// <param name="produto">Produto negociado.</param>
        /// <param name="contexto">Estado da montagem do documento.</param>
        /// <param name="origemChamada">Identificacao da chamada para a rotina do BLU.</param>
        /// <param name="pontoLog">Ponto de log do produto.</param>
        /// <returns>Vencimento no formato dd/mm/aaaa.</returns>
        private String CalcularVencimento(
            TOProdutoLimNegoc produto, ContextoMontagem contexto, String origemChamada, String pontoLog)
        {
            String unidadeNegoc = produto.UnidadeNegoc;
            String prazoNegoc = Convert.ToString(produto.PrazoNegoc);
            contexto.CalculoVencimento.PrazoCalculo = prazoNegoc;
            contexto.CalculoVencimento.UnidadeCalculo = unidadeNegoc;
            contexto.CalculoVencimento.OrigemChamada = origemChamada;

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                "Chamada da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(contexto.CalculoVencimento), pontoLog);
            Retorno<TOBluCalculaVencimento> retCalculaVcto = contexto.RotinasGenericas.Rotina_BLUSVCK(contexto.CalculoVencimento);
            if (!retCalculaVcto.OK)
            {
                contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                    "Falha da rotina Blesrgxn.Rotina_BLUSVCK. Msg=" + retCalculaVcto.Mensagem.ParaOperador, pontoLog);
                Retorno<DateTime> retVencimento = contexto.RotinasLimite.BjpVencimentoProduto(contexto.DataContrato, unidadeNegoc, prazoNegoc);
                return Convert.ToString(retVencimento.Dados).Substring(0, 10);
            }
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG,
                "Retorno da rotina Blesrgxn.Rotina_BLUSVCK=" + Conversor.Serializar<TOBluCalculaVencimento>(retCalculaVcto.Dados), pontoLog);
            return FormatarDataCalculada(retCalculaVcto.Dados.DtCalculada.ToString());
        }

        /// <summary>Registra na auditoria a falha de uma chamada externa da montagem.</summary>
        /// <param name="identificador">Identificador da mensagem de falha.</param>
        /// <param name="complemento">Detalhes da chamada.</param>
        private void RegistrarEventoFalha(String identificador, String complemento)
        {
            TOLogEvento toLogEvento = new TOLogEvento();
            toLogEvento.CodigoMensagem = CODIGO_LOG_EVENTO;
            toLogEvento.ComplementoMensagem.Add(identificador, complemento);
            this.Infra.Auditoria.LogarEvento(toLogEvento);
        }

        /// <summary>Monta as tags no leiaute acordado com o BCG.</summary>
        /// <param name="contexto">Valores calculados para os produtos.</param>
        /// <returns>Parametros prontos para a montagem do XML.</returns>
        private Retorno<List<TODocumentoTermoUnicoRetornoParametro>> ConcluirMontagem(ContextoMontagem contexto)
        {
            List<TODocumentoTermoUnicoRetornoParametro> parametrosTermoUnico =
                new List<TODocumentoTermoUnicoRetornoParametro>();
            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Montagem dos parametros", "530");

            AdicionarParametro(parametrosTermoUnico, "BLELIMCONTRCHESP", contexto.LimiteContratadoCheque);
            AdicionarParametro(parametrosTermoUnico, "BLELIMSOLCHESP", contexto.LimiteSolicitadoCheque);
            AdicionarParametro(parametrosTermoUnico, "BLEDTVENCCHESP", contexto.VencimentoCheque);
            AdicionarParametro(parametrosTermoUnico, "BLELIMCONTRBANRI", contexto.LimiteBanricompras);
            AdicionarParametro(parametrosTermoUnico, "BLELIMSOLBANRI", contexto.LimiteBanricompras);
            AdicionarParametro(parametrosTermoUnico, "BLELIMCONTRCREDMIN", contexto.LimiteContratadoCredito);
            AdicionarParametro(parametrosTermoUnico, "BLELIMSOLCREDMIN", contexto.LimiteSolicitadoCredito);
            AdicionarParametro(parametrosTermoUnico, "BLEDIAPAGPARCREDMIN", contexto.DiaCredito);
            AdicionarParametro(parametrosTermoUnico, "BLEDTVENCCREDMIN", contexto.VencimentoCredito);
            AdicionarParametro(parametrosTermoUnico, "BLELIMCONTRCPBCDC", contexto.LimiteContratadoParcelado);
            AdicionarParametro(parametrosTermoUnico, "BLELIMSOLCPBCDC", contexto.LimiteSolicitadoParcelado);
            AdicionarParametro(parametrosTermoUnico, "BLEDTVENCPBCDC", contexto.VencimentoParcelado);

            contexto.RotinasGenericas.GravaLogBle(CHAVE_LOG, ROTINA_LOG, "Fim montagem dos parametros", "540");
            return this.Infra.RetornarSucesso<List<TODocumentoTermoUnicoRetornoParametro>>(parametrosTermoUnico, new OperacaoRealizadaMensagem());
        }

        /// <summary>Formata um valor em moeda, mantendo o valor original quando a formatacao falha.</summary>
        /// <param name="contexto">Estado da montagem do documento.</param>
        /// <param name="valor">Valor a formatar.</param>
        /// <returns>Valor formatado.</returns>
        private static String FormatarValor(ContextoMontagem contexto, String valor)
        {
            Retorno<String> retBjpFormataValor = contexto.RotinasLimite.BjpFormataValor(valor);
            if (!retBjpFormataValor.OK)
            {
                return valor;
            }
            return retBjpFormataValor.Dados;
        }

        /// <summary>Adiciona um parametro com a tag acordada com o BCG.</summary>
        /// <param name="parametros">Lista de parametros do documento.</param>
        /// <param name="tag">Nome da tag.</param>
        /// <param name="valor">Valor da tag.</param>
        private static void AdicionarParametro(
            List<TODocumentoTermoUnicoRetornoParametro> parametros, String tag, String valor)
        {
            parametros.Add(new TODocumentoTermoUnicoRetornoParametro
            {
                Tag = tag,
                Valor = valor
            });
        }

        /// <summary>Agrupa as dependencias e os valores calculados durante uma montagem.</summary>
        private sealed class ContextoMontagem
        {
            public Blesrgxn.RotinasGenericas RotinasGenericas { get; set; }
            public Bleslnxn.LimiteNegociadoRotinas RotinasLimite { get; set; }
            public Blesm3xn.ChamadasMm3 ChamadasMm3 { get; set; }
            public Blesexxn.Comunicacao ComunicacaoBya { get; set; }
            public TOBluCalculaVencimento CalculoVencimento { get; set; }
            public DateTime DataContrato { get; set; }
            public String LimiteContratadoCheque { get; set; } = String.Empty;
            public String LimiteSolicitadoCheque { get; set; } = String.Empty;
            public String LimiteBanricompras { get; set; } = "0";
            public String VencimentoCheque { get; set; } = String.Empty;
            public String LimiteContratadoCredito { get; set; } = String.Empty;
            public String LimiteSolicitadoCredito { get; set; } = String.Empty;
            public String DiaCredito { get; set; } = String.Empty;
            public String VencimentoCredito { get; set; } = String.Empty;
            public String LimiteContratadoParcelado { get; set; } = String.Empty;
            public String LimiteSolicitadoParcelado { get; set; } = String.Empty;
            public String VencimentoParcelado { get; set; } = String.Empty;
        }
    }
}
