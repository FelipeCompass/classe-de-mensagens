using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Bth.Bthstixn;
using Bergs.Bth.Bthstixn.MM4;
using Bergs.Pwx.Pwxoiexn;
using NUnit.Framework;
using System;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>
    /// Contem os metodos de teste da gravacao do UID_BJT do Termo Unico assinado (ConfirmarAssinaturaTermoUnico).
    /// </summary>
    [TestFixture(Description = "Classe de testes para o servico ConfirmarAssinaturaTermoUnico.")]
    public class ConfirmarAssinaturaTermoUnicoTests : AbstractTesteRegraNegocio<ServicosExternos>
    {
        /// <summary>
        /// cod_cliente (14 digitos, CPF com zeros a esquerda) de um cliente com proposta Mix PF vinculada ao
        /// ultimo processo BYA no ambiente de testes.
        /// </summary>
        /// <remarks>TODO: informar a massa de testes antes de executar o teste de gravacao.</remarks>
        private const String CPF_COM_PROPOSTA = "";

        /// <summary>
        /// UID_BJT de um documento assinado no ambiente de testes.
        /// </summary>
        /// <remarks>TODO: informar a massa de testes antes de executar o teste de gravacao.</remarks>
        private const String UID_BJT_ASSINADO = "";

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

        /// <summary>
        /// Valida a falha de campo obrigatorio quando o TO de entrada nao e informado.
        /// </summary>
        [Test(Description = "Testa ConfirmarAssinaturaTermoUnico com TO nulo.")]
        public void ConfirmarAssinatura_ComToNulo_DeveRetornarFalhaCampoObrigatorio()
        {
            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(null);

            MMAssert.FalhaCampoObrigatorio(retorno);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("DOCUMENTO_TERMO_UNICO_ASSINATURA"),
                retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida a falha de campo obrigatorio quando o UID_BJT nao e informado.
        /// </summary>
        [Test(Description = "Testa ConfirmarAssinaturaTermoUnico sem UID_BJT.")]
        public void ConfirmarAssinatura_SemUidBjt_DeveRetornarFalhaCampoObrigatorio()
        {
            TODocumentoTermoUnicoAssinatura entrada = CriarEntrada("00001234567890", "F");
            entrada.UidBjt = new CampoOpcional<String>();

            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(entrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("UID_BJT"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida a falha de campo obrigatorio quando o UID_BJT vem vazio ou so com espacos.
        /// </summary>
        /// <param name="uidBjt">UID_BJT informado na entrada.</param>
        [TestCase("")]
        [TestCase("   ")]
        public void ConfirmarAssinatura_ComUidBjtEmBranco_DeveRetornarFalhaCampoObrigatorio(String uidBjt)
        {
            TODocumentoTermoUnicoAssinatura entrada = CriarEntrada("00001234567890", "F");
            entrada.UidBjt = uidBjt;

            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(entrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("UID_BJT"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida a rejeicao de CPF ausente, com tamanho invalido ou com mascara.
        /// </summary>
        /// <param name="codCliente">CPF informado na entrada.</param>
        [TestCase("")]
        [TestCase("123")]
        [TestCase("012.345.678-90")]
        [TestCase("12345678000190")]
        public void ConfirmarAssinatura_ComCpfInvalido_DeveRetornarFalha(String codCliente)
        {
            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(CriarEntrada(codCliente, "F"));

            Assert.IsFalse(retorno.OK);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.AreEqual("Informe o cod_cliente com 14 digitos (CPF com zeros a esquerda).",
                retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida a rejeicao de tipo de pessoa fora do escopo pessoa fisica.
        /// </summary>
        /// <param name="tipoPessoa">Tipo de pessoa informado na entrada.</param>
        [TestCase("J")]
        [TestCase("PJ")]
        public void ConfirmarAssinatura_ComPessoaJuridica_DeveRetornarFalha(String tipoPessoa)
        {
            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(CriarEntrada("00001234567890", tipoPessoa));

            Assert.IsFalse(retorno.OK);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.AreEqual("Consulta de Termo Unico disponivel para pessoa fisica.", retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Grava o UID_BJT na proposta do ultimo processo BYA do cliente da massa de testes.
        /// </summary>
        /// <remarks>
        /// Altera a coluna ID_CONTRATO_BCG da proposta no banco de testes. Depois da execucao, conferir a
        /// reimpressao do termo pela tela de consulta do BLE.
        /// </remarks>
        [Test(Description = "Testa ConfirmarAssinaturaTermoUnico gravando o UID_BJT no banco.")]
        [Explicit("Grava no banco de testes e requer massa com proposta Mix PF.")]
        public void ConfirmarAssinatura_ComPropostaValida_DeveGravarIdContratoBcg()
        {
            if (String.IsNullOrEmpty(CPF_COM_PROPOSTA) || String.IsNullOrEmpty(UID_BJT_ASSINADO))
            {
                Assert.Ignore("Informe CPF_COM_PROPOSTA e UID_BJT_ASSINADO com a massa do ambiente de testes.");
            }

            TODocumentoTermoUnicoAssinatura entrada = CriarEntrada(CPF_COM_PROPOSTA, "F");
            entrada.UidBjt = UID_BJT_ASSINADO;

            Retorno<TODocumentoTermoUnicoRetorno> retorno = this.RN.ConfirmarAssinaturaTermoUnico(entrada);

            MMAssert.Sucesso(retorno);
            Assert.IsNotNull(retorno.Dados);
            Assert.AreEqual(CPF_COM_PROPOSTA, retorno.Dados.CodCliente.LerConteudoOuPadrao());
            Assert.AreEqual("BLE", retorno.Dados.SistemaOrigem.LerConteudoOuPadrao());
        }

        /// <summary>Cria a entrada da confirmacao de assinatura.</summary>
        /// <param name="codCliente">CPF do cliente.</param>
        /// <param name="tipoPessoa">Tipo de pessoa.</param>
        /// <returns>Entrada com um UID_BJT ficticio para os testes de validacao.</returns>
        private static TODocumentoTermoUnicoAssinatura CriarEntrada(String codCliente, String tipoPessoa)
        {
            TODocumentoTermoUnicoAssinatura entrada = new TODocumentoTermoUnicoAssinatura();
            entrada.CodCliente = codCliente;
            entrada.TipoPessoa = tipoPessoa;
            entrada.IdProcessoExecucao = 123;
            entrada.CssId = "CSS-TESTE";
            entrada.UidBjt = "6b74042b-c7f5-4cc7-b0a2-6108ad625579";
            return entrada;
        }
    }
}
