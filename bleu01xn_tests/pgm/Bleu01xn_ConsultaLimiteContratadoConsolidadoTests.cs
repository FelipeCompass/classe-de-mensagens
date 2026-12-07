using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Blessexn;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>Testes unitarios das regras da consulta de limite contratado consolidado.</summary>
    [TestFixture(Description = "Testes da consulta de limite contratado consolidado.", Author = "Codex")]
    public class ConsultaLimiteContratadoConsolidadoTests
    {
        /// <summary>RN fake exercitada pelos testes.</summary>
        private ConsultaLimiteContratadoConsolidadoFake RN { get; set; }

        /// <summary>Cria uma RN isolada antes de cada teste.</summary>
        [SetUp]
        public void PrepararCenario()
        {
            this.RN = new ConsultaLimiteContratadoConsolidadoFake();
            this.RN.LimparCenario();
        }

        /// <summary>Valida os quatro valores e o total consolidado.</summary>
        [Test(Description = "Consolida e registra cada valor separadamente.", Author = "Codex")]
        public void Consolidar_ComTodosOsProdutos_DeveSomarEGravarValoresSeparados()
        {
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                this.CriarProduto(1, 100M),
                this.CriarProduto(2, 200M),
                this.CriarProduto(3, 300M)
            };

            TOConsultaLimiteContratadoConsolidado resultado =
                this.RN.ConsolidarParaTeste(this.CriarEntrada(), produtos, 400M);

            Assert.AreEqual(100M, resultado.LimiteChequeEspecial.LerConteudoOuPadrao());
            Assert.AreEqual(200M, resultado.LimiteCreditoUmMinuto.LerConteudoOuPadrao());
            Assert.AreEqual(300M, resultado.LimiteCartaoCredito.LerConteudoOuPadrao());
            Assert.AreEqual(400M, resultado.LimiteBanricompras.LerConteudoOuPadrao());
            Assert.AreEqual(1000M, resultado.LimiteTotalConsolidado.LerConteudoOuPadrao());
            Assert.AreEqual(5, this.RN.ValoresGravados.Count);
            Assert.AreEqual(100M, this.RN.ValoresGravados["CHEQUE_ESPECIAL"]);
            Assert.AreEqual(200M, this.RN.ValoresGravados["CREDITO_UM_MINUTO"]);
            Assert.AreEqual(300M, this.RN.ValoresGravados["CARTAO_CREDITO"]);
            Assert.AreEqual(400M, this.RN.ValoresGravados["BANRICOMPRAS"]);
            Assert.AreEqual(1000M, this.RN.ValoresGravados["TOTAL_CONSOLIDADO"]);
        }

        /// <summary>Valida a regra de zero quando nao ha produtos contratados.</summary>
        [Test(Description = "Retorna total zero sem limites contratados.", Author = "Codex")]
        public void Consolidar_SemProdutos_DeveRetornarTotalZero()
        {
            TOConsultaLimiteContratadoConsolidado resultado =
                this.RN.ConsolidarParaTeste(
                    this.CriarEntrada(),
                    new List<TOProdutoLimNegoc>(),
                    Decimal.Zero);

            Assert.AreEqual(Decimal.Zero, resultado.LimiteTotalConsolidado.LerConteudoOuPadrao());
            Assert.AreEqual(5, this.RN.ValoresGravados.Count);
        }

        /// <summary>Valida o CPF obrigatorio.</summary>
        [Test(Description = "Identifica CPF invalido sem acessar a Infra.", Author = "Codex")]
        public void Validar_ComCpfInvalido_DeveIdentificarCpf()
        {
            TOConsultaLimiteContratadoConsolidado entrada = this.CriarEntrada();
            entrada.Cpf = "123";
            Assert.AreEqual("CPF", this.RN.ObterCampoInvalidoParaTeste(entrada));
        }

        /// <summary>Valida a agencia obrigatoria.</summary>
        [Test(Description = "Identifica agencia invalida sem acessar a Infra.", Author = "Codex")]
        public void Validar_ComAgenciaInvalida_DeveIdentificarAgencia()
        {
            TOConsultaLimiteContratadoConsolidado entrada = this.CriarEntrada();
            entrada.Agencia = 0;
            Assert.AreEqual("AGENCIA", this.RN.ObterCampoInvalidoParaTeste(entrada));
        }

        /// <summary>Valida a especie obrigatoria.</summary>
        [Test(Description = "Identifica especie invalida sem acessar a Infra.", Author = "Codex")]
        public void Validar_ComEspecieInvalida_DeveIdentificarEspecie()
        {
            TOConsultaLimiteContratadoConsolidado entrada = this.CriarEntrada();
            entrada.Especie = 0;
            Assert.AreEqual("ESPECIE", this.RN.ObterCampoInvalidoParaTeste(entrada));
        }

        /// <summary>Valida a conta obrigatoria.</summary>
        [Test(Description = "Identifica conta invalida sem acessar a Infra.", Author = "Codex")]
        public void Validar_ComContaInvalida_DeveIdentificarConta()
        {
            TOConsultaLimiteContratadoConsolidado entrada = this.CriarEntrada();
            entrada.Conta = 0;
            Assert.AreEqual("CONTA", this.RN.ObterCampoInvalidoParaTeste(entrada));
        }

        /// <summary>Valida a entrada nula.</summary>
        [Test(Description = "Identifica a ausencia do TO sem acessar a Infra.", Author = "Codex")]
        public void Validar_ComEntradaNula_DeveIdentificarTo()
        {
            Assert.AreEqual(
                "TO_CONSULTA_LIMITE_CONTRATADO_CONSOLIDADO",
                this.RN.ObterCampoInvalidoParaTeste(null));
        }

        /// <summary>Valida que produtos inativos nao participam da consolidacao.</summary>
        [Test(Description = "Ignora produto inativo no valor consolidado.", Author = "Codex")]
        public void Consolidar_ComProdutoInativo_DeveIgnorarValor()
        {
            TOProdutoLimNegoc produtoInativo = this.CriarProduto(3, 300M);
            produtoInativo.SitProduto = "I";
            List<TOProdutoLimNegoc> produtos = new List<TOProdutoLimNegoc>
            {
                this.CriarProduto(1, 100M),
                produtoInativo
            };

            TOConsultaLimiteContratadoConsolidado resultado =
                this.RN.ConsolidarParaTeste(this.CriarEntrada(), produtos, Decimal.Zero);

            Assert.AreEqual(Decimal.Zero, resultado.LimiteCartaoCredito.LerConteudoOuPadrao());
            Assert.AreEqual(100M, resultado.LimiteTotalConsolidado.LerConteudoOuPadrao());
        }

        /// <summary>Valida a conversao dos dados do cliente para o filtro da proposta.</summary>
        [Test(Description = "Mapeia CPF, agencia e conta para a consulta.", Author = "Codex")]
        public void PrepararConsulta_ComEntradaValida_DeveMapearIdentificacao()
        {
            TOLimiteNegociado consulta = this.RN.PrepararConsultaParaTeste(this.CriarEntrada());

            Assert.AreEqual(123456789, consulta.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(1, consulta.NcCliente.LerConteudoOuPadrao());
            Assert.AreEqual(100, consulta.AgeContaCorr.LerConteudoOuPadrao());
            Assert.AreEqual(1, consulta.EspContaCorr.LerConteudoOuPadrao());
            Assert.AreEqual(1234, consulta.CtaContaCorr.LerConteudoOuPadrao());
            Assert.AreEqual(TiposPessoa.Fisica, consulta.TipoPessoa.LerConteudoOuPadrao());
        }

        /// <summary>Valida a serializacao do contrato XML exposto pelo WebService.</summary>
        [Test(Description = "Preserva todos os campos no contrato XML.", Author = "Codex")]
        public void ContratoXml_ComTodosOsCampos_DevePreservarOsValores()
        {
            TOConsultaLimiteContratadoConsolidado original = this.CriarEntrada();
            original.LimiteChequeEspecial = 100M;
            original.LimiteCreditoUmMinuto = 200M;
            original.LimiteCartaoCredito = 300M;
            original.LimiteBanricompras = 400M;
            original.LimiteTotalConsolidado = 1000M;

            String xml = Conversor.Serializar<TOConsultaLimiteContratadoConsolidado>(original);
            TOConsultaLimiteContratadoConsolidado retorno =
                Conversor.DeserializarParaTO<TOConsultaLimiteContratadoConsolidado>(xml);

            Assert.AreEqual("12345678901", retorno.Cpf.LerConteudoOuPadrao());
            Assert.AreEqual(100, retorno.Agencia.LerConteudoOuPadrao());
            Assert.AreEqual(1, retorno.Especie.LerConteudoOuPadrao());
            Assert.AreEqual(1234, retorno.Conta.LerConteudoOuPadrao());
            Assert.AreEqual(100M, retorno.LimiteChequeEspecial.LerConteudoOuPadrao());
            Assert.AreEqual(200M, retorno.LimiteCreditoUmMinuto.LerConteudoOuPadrao());
            Assert.AreEqual(300M, retorno.LimiteCartaoCredito.LerConteudoOuPadrao());
            Assert.AreEqual(400M, retorno.LimiteBanricompras.LerConteudoOuPadrao());
            Assert.AreEqual(1000M, retorno.LimiteTotalConsolidado.LerConteudoOuPadrao());
        }

        /// <summary>Cria uma entrada valida para os cenarios.</summary>
        /// <returns>TO preenchido com CPF, agencia, especie e conta.</returns>
        private TOConsultaLimiteContratadoConsolidado CriarEntrada()
        {
            TOConsultaLimiteContratadoConsolidado entrada = new TOConsultaLimiteContratadoConsolidado();
            entrada.Cpf = "12345678901";
            entrada.Agencia = 100;
            entrada.Especie = 1;
            entrada.Conta = 1234;
            return entrada;
        }

        /// <summary>Cria um produto contratado para o cenario.</summary>
        /// <param name="codigo">Codigo do produto.</param>
        /// <param name="valor">Valor contratado.</param>
        /// <returns>Produto preenchido.</returns>
        private TOProdutoLimNegoc CriarProduto(Int16 codigo, Decimal valor)
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = codigo;
            produto.VlrContratado = valor;
            produto.SitProduto = "S";
            return produto;
        }

    }

    /// <summary>Fake que expoe regras deterministicas e captura os logs.</summary>
    public class ConsultaLimiteContratadoConsolidadoFake : ConsultaLimiteContratadoConsolidado
    {
        /// <summary>Valores capturados nas chamadas separadas de log.</summary>
        public Dictionary<String, Decimal> ValoresGravados { get; private set; }

        /// <summary>Limpa os dados configurados para o teste.</summary>
        public void LimparCenario()
        {
            this.ValoresGravados = new Dictionary<String, Decimal>();
        }

        /// <summary>Expoe a validacao pura de campos obrigatorios.</summary>
        /// <param name="entrada">Dados recebidos pela consulta.</param>
        /// <returns>Nome do campo invalido ou texto vazio.</returns>
        public String ObterCampoInvalidoParaTeste(TOConsultaLimiteContratadoConsolidado entrada)
        {
            return base.ObterCampoInvalido(entrada);
        }

        /// <summary>Expoe o mapeamento para o filtro de limite negociado.</summary>
        /// <param name="entrada">CPF, agencia e conta do cliente.</param>
        /// <returns>Filtro preenchido para consulta.</returns>
        public TOLimiteNegociado PrepararConsultaParaTeste(TOConsultaLimiteContratadoConsolidado entrada)
        {
            return base.PrepararConsultaCliente(entrada);
        }

        /// <summary>Expoe a consolidacao dos valores contratados.</summary>
        /// <param name="entrada">Identificacao do cliente.</param>
        /// <param name="produtos">Produtos contratados.</param>
        /// <param name="limiteBanricompras">Limite de Banricompras.</param>
        /// <returns>Valores separados e total.</returns>
        public TOConsultaLimiteContratadoConsolidado ConsolidarParaTeste(
            TOConsultaLimiteContratadoConsolidado entrada,
            List<TOProdutoLimNegoc> produtos,
            Decimal limiteBanricompras)
        {
            return base.ConsolidarValores(entrada, produtos, limiteBanricompras, "TESTE");
        }

        /// <summary>Captura o valor que seria enviado ao log corporativo.</summary>
        /// <param name="correlacao">Identificador da consulta.</param>
        /// <param name="origem">Origem do valor.</param>
        /// <param name="produto">Produto associado.</param>
        /// <param name="valor">Valor registrado.</param>
        /// <param name="ponto">Ponto do log.</param>
        protected override void GravarValor(
            String correlacao,
            String origem,
            String produto,
            Decimal valor,
            String ponto)
        {
            this.ValoresGravados[produto] = valor;
        }
    }
}
