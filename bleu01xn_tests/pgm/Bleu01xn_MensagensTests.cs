using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blesmsxn;
using Bergs.Bhtsmxn;
using Bergs.Bhtstixn;
using Bergs.Bhtstixn.M4;
using Bergs.Pwx.Pwxoiexn;
using NUnit.Framework;
using System;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>
    /// Contem os metodos de teste da classe Mensagens.
    /// </summary>
    [TestFixture(Description = "Classe de testes para a classe RN Mensagens.", Author = "Codex")]
    public class MensagensTests : AbstractTester<Bergs.Ble.Blesmsxn.Mensagens>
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
        /// Valida o retorno de uma mensagem cadastrada na tabela BLE.MENSAGEM.
        /// </summary>
        [Test(Description = "Testa o metodo ObterMensagem(Int16) com mensagem existente.", Author = "Codex")]
        public void ObterMensagem_ComCodigoExistente_DeveRetornarDescricao()
        {
            Int16 codMensagem = 691;

            // TODO: Ajustar o codigo da mensagem conforme o registro disponivel no banco de testes.
            Retorno<String> retorno = this.RN.ObterMensagem(codMensagem);

            MMAssert.Sucesso(retorno);
            MMAssert.SucessoNotEmpty(retorno);
        }

        /// <summary>
        /// Valida o comportamento para codigo sem cadastro.
        /// </summary>
        [Test(Description = "Testa o metodo ObterMensagem(Int16) com mensagem sem cadastro.", Author = "Codex")]
        public void ObterMensagem_ComCodigoInexistente_DeveRetornarSucessoComDescricaoVazia()
        {
            Int16 codMensagem = 9999;

            Retorno<String> retorno = this.RN.ObterMensagem(codMensagem);

            MMAssert.Sucesso(retorno);
            Assert.AreEqual(String.Empty, retorno.Dados);
        }

        /// <summary>
        /// Valida o construtor simples da classe pgm.Mensagem.
        /// </summary>
        [Test(Description = "Testa o construtor simples da classe Mensagem.", Author = "Codex")]
        public void Mensagem_ConstrutorSimples_DevePopularIdentificadorETextos()
        {
            Int16 codMensagem = 691;
            String descricao = "Mensagem de teste";

            Bergs.Ble.Blesmsxn.pgm.Mensagem mensagem = new Bergs.Ble.Blesmsxn.pgm.Mensagem(codMensagem, descricao);

            Assert.IsNotNull(mensagem);
            Assert.AreEqual(codMensagem.ToString(), mensagem.Identificador);
            Assert.AreEqual(descricao, mensagem.ParaOperador);
            Assert.AreEqual(descricao, mensagem.ParaUsuario);
        }
    }
}
