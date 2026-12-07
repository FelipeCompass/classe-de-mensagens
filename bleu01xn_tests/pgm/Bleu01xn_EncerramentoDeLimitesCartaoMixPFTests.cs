using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Bhtsmxn;
using Bergs.Bhtstixn;
using Bergs.Bhtstixn.M4;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using NUnit.Framework;
using System;
using System.IO;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>
    /// Contem os metodos de teste do fluxo de encerramento de limite cartao.
    /// </summary>
    [TestFixture(Description = "Classe de testes para o fluxo EncerramentoDeLimitesCartaoMixPF.", Author = "Codex")]
    public class EncerramentoDeLimitesCartaoMixPFTests : AbstractTester<EncerramentoDeLimitesCartaoMixPF>
    {
        protected override void BeforeAll()
        {
        }

        protected override void BeforeEach()
        {
        }

        protected override void AfterAll()
        {
        }

        protected override void AfterEach()
        {
        }

        /// <summary>
        /// Metodo para setar os dados necessarios para conexao com o PHA no servidor de build.
        /// </summary>
        /// <returns>TO com dados necessarios para conexao no servidor de build.</returns>
        protected override TOPhaServidorBuild SetarDadosServidorBuild()
        {
            return new TOPhaServidorBuild("BLE", "MENSAGENS");
        }

        /// <summary>
        /// Monta um TO basico para os cenarios de encerramento.
        /// </summary>
        private static TOLimiteNegociado CriarEntradaBasica(Int32 numCliente, Int16 ncCliente, String codOperadorEnc)
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();
            toEntrada.NumCliente = numCliente;
            toEntrada.NcCliente = ncCliente;
            toEntrada.CodOperadorEnc = codOperadorEnc;
            toEntrada.TipoPessoa = TiposPessoa.Fisica;
            return toEntrada;
        }

        /// <summary>
        /// Valida retorno de erro para campos obrigatorios.
        /// </summary>
        [Test(Description = "Testa validacao de campos obrigatorios no encerramento.", Author = "Codex")]
        public void EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal_SemDadosObrigatorios_DeveRetornarFalha()
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();

            Retorno<Int32> retorno = this.RN.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
        }

        /// <summary>
        /// Valida o retorno da mensagem 691 quando nao existir proposta ativa.
        /// </summary>
        [Test(Description = "Testa encerramento quando cliente nao possui proposta ativa.", Author = "Codex")]
        public void EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal_SemPropostaAtiva_DeveRetornarMensagem691()
        {
            // TODO: Ajustar para um CPF conhecido no banco de testes sem proposta ativa.
            TOLimiteNegociado toEntrada = CriarEntradaBasica(123456789, 0, "T11508");

            Retorno<Int32> retorno = this.RN.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(toEntrada);

            MMAssert.SucessoComMensagem<Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem>(retorno, "691");
        }

        /// <summary>
        /// Valida o retorno da mensagem 938 quando nao existir produto cartao ativo.
        /// </summary>
        [Test(Description = "Testa encerramento quando existe proposta ativa sem cartao ativo.", Author = "Codex")]
        public void EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal_SemProdutoAtivo_DeveRetornarMensagem938()
        {
            // TODO: Ajustar para um CPF conhecido no banco de testes com proposta ativa e sem produto cartao ativo.
            TOLimiteNegociado toEntrada = CriarEntradaBasica(123456789, 1, "T11508");

            Retorno<Int32> retorno = this.RN.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(toEntrada);

            MMAssert.SucessoComMensagem<Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem>(retorno, "938");
        }

        /// <summary>
        /// Valida o fluxo de sucesso do encerramento do produto.
        /// </summary>
        [Test(Description = "Testa encerramento de produto cartao com sucesso.", Author = "Codex")]
        public void EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal_ComCenarioValido_DeveEncerrarProduto()
        {
            // TODO: Ajustar para um CPF conhecido no banco de testes com proposta ativa e produto cartao ativo.
            TOLimiteNegociado toEntrada = CriarEntradaBasica(123456789, 2, "T11508");

            Retorno<Int32> retorno = this.RN.EncerrarProdutoCartaoDeUmLimiteSemAtualizacaoNoCanal(toEntrada);

            MMAssert.Sucesso(retorno);
            Assert.IsNotNull(retorno.Mensagem);
        }

        /// <summary>
        /// Gera um XML de exemplo para a entrada do servico de encerramento de limites.
        /// </summary>
        [Test(Description = "Gera XML de exemplo para o servico de encerramento de limites.", Author = "Codex")]
        public void GerarXmlExemplo_EncerramentoDeLimites()
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();
            toEntrada.NumCliente = 123456789;
            toEntrada.Num2Cliente = 0;
            toEntrada.NcCliente = 2;
            toEntrada.CodOperadorEnc = "T11508";
            toEntrada.TipoPessoa = TiposPessoa.Fisica;
            toEntrada.GravaLogHTT = "NAO";

            string xmlGerado = Conversor.Serializar<TOLimiteNegociado>(toEntrada);
            TOLimiteNegociado toDesserializado =
                Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlGerado);
            Assert.IsTrue(toDesserializado.NumCliente.FoiSetado);
            Assert.IsTrue(toDesserializado.NcCliente.FoiSetado);
            Assert.IsTrue(toDesserializado.CodOperadorEnc.FoiSetado);
            Assert.AreEqual(123456789, toDesserializado.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(2, toDesserializado.NcCliente.LerConteudoOuPadrao());
            Assert.AreEqual("T11508", toDesserializado.CodOperadorEnc.LerConteudoOuPadrao());
            string pastaSaida = @"C:\Desenvolho\BLE\branches\CRE2686P";
            if (!Directory.Exists(pastaSaida))
            {
                Directory.CreateDirectory(pastaSaida);
            }

            string caminhoArquivo = Path.Combine(pastaSaida, "xml-exemplo-encerramento-limites.xml");

            File.WriteAllText(caminhoArquivo, xmlGerado);

            Assert.IsFalse(String.IsNullOrEmpty(xmlGerado));
            Assert.IsTrue(File.Exists(caminhoArquivo));
            TestContext.WriteLine("XML gerado em: " + caminhoArquivo);
            TestContext.WriteLine(xmlGerado);
        }
    }
}
