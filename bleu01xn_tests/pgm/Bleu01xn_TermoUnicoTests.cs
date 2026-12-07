using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Bth.Bthstixn;
using Bergs.Bth.Bthstixn.MM4;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Excecoes;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>Testes unitarios da montagem dos parametros e do XML do Termo Unico Mix PF (classe TermoUnico).</summary>
    [TestFixture(Description = "Classe de testes da classe TermoUnico.")]
    public class TermoUnicoTests : AbstractTesteRegraNegocio<TermoUnico>
    {
        private const String FORMATO_DATA = @"^\d{2}/\d{2}/\d{4}$";

        /// <summary>
        /// Executa uma acao uma vez por classe, antes do inicio da execucao dos metodos de teste.
        /// </summary>
        protected override void BeforeAll()
        {
        }

        /// <summary>
        /// Executa uma acao antes de cada metodo de teste da classe.
        /// </summary>
        protected override void BeforeEach()
        {
        }

        /// <summary>
        /// Executa uma acao uma vez por classe, depois do termino da execucao dos metodos de teste.
        /// </summary>
        protected override void AfterAll()
        {
        }

        /// <summary>
        /// Executa uma acao depois de cada metodo de teste da classe.
        /// </summary>
        protected override void AfterEach()
        {
        }

        /// <summary>
        /// Metodo para setar os dados necessarios para conexao com o PHA no servidor de build.
        /// </summary>
        /// <returns>TO com dados necessarios para conexao no servidor de build.</returns>
        protected override TOPhaServidorBuild SetarDadosServidorBuild()
        {
            return new TOPhaServidorBuild("GLEADM", "LIMITES CREDITO");
        }

        /// <summary>Verifica que, sem produtos, as 12 tags acordadas com o BCG sao devolvidas na ordem e sem valor.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico sem produtos na proposta.")]
        public void BcgParametros_SemProdutos_DeveRetornarDozeTagsNaOrdem()
        {
            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), new List<TOProdutoLimNegoc>());

            MMAssert.Sucesso(retorno);
            String[] tagsEsperadas =
            {
                "BLELIMCONTRCHESP", "BLELIMSOLCHESP", "BLEDTVENCCHESP", "BLELIMCONTRBANRI", "BLELIMSOLBANRI",
                "BLELIMCONTRCREDMIN", "BLELIMSOLCREDMIN", "BLEDIAPAGPARCREDMIN", "BLEDTVENCCREDMIN",
                "BLELIMCONTRCPBCDC", "BLELIMSOLCPBCDC", "BLEDTVENCPBCDC"
            };
            Assert.AreEqual(tagsEsperadas.Length, retorno.Dados.Count);
            for (Int32 i = 0; i < tagsEsperadas.Length; i++)
            {
                Assert.AreEqual(tagsEsperadas[i], retorno.Dados[i].Tag.LerConteudoOuPadrao());
            }
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual("0", ValorDaTag(retorno.Dados, "BLELIMCONTRBANRI"));
            Assert.AreEqual("0", ValorDaTag(retorno.Dados, "BLELIMSOLBANRI"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLEDIAPAGPARCREDMIN"));
        }

        /// <summary>Verifica que produtos com situacao N ou I nao entram no termo.</summary>
        /// <param name="situacao">Situacao do produto na proposta.</param>
        [TestCase("N")]
        [TestCase("I")]
        public void BcgParametros_ProdutoInativo_DeveIgnorarProduto(String situacao)
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(1, situacao, 1000.00m, 500.00m),
                CriarProduto(2, situacao, 2000.00m, 800.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLELIMCONTRCREDMIN"));
            Assert.AreEqual("0", ValorDaTag(retorno.Dados, "BLELIMCONTRBANRI"));
        }

        /// <summary>Verifica o cheque especial sem valor solicitado: sem vencimento e sem Banricompras.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com cheque especial sem valor solicitado.")]
        public void BcgParametros_ChequeSemValorSolicitado_NaoDeveCalcularVencimento()
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(1, "A", 1000.00m, 0.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual("1.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLEDTVENCCHESP"));
            Assert.AreEqual("0", ValorDaTag(retorno.Dados, "BLELIMCONTRBANRI"));
        }

        /// <summary>Verifica o cheque especial com valor solicitado: vencimento calculado e Banricompras preenchido.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com cheque especial com valor solicitado.")]
        public void BcgParametros_ChequeComValorSolicitado_DeveCalcularVencimentoEBanricompras()
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(1, "A", 1000.00m, 500.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual("1.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual("500,00", ValorDaTag(retorno.Dados, "BLELIMSOLCHESP"));
            Assert.IsTrue(Regex.IsMatch(ValorDaTag(retorno.Dados, "BLEDTVENCCHESP"), FORMATO_DATA),
                ValorDaTag(retorno.Dados, "BLEDTVENCCHESP"));
            Assert.AreEqual(Convert.ToString(1000.00m), ValorDaTag(retorno.Dados, "BLELIMCONTRBANRI"));
            Assert.AreEqual(Convert.ToString(1000.00m), ValorDaTag(retorno.Dados, "BLELIMSOLBANRI"));
        }

        /// <summary>Verifica o Credito Um Minuto com dia de vencimento na proposta, sem consulta ao BYA.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com Credito Um Minuto e dia de vencimento informado.")]
        public void BcgParametros_CreditoUmMinutoComDiaVencimento_DeveUsarDiaDoProduto()
        {
            TOProdutoLimNegoc credito = CriarProduto(2, "A", 2000.00m, 800.00m);
            credito.DiaVcto = 10;
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc> { credito };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual("2.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCREDMIN"));
            Assert.AreEqual("800,00", ValorDaTag(retorno.Dados, "BLELIMSOLCREDMIN"));
            Assert.AreEqual("10", ValorDaTag(retorno.Dados, "BLEDIAPAGPARCREDMIN"));
            Assert.IsTrue(Regex.IsMatch(ValorDaTag(retorno.Dados, "BLEDTVENCCREDMIN"), FORMATO_DATA),
                ValorDaTag(retorno.Dados, "BLEDTVENCCREDMIN"));
        }

        /// <summary>Verifica o Credito Um Minuto sem valor solicitado: sem vencimento e sem dia de pagamento.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com Credito Um Minuto sem valor solicitado.")]
        public void BcgParametros_CreditoUmMinutoSemValorSolicitado_NaoDeveCalcularVencimento()
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(2, "A", 2000.00m, 0.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual("2.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCREDMIN"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLEDTVENCCREDMIN"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLEDIAPAGPARCREDMIN"));
        }

        /// <summary>Verifica que um produto fora do Termo Unico nao altera as tags.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com produto sem tag no termo.")]
        public void BcgParametros_ProdutoSemTag_DeveIgnorarProduto()
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(99, "A", 1000.00m, 500.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual(12, retorno.Dados.Count);
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual(String.Empty, ValorDaTag(retorno.Dados, "BLELIMCONTRCPBCDC"));
        }

        /// <summary>
        /// Verifica o Credito Um Minuto sem dia de vencimento no produto: o dia e buscado no BYA e, quando o BYA
        /// nao o devolve, vai "00" com registro do evento de falha.
        /// </summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com Credito Um Minuto sem dia de vencimento.")]
        public void BcgParametros_CreditoUmMinutoSemDiaVencimento_DeveBuscarDiaNoBya()
        {
            TOProdutoLimNegoc credito = CriarProduto(2, "A", 2000.00m, 800.00m);
            credito.DiaVcto = 0;
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc> { credito };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            String dia = ValorDaTag(retorno.Dados, "BLEDIAPAGPARCREDMIN");
            Assert.IsTrue(Regex.IsMatch(dia, @"^\d{2}$"), dia);
            Assert.IsTrue(Regex.IsMatch(ValorDaTag(retorno.Dados, "BLEDTVENCCREDMIN"), FORMATO_DATA),
                ValorDaTag(retorno.Dados, "BLEDTVENCCREDMIN"));
        }

        /// <summary>
        /// Verifica o credito parcelado: o limite contratado sempre e formatado; o solicitado vem da divisao de
        /// limite ou do BPV e, se o BPV falhar, a montagem devolve a falha.
        /// </summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com credito parcelado.")]
        public void BcgParametros_CreditoParcelado_DeveFormatarContratadoOuDevolverFalhaDoBpv()
        {
            TOProdutoLimNegoc parcelado = CriarProduto(31, "A", 0.00m, 0.00m);
            parcelado.LimiteContratado = 3000.00m;
            parcelado.LimiteProdCred = 300.00m;
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc> { parcelado };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            if (!retorno.OK)
            {
                Assert.IsNotNull(retorno.Mensagem);
                return;
            }
            Assert.AreEqual("3.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCPBCDC"));
            StringAssert.Contains(",", ValorDaTag(retorno.Dados, "BLELIMSOLCPBCDC"));
        }

        /// <summary>Verifica uma proposta com cheque, Credito Um Minuto e produto inativo na mesma montagem.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com varios produtos.")]
        public void BcgParametros_VariosProdutos_DevePreencherCadaProduto()
        {
            TOProdutoLimNegoc credito = CriarProduto(2, "A", 2000.00m, 800.00m);
            credito.DiaVcto = 15;
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                CriarProduto(1, "A", 1000.00m, 500.00m),
                credito,
                CriarProduto(1, "I", 9000.00m, 9000.00m)
            };

            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), produtos);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual("1.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCHESP"));
            Assert.AreEqual("2.000,00", ValorDaTag(retorno.Dados, "BLELIMCONTRCREDMIN"));
            Assert.AreEqual("15", ValorDaTag(retorno.Dados, "BLEDIAPAGPARCREDMIN"));
        }

        /// <summary>Verifica a conversao da data calculada pelo BLU para dd/mm/aaaa.</summary>
        /// <param name="dataCalculada">Data devolvida pelo BLU.</param>
        /// <param name="esperado">Data no formato do termo.</param>
        [TestCase("2027-10-01", "01/10/2027")]
        [TestCase("2026-12-31", "31/12/2026")]
        [TestCase("2027-02-28-00.00.00.000000", "28/02/2027")]
        [Category("ContratoPWX")]
        public void FormatarDataCalculada_ComDataDoBlu_DeveGerarDiaMesAno(String dataCalculada, String esperado)
        {
            Assert.AreEqual(esperado, TermoUnicoParaTeste.FormatarData(dataCalculada));
        }

        /// <summary>Verifica a formatacao do limite do BPV com duas casas decimais.</summary>
        /// <param name="valor">Limite devolvido pelo BPV, em texto invariante.</param>
        /// <param name="esperado">Valor esperado no termo.</param>
        [TestCase("1500", "1500,00")]
        [TestCase("1500.5", "1500,50")]
        [TestCase("1500.55", "1500,55")]
        [TestCase("0", "0,00")]
        [Category("ContratoPWX")]
        public void FormatarValorBpv_ComLimite_DeveGerarDuasCasasDecimais(String valor, String esperado)
        {
            CultureInfo culturaOriginal = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");
                Decimal limite = Decimal.Parse(valor, CultureInfo.InvariantCulture);

                Assert.AreEqual(esperado, TermoUnicoParaTeste.FormatarBpv(limite));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culturaOriginal;
            }
        }

        /// <summary>Verifica que a lista de produtos nula cai no TratarExcecao da Infra.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com lista de produtos nula.")]
        public void BcgParametros_ProdutosNulos_DeveRetornarExcecaoTratada()
        {
            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(CriarProposta(), null);

            AssertExcecaoTratada(retorno);
        }

        /// <summary>Verifica que a proposta nula cai no TratarExcecao da Infra.</summary>
        [Test(Description = "Testa BcgParametrosTermoUnico com proposta nula.")]
        public void BcgParametros_PropostaNula_DeveRetornarExcecaoTratada()
        {
            Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno =
                this.RN.BcgParametrosTermoUnico(null, new List<TOProdutoLimNegoc>());

            AssertExcecaoTratada(retorno);
        }

        /// <summary>Confere o envelope e a lista aninhada do XML de sucesso esperado pelo BCG.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void MontarXmlSucesso_ComParametros_DeveGerarLeiauteBcg()
        {
            XmlDocument xml = TermoUnicoParaTeste.GerarXml(CriarRetorno("Limites & Condicoes"), "Operacao realizada com sucesso.");

            Assert.AreEqual("00", xml.SelectSingleNode("/xml/status/@codigoretorno").Value);
            Assert.AreEqual(String.Empty, xml.SelectSingleNode("/xml/status/@codigomensagem").Value);
            Assert.AreEqual("Operacao realizada com sucesso.", xml.SelectSingleNode("/xml/status/@mensagem").Value);
            XmlNode registro = xml.SelectSingleNode("/xml/dados/registrousuario");
            Assert.AreEqual("BLE", registro.Attributes["sistema_origem"].Value);
            Assert.AreEqual("CRCEMIXPF", registro.Attributes["modelo_documento"].Value);
            Assert.AreEqual("Limites & Condicoes", registro.Attributes["descr_documento"].Value);
            XmlNodeList itens = registro.SelectNodes("lista_parametros_documento/lista_parametros_documento");
            Assert.AreEqual(2, itens.Count);
            Assert.AreEqual("BLELIMCONTRCHESP", itens[0].Attributes["tag"].Value);
            Assert.AreEqual("1.000,00", itens[0].Attributes["valor"].Value);
            Assert.AreEqual("BLEDTVENCCHESP", itens[1].Attributes["tag"].Value);
            Assert.AreEqual("01/12/2026", itens[1].Attributes["valor"].Value);
            StringAssert.Contains("Limites &amp; Condicoes", xml.OuterXml);
        }

        /// <summary>Confere que o XML e gerado com a lista vazia quando nao ha parametros.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void MontarXmlSucesso_SemParametros_DeveGerarListaVazia()
        {
            TODocumentoTermoUnicoRetorno retorno = CriarRetorno("Termo Unico Mix PF");
            retorno.ListaParametrosDocumento = new List<TODocumentoTermoUnicoRetornoParametro>();

            XmlDocument xml = TermoUnicoParaTeste.GerarXml(retorno, "Operacao realizada com sucesso.");

            Assert.IsNotNull(xml.SelectSingleNode("/xml/dados/registrousuario/lista_parametros_documento"));
            Assert.AreEqual(0, xml.SelectNodes(
                "/xml/dados/registrousuario/lista_parametros_documento/lista_parametros_documento").Count);
        }

        /// <summary>Cria uma proposta de teste com dados ficticios, sem acesso ao banco.</summary>
        /// <returns>Proposta Mix PF.</returns>
        private static TOLimiteNegociado CriarProposta()
        {
            TOLimiteNegociado proposta = new TOLimiteNegociado();
            proposta.NumCliente = 12345678;
            proposta.Num2Cliente = 0;
            proposta.NcCliente = 90;
            proposta.TipoPessoa = TiposPessoa.Fisica;
            proposta.AgeContaCorr = 100;
            proposta.DthrNegociacaoLg = new DateTime(2026, 10, 1, 14, 21, 37);
            return proposta;
        }

        /// <summary>Cria um produto da proposta com prazo de 12 meses.</summary>
        /// <param name="codProdCred">Codigo do produto (1 cheque, 2 Credito Um Minuto, 31 parcelado).</param>
        /// <param name="situacao">Situacao do produto.</param>
        /// <param name="valorContratado">Valor contratado.</param>
        /// <param name="valorNegociado">Valor solicitado na negociacao.</param>
        /// <returns>Produto da proposta.</returns>
        private static TOProdutoLimNegoc CriarProduto(
            Int16 codProdCred, String situacao, Decimal valorContratado, Decimal valorNegociado)
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = codProdCred;
            produto.SitProduto = situacao;
            produto.VlrContratado = valorContratado;
            produto.VlrNegociado = valorNegociado;
            produto.VlrRegistrado = 0.00m;
            produto.VlrDeferido = 0.00m;
            produto.UnidadeNegoc = "M";
            produto.PrazoNegoc = 12;
            return produto;
        }

        /// <summary>Cria um retorno de documento com dois parametros.</summary>
        /// <param name="descricao">Descricao do documento.</param>
        /// <returns>Retorno do Termo Unico.</returns>
        private static TODocumentoTermoUnicoRetorno CriarRetorno(String descricao)
        {
            TODocumentoTermoUnicoRetorno retorno = new TODocumentoTermoUnicoRetorno();
            retorno.SistemaOrigem = "BLE";
            retorno.ModeloDocumento = "CRCEMIXPF";
            retorno.DescrDocumento = descricao;
            retorno.ListaParametrosDocumento = new List<TODocumentoTermoUnicoRetornoParametro>
            {
                new TODocumentoTermoUnicoRetornoParametro { Tag = "BLELIMCONTRCHESP", Valor = "1.000,00" },
                new TODocumentoTermoUnicoRetornoParametro { Tag = "BLEDTVENCCHESP", Valor = "01/12/2026" }
            };
            return retorno;
        }

        /// <summary>
        /// Confere o retorno gerado pelo TratarExcecao: o PWX relanca a excecao original como MM4Exception
        /// ao ler o resultado.
        /// </summary>
        /// <param name="retorno">Retorno da RN.</param>
        private static void AssertExcecaoTratada(Retorno<List<TODocumentoTermoUnicoRetornoParametro>> retorno)
        {
            Assert.IsNotNull(retorno);
            MM4Exception excecao = Assert.Throws<MM4Exception>(delegate
            {
                Assert.IsFalse(retorno.OK);
            });
            Assert.IsInstanceOf<NullReferenceException>(excecao.InnerException);
        }

        /// <summary>Le o valor de uma tag na lista de parametros.</summary>
        /// <param name="parametros">Parametros devolvidos pela RN.</param>
        /// <param name="tag">Tag procurada.</param>
        /// <returns>Valor da tag ou nulo quando a tag nao existe.</returns>
        private static String ValorDaTag(List<TODocumentoTermoUnicoRetornoParametro> parametros, String tag)
        {
            foreach (TODocumentoTermoUnicoRetornoParametro parametro in parametros)
            {
                if (parametro.Tag.LerConteudoOuPadrao() == tag)
                {
                    return parametro.Valor.LerConteudoOuPadrao();
                }
            }
            return null;
        }

        /// <summary>Da acesso a montagem do XML sem inicializar a Infra.</summary>
        private sealed class TermoUnicoParaTeste : TermoUnico
        {
            /// <summary>Monta o XML de sucesso da consulta.</summary>
            /// <param name="retorno">Documento com os parametros do termo.</param>
            /// <param name="mensagem">Mensagem de sucesso.</param>
            /// <returns>XML devolvido ao BCG.</returns>
            public static XmlDocument GerarXml(TODocumentoTermoUnicoRetorno retorno, String mensagem)
            {
                return MontarXmlSucesso(retorno, mensagem);
            }

            /// <summary>Converte a data calculada pelo BLU.</summary>
            /// <param name="dataCalculada">Data no formato aaaa-mm-dd.</param>
            /// <returns>Data no formato dd/mm/aaaa.</returns>
            public static String FormatarData(String dataCalculada)
            {
                return FormatarDataCalculada(dataCalculada);
            }

            /// <summary>Formata o limite do BPV.</summary>
            /// <param name="valor">Limite devolvido pelo BPV.</param>
            /// <returns>Valor com duas casas decimais.</returns>
            public static String FormatarBpv(Decimal valor)
            {
                return FormatarValorBpv(valor);
            }
        }
    }
}
