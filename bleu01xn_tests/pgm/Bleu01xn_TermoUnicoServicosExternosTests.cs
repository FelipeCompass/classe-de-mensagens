using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Bth.Bthstixn;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>Testes unitarios das rotinas do Termo Unico Mix PF na classe ServicosExternos.</summary>
    [TestFixture(Description = "Classe de testes das rotinas do Termo Unico Mix PF em ServicosExternos.")]
    public class TermoUnicoServicosExternosTests : AbstractTesteRegraNegocio<ServicosExternos>
    {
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

        /// <summary>Verifica a aceitacao das identificacoes PF e a preservacao dos zeros do CPF.</summary>
        /// <param name="tipoPessoa">Identificacao de pessoa fisica recebida do BCG.</param>
        [TestCase("F")]
        [TestCase("pf")]
        [TestCase("Fisica")]
        public void ValidarIdentificacao_PessoaFisica_DeveNormalizarCpf(String tipoPessoa)
        {
            String cpf;
            String erro = ServicosExternosParaTeste.Validar(" 01234567890 ", tipoPessoa, out cpf);

            Assert.IsNull(erro);
            Assert.AreEqual("01234567890", cpf);
        }

        /// <summary>Verifica o padrao do onboarding: cod_cliente com 14 digitos, CPF com zeros a esquerda.</summary>
        /// <param name="tipoPessoa">Identificacao de pessoa fisica recebida do BCG.</param>
        [TestCase("F")]
        [TestCase("PF")]
        public void ValidarIdentificacao_CodClienteCom14Digitos_DeveExtrairCpf(String tipoPessoa)
        {
            String cpf;
            String erro = ServicosExternosParaTeste.Validar(" 00001234567890 ", tipoPessoa, out cpf);

            Assert.IsNull(erro);
            Assert.AreEqual("01234567890", cpf);
        }

        /// <summary>Verifica a rejeicao de cod_cliente com tamanho, caracteres ou CNPJ invalidos para PF.</summary>
        /// <param name="valor">Codigo do cliente informado na consulta.</param>
        [TestCase("")]
        [TestCase("123")]
        [TestCase("012345678901")]
        [TestCase("0001234567890")]
        [TestCase("000012345678901")]
        [TestCase("01234A67890")]
        [TestCase("0000123A567890")]
        [TestCase("012.345.678-90")]
        [TestCase("12345678000190")]
        public void ValidarIdentificacao_CpfInvalido_DeveRetornarErro(String valor)
        {
            String cpf;
            Assert.AreEqual("Informe o cod_cliente com 14 digitos (CPF com zeros a esquerda).",
                ServicosExternosParaTeste.Validar(valor, "F", out cpf));
        }

        /// <summary>Verifica que o servico rejeita tipo de pessoa fora do escopo PF.</summary>
        /// <param name="tipoPessoa">Tipo de pessoa informado.</param>
        [TestCase("PJ")]
        [TestCase("J")]
        public void ValidarIdentificacao_ForaDoEscopoPF_DeveRetornarErro(String tipoPessoa)
        {
            String cpf;
            Assert.AreEqual("Consulta de Termo Unico disponivel para pessoa fisica.",
                ServicosExternosParaTeste.Validar("01234567890", tipoPessoa, out cpf));
        }

        /// <summary>Confere a chave da proposta preenchida com os dados do processo BYA.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void CriarChaveProposta_ComProcessoBya_DeveUsarDataDeInicioDoBya()
        {
            DateTime inicio = new DateTime(2026, 10, 1, 14, 21, 37);

            TOLimiteNegociado proposta = ServicosExternosParaTeste.Chave(CriarProcesso(inicio));

            Assert.AreEqual(12345678, proposta.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(0, proposta.Num2Cliente.LerConteudoOuPadrao());
            Assert.AreEqual(TiposPessoa.Fisica, proposta.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(inicio, proposta.DthrNegociacaoLg.LerConteudoOuPadrao());
        }

        /// <summary>Confere o modelo, os metadados e os parametros devolvidos ao BCG.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void CriarRetorno_ComParametros_DevePreencherModeloEIdentificacao()
        {
            TODocumentoTermoUnico entrada = CriarEntrada();
            List<TODocumentoTermoUnicoRetornoParametro> parametros =
                new List<TODocumentoTermoUnicoRetornoParametro>
                {
                    new TODocumentoTermoUnicoRetornoParametro { Tag = "BLELIMCONTRCHESP", Valor = "1.000,00" },
                    new TODocumentoTermoUnicoRetornoParametro { Tag = "BLEDTVENCCHESP", Valor = "01/12/2026" }
                };

            TODocumentoTermoUnicoRetorno retorno = ServicosExternosParaTeste.Retorno(entrada, parametros);

            Assert.AreEqual("BLE", retorno.SistemaOrigem.LerConteudoOuPadrao());
            Assert.AreEqual("CRCEMIXPF", retorno.ModeloDocumento.LerConteudoOuPadrao());
            Assert.AreEqual("Termo Unico Mix PF", retorno.DescrDocumento.LerConteudoOuPadrao());
            Assert.AreEqual(123, retorno.IdProcessoExecucao.LerConteudoOuPadrao());
            Assert.AreEqual("CSS-TESTE", retorno.CssId.LerConteudoOuPadrao());
            Assert.AreEqual(entrada.DthrInicioProcesso.LerConteudoOuPadrao(),
                retorno.DthrInicioProcesso.LerConteudoOuPadrao());
            Assert.AreEqual(entrada.DthrGeracao.LerConteudoOuPadrao(), retorno.DthrGeracao.LerConteudoOuPadrao());
            Assert.AreEqual(100, retorno.CodAgencia.LerConteudoOuPadrao());
            Assert.AreEqual(35, retorno.CodEspecie.LerConteudoOuPadrao());
            Assert.AreEqual(123456, retorno.CodConta.LerConteudoOuPadrao());
            Assert.AreEqual("F", retorno.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual("00001234567890", retorno.CodCliente.LerConteudoOuPadrao());
            Assert.AreEqual(2, retorno.ListaParametrosDocumento.LerConteudoOuPadrao().Count);
            Assert.AreEqual("BLELIMCONTRCHESP=1.000,00;BLEDTVENCCHESP=01/12/2026;",
                retorno.ListaParametrosDocumentoFormatados.LerConteudoOuPadrao());
        }

        /// <summary>Verifica que o UID_BJT numerico ou alfanumerico e gravado sem espacos.</summary>
        /// <param name="uidBjt">UID_BJT recebido do BCG.</param>
        /// <param name="esperado">Texto esperado na coluna ID_CONTRATO_BCG.</param>
        [TestCase("987654321", "987654321")]
        [TestCase(" 987654321 ", "987654321")]
        [TestCase("6b74042b-c7f5-4cc7-b0a2-6108ad625579", "6b74042b-c7f5-4cc7-b0a2-6108ad625579")]
        [TestCase(" 6b74042b-c7f5-4cc7-b0a2-6108ad625579 ", "6b74042b-c7f5-4cc7-b0a2-6108ad625579")]
        [Category("ContratoPWX")]
        public void FormatarIdentificador_ComUidBjt_DeveRemoverEspacos(String uidBjt, String esperado)
        {
            Assert.AreEqual(esperado, ServicosExternosParaTeste.Formatar(uidBjt));
        }

        /// <summary>Verifica que um UID_BJT nulo, vazio ou so com espacos resulta em texto vazio.</summary>
        /// <param name="uidBjt">UID_BJT recebido do BCG.</param>
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [Category("ContratoPWX")]
        public void FormatarIdentificador_SemUidBjt_DeveRetornarVazio(String uidBjt)
        {
            Assert.AreEqual(String.Empty, ServicosExternosParaTeste.Formatar(uidBjt));
        }

        /// <summary>Verifica que o UID_BJT vai para a coluna ID_CONTRATO_BCG da proposta.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void AtribuirIdentificador_PropostaSemContrato_DevePreencherIdContratoBcg()
        {
            TOLimiteNegociado proposta = new TOLimiteNegociado();

            ServicosExternosParaTeste.Atribuir(proposta, "987654321");

            Assert.IsTrue(proposta.IdContratoBcg.FoiSetado);
            Assert.AreEqual("987654321", proposta.IdContratoBcg.LerConteudoOuPadrao());
        }

        /// <summary>Verifica que uma nova assinatura substitui o identificador gravado anteriormente.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void AtribuirIdentificador_PropostaComContrato_DeveSubstituirIdContratoBcg()
        {
            TOLimiteNegociado proposta = new TOLimiteNegociado();
            proposta.IdContratoBcg = "111111111";

            ServicosExternosParaTeste.Atribuir(proposta, "987654321");

            Assert.AreEqual("987654321", proposta.IdContratoBcg.LerConteudoOuPadrao());
        }

        /// <summary>Verifica que a gravacao do identificador preserva a chave usada na alteracao da proposta.</summary>
        [Test]
        [Category("ContratoPWX")]
        public void AtribuirIdentificador_PropostaComChave_DevePreservarChaveDaProposta()
        {
            DateTime inicio = new DateTime(2026, 10, 1, 14, 21, 37);
            TOLimiteNegociado proposta = ServicosExternosParaTeste.Chave(CriarProcesso(inicio));

            ServicosExternosParaTeste.Atribuir(proposta, "987654321");

            Assert.AreEqual(12345678, proposta.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(0, proposta.Num2Cliente.LerConteudoOuPadrao());
            Assert.AreEqual(TiposPessoa.Fisica, proposta.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(inicio, proposta.DthrNegociacaoLg.LerConteudoOuPadrao());
            Assert.AreEqual("987654321", proposta.IdContratoBcg.LerConteudoOuPadrao());
        }

        /// <summary>Confere a conversao XML da confirmacao de assinatura com o conversor do ambiente PWX e PHA.</summary>
        [Test]
        [Category("IntegracaoPWX")]
        [Explicit("Requer a instalacao do PWX e a configuracao do PHA Cliente.")]
        public void ContratoXml_ConverterAssinatura_DevePreservarUidBjt()
        {
            TODocumentoTermoUnicoAssinatura original = new TODocumentoTermoUnicoAssinatura
            {
                CodCliente = "00001234567890",
                TipoPessoa = "F",
                IdProcessoExecucao = 123,
                CssId = "CSS-TESTE",
                UidBjt = "6b74042b-c7f5-4cc7-b0a2-6108ad625579"
            };
            String xml = Conversor.Serializar<TODocumentoTermoUnicoAssinatura>(original);
            TODocumentoTermoUnicoAssinatura convertido =
                Conversor.DeserializarParaTO<TODocumentoTermoUnicoAssinatura>(xml);

            Assert.AreEqual("00001234567890", convertido.CodCliente.LerConteudoOuPadrao());
            Assert.AreEqual("F", convertido.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(123, convertido.IdProcessoExecucao.LerConteudoOuPadrao());
            Assert.AreEqual("CSS-TESTE", convertido.CssId.LerConteudoOuPadrao());
            Assert.AreEqual("6b74042b-c7f5-4cc7-b0a2-6108ad625579", convertido.UidBjt.LerConteudoOuPadrao());
        }

        /// <summary>Confere a conversao XML com o conversor do ambiente PWX e PHA.</summary>
        [Test]
        [Category("IntegracaoPWX")]
        [Explicit("Requer a instalacao do PWX e a configuracao do PHA Cliente.")]
        public void ContratoXml_ConverterEntrada_DevePreservarIdentificacao()
        {
            TODocumentoTermoUnico original = CriarEntrada();
            String xml = Conversor.Serializar<TODocumentoTermoUnico>(original);
            TODocumentoTermoUnico convertido = Conversor.DeserializarParaTO<TODocumentoTermoUnico>(xml);

            Assert.AreEqual("00001234567890", convertido.CodCliente.LerConteudoOuPadrao());
            Assert.AreEqual("F", convertido.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(123, convertido.IdProcessoExecucao.LerConteudoOuPadrao());
            Assert.AreEqual("CSS-TESTE", convertido.CssId.LerConteudoOuPadrao());
            Assert.AreEqual(100, convertido.CodAgencia.LerConteudoOuPadrao());
            Assert.AreEqual(35, convertido.CodEspecie.LerConteudoOuPadrao());
            Assert.AreEqual(123456, convertido.CodConta.LerConteudoOuPadrao());
            Assert.AreEqual(original.DthrInicioProcesso.LerConteudoOuPadrao(),
                convertido.DthrInicioProcesso.LerConteudoOuPadrao());
            Assert.AreEqual(original.DthrGeracao.LerConteudoOuPadrao(), convertido.DthrGeracao.LerConteudoOuPadrao());
        }

        /// <summary>Cria uma entrada de teste com dados ficticios.</summary>
        /// <returns>Identificacao de um processo do Termo Unico PF.</returns>
        private static TODocumentoTermoUnico CriarEntrada()
        {
            return new TODocumentoTermoUnico
            {
                CodCliente = "00001234567890",
                TipoPessoa = "F",
                IdProcessoExecucao = 123,
                CssId = "CSS-TESTE",
                CodAgencia = 100,
                CodEspecie = 35,
                CodConta = 123456,
                DthrInicioProcesso = new DateTime(2026, 10, 1, 8, 0, 0),
                DthrGeracao = new DateTime(2026, 10, 1, 9, 30, 0)
            };
        }

        /// <summary>Cria um processo BYA de teste com dados ficticios.</summary>
        /// <param name="inicio">Data e hora de inicio do processo.</param>
        /// <returns>Processo BYA de pessoa fisica.</returns>
        private static TOClienteProcBya CriarProcesso(DateTime inicio)
        {
            return new TOClienteProcBya
            {
                NumCliente = 12345678,
                Num2Cliente = 0,
                TipoPessoa = TiposPessoa.Fisica,
                DthrInicioProc = inicio
            };
        }

        /// <summary>Da acesso as rotinas protegidas do servico sem inicializar a Infra.</summary>
        private sealed class ServicosExternosParaTeste : ServicosExternos
        {
            /// <summary>Executa a validacao de identificacao do servico.</summary>
            /// <param name="codCliente">Codigo do cliente recebido do BCG.</param>
            /// <param name="tipoPessoa">Codigo do tipo de pessoa recebido do BCG.</param>
            /// <param name="cpf">CPF normalizado.</param>
            /// <returns>Erro de validacao ou nulo.</returns>
            public static String Validar(String codCliente, String tipoPessoa, out String cpf)
            {
                return ValidarIdentificacaoTermoUnico(codCliente, tipoPessoa, out cpf);
            }

            /// <summary>Monta o filtro do limite negociado.</summary>
            /// <param name="processo">Dados retornados pelo BYA.</param>
            /// <returns>Chave da proposta.</returns>
            public static TOLimiteNegociado Chave(TOClienteProcBya processo)
            {
                return CriarChavePropostaTermoUnico(processo);
            }

            /// <summary>Monta o retorno da consulta.</summary>
            /// <param name="entrada">Identificacao recebida do BCG.</param>
            /// <param name="parametros">Parametros da proposta.</param>
            /// <returns>Dados a devolver ao BCG.</returns>
            public static TODocumentoTermoUnicoRetorno Retorno(
                TODocumentoTermoUnico entrada, List<TODocumentoTermoUnicoRetornoParametro> parametros)
            {
                return CriarRetornoTermoUnico(entrada, parametros);
            }

            /// <summary>Formata o UID_BJT para a coluna da proposta.</summary>
            /// <param name="uidBjt">UID_BJT recebido do BCG.</param>
            /// <returns>Identificador formatado.</returns>
            public static String Formatar(String uidBjt)
            {
                return FormatarIdentificadorTermoUnico(uidBjt);
            }

            /// <summary>Grava o UID_BJT na proposta.</summary>
            /// <param name="proposta">Proposta que sera alterada.</param>
            /// <param name="uidBjt">Identificador do documento no BJT.</param>
            public static void Atribuir(TOLimiteNegociado proposta, String uidBjt)
            {
                AtribuirIdentificadorTermoUnico(proposta, uidBjt);
            }
        }
    }
}
