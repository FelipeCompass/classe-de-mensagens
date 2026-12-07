using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Bth.Bthstixn;
using Bergs.Bth.Bthstixn.MM4;
using Bergs.Pwx.Pwxoiexn;
using NUnit.Framework;
using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>
    /// Teste real da consulta de limite contratado consolidado com acesso ao PHA e ao banco.
    /// </summary>
    [TestFixture(
        Description = "Teste real da consulta de limite contratado consolidado.",
        Author = "Codex")]
    public class ConsultaLimiteContratadoConsolidadoRealTests :
        AbstractTesteRegraNegocio<ConsultaLimiteContratadoConsolidado>
    {
        private const String PASTA_LOG_TESTE =
            @"C:\Users\T11508\OneDrive - Banrisul S.A\Documentos";
        private const String NOME_ARQUIVO_LOG_TESTE = "LOG DO TESTE.txt";

        /// <summary>Executa a preparacao unica anterior aos testes.</summary>
        protected override void BeforeAll()
        {
        }

        /// <summary>Executa a preparacao anterior a cada teste.</summary>
        protected override void BeforeEach()
        {
        }

        /// <summary>Executa a finalizacao unica posterior aos testes.</summary>
        protected override void AfterAll()
        {
        }

        /// <summary>Executa a finalizacao posterior a cada teste.</summary>
        protected override void AfterEach()
        {
        }

        /// <summary>Informa os dados usados para conexao com o PHA no servidor de build.</summary>
        /// <returns>Identificacao do sistema e da funcionalidade testada.</returns>
        protected override TOPhaServidorBuild SetarDadosServidorBuild()
        {
            return new TOPhaServidorBuild("GLEADM", "LIMITES CREDITO");
        }

        /// <summary>
        /// Executa a consulta real, acessa o banco e permite a gravacao dos logs do fluxo completo.
        /// </summary>
        /// <remarks>
        /// CPF, agencia e conta devem representar uma massa conhecida no ambiente de testes.
        /// Em caso de sucesso, a RN grava separadamente Cheque Especial, Credito Um Minuto,
        /// Cartao de Credito, Banricompras e o total consolidado.
        /// </remarks>
        [Test(
            Description = "Consulta os limites usando PHA, banco e logs reais.",
            Author = "Codex")]
        public void ConsultarReal_ComMassaValida_DeveConsultarBancoEGravarLogs()
        {
            TOConsultaLimiteContratadoConsolidado entrada =
                new TOConsultaLimiteContratadoConsolidado();
            entrada.Cpf = "12345678901";
            entrada.Agencia = 100;
            entrada.Especie = 1;
            entrada.Conta = 1234;

            Retorno<TOConsultaLimiteContratadoConsolidado> retorno =
                this.RN.Consultar(entrada);

            String caminhoLog = this.GravarLogTeste(entrada, retorno);
            TestContext.WriteLine("Log do teste gravado em: " + caminhoLog);

            MMAssert.Sucesso(retorno);
            Assert.IsNotNull(retorno.Dados);
            Assert.IsTrue(retorno.Dados.LimiteChequeEspecial.FoiSetado);
            Assert.IsTrue(retorno.Dados.LimiteCreditoUmMinuto.FoiSetado);
            Assert.IsTrue(retorno.Dados.LimiteCartaoCredito.FoiSetado);
            Assert.IsTrue(retorno.Dados.LimiteBanricompras.FoiSetado);
            Assert.IsTrue(retorno.Dados.LimiteTotalConsolidado.FoiSetado);
            Assert.AreEqual(
                retorno.Dados.LimiteChequeEspecial.LerConteudoOuPadrao() +
                retorno.Dados.LimiteCreditoUmMinuto.LerConteudoOuPadrao() +
                retorno.Dados.LimiteCartaoCredito.LerConteudoOuPadrao() +
                retorno.Dados.LimiteBanricompras.LerConteudoOuPadrao(),
                retorno.Dados.LimiteTotalConsolidado.LerConteudoOuPadrao());
        }

        /// <summary>Grava no disco os dados de entrada e o resultado da consulta real.</summary>
        /// <param name="entrada">Dados utilizados na consulta.</param>
        /// <param name="retorno">Retorno produzido pela classe real.</param>
        /// <returns>Caminho completo do arquivo de log gerado.</returns>
        private String GravarLogTeste(
            TOConsultaLimiteContratadoConsolidado entrada,
            Retorno<TOConsultaLimiteContratadoConsolidado> retorno)
        {
            StringBuilder log = new StringBuilder();
            log.AppendLine("LOG DO TESTE - CONSULTA LIMITE CONTRATADO CONSOLIDADO");
            log.AppendLine("DataHora=" + DateTime.Now.ToString(
                "dd/MM/yyyy HH:mm:ss",
                CultureInfo.InvariantCulture));
            log.AppendLine("CPF=" + entrada.Cpf.LerConteudoOuPadrao());
            log.AppendLine("Agencia=" + entrada.Agencia.LerConteudoOuPadrao());
            log.AppendLine("Especie=" + entrada.Especie.LerConteudoOuPadrao());
            log.AppendLine("Conta=" + entrada.Conta.LerConteudoOuPadrao());
            log.AppendLine("Sucesso=" + (retorno != null && retorno.OK));

            if (retorno != null && retorno.Mensagem != null)
            {
                log.AppendLine("MensagemUsuario=" + retorno.Mensagem.ParaUsuario);
                log.AppendLine("MensagemOperador=" + retorno.Mensagem.ParaOperador);
            }

            if (retorno != null && retorno.Dados != null)
            {
                log.AppendLine("LimiteChequeEspecial=" +
                    retorno.Dados.LimiteChequeEspecial.LerConteudoOuPadrao().ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));
                log.AppendLine("LimiteCreditoUmMinuto=" +
                    retorno.Dados.LimiteCreditoUmMinuto.LerConteudoOuPadrao().ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));
                log.AppendLine("LimiteCartaoCredito=" +
                    retorno.Dados.LimiteCartaoCredito.LerConteudoOuPadrao().ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));
                log.AppendLine("LimiteBanricompras=" +
                    retorno.Dados.LimiteBanricompras.LerConteudoOuPadrao().ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));
                log.AppendLine("LimiteTotalConsolidado=" +
                    retorno.Dados.LimiteTotalConsolidado.LerConteudoOuPadrao().ToString(
                        "0.00",
                        CultureInfo.InvariantCulture));
            }

            Directory.CreateDirectory(PASTA_LOG_TESTE);
            String caminhoLog = Path.Combine(PASTA_LOG_TESTE, NOME_ARQUIVO_LOG_TESTE);
            File.WriteAllText(caminhoLog, log.ToString(), Encoding.Default);
            return caminhoLog;
        }
    }
}
