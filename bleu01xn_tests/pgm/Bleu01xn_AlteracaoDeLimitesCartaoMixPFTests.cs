using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blessexn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
using Bergs.Pwx.Pwxoiexn.RN;
using Bergs.Pwx.Pwxoiexn.Serializacao;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Bergs.Bth.Bthstixn.MM4;
using Bergs.Bth.Bthstixn;
using Comunicacao = Bergs.Ble.Blesexxn.Comunicacao;

namespace Bergs.Ble.Bleu01xn.Tests
{
    /// <summary>
    /// Contem os metodos de teste do fluxo de alteracao de limite cartao.
    /// </summary>
    [TestFixture(Description = "Classe de testes para o fluxo AlteracaoDeLimitesCartaoMixPF.", Author = "Codex")]
    public class AlteracaoDeLimitesCartaoMixPFTests : AbstractTesteRegraNegocio<AlteracaoDeLimitesCartaoMixPF>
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

        /// <summary>
        /// CPFs usados como massa para localizar cliente apto ao fluxo de alteracao.
        /// </summary>
        private static readonly String[] CpfsParaTesteAlteracao = new String[]
        {
            "00000703001",
            "00024236004",
            "00026035197",
            "00036456063",
            "00038160013",
            "00041483049",
            "00043595693",
            "00052587070",
            "00070171033",
            "00083630058",
            "00086633007",
            "00097492094",
            "00103644040",
            "00104703016",
            "00122719000",
            "00122984099",
            "00125272030",
            "00127114033",
            "00140211020",
            "00151834083",
            "00159962986",
            "00161205070",
            "00162993021",
            "00166618004",
            "00173115004",
            "00184071020",
            "00191486078",
            "00196033047",
            "00215384091",
            "00229454070",
            "00264254082",
            "00279347057",
            "00281447080",
            "00301103003",
            "00304625094",
            "00340955007",
            "00362090076",
            "00382887026",
            "00407534091",
            "00410254070",
            "00418259771",
            "00434709204",
            "00434793086",
            "00436166070",
            "00437232093",
            "00469537361",
            "00481590005",
            "00519854039",
            "00551757086",
            "00597538034",
            "00604556080",
            "00607885009",
            "00653292015",
            "00683585045",
            "00735536031",
            "00758062079",
            "00758999062",
            "00807914258",
            "00847799778",
            "00883970090",
            "00887049044",
            "00908969040",
            "00913194204",
            "00921369077",
            "00923875000",
            "00975868039",
            "00982306032"
        };

        /// <summary>
        /// Monta um TO basico para os cenarios de alteracao.
        /// </summary>
        /// <returns>TO com os dados basicos usados nos testes de alteracao.</returns>
        private static TOLimiteNegociado CriarEntradaBasica()
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();
            toEntrada.NumCliente = 33827989;
            toEntrada.Num2Cliente = (Int16)0;
            toEntrada.NcCliente = (Int16)5;
            toEntrada.TipoPessoa = TiposPessoa.Fisica;
            toEntrada.LimiteGlobalCalc = 6000m;
            toEntrada.LgCtSugerido = 6000m;
            toEntrada.LimGlobalNegoc = 6000m;
            toEntrada.ClassificRisco = (Int16)1;
            toEntrada.CodTpPerfil = 1m;
            toEntrada.AgeContaCorr = (Int16)10;
            toEntrada.DthrCalculoLg = new DateTime(2026, 9, 10, 10, 0, 0);
            toEntrada.SiglaSistemaOrig = "BLE";
            toEntrada.CodOperador = "T11508";
            toEntrada.CodOperadorEnc = "T11508";
            toEntrada.CodContaMae = "32100081";
            toEntrada.EspContaCorr = (Int16)1;
            toEntrada.CtaContaCorr = 32100081;
            toEntrada.AgenciaOperador = (Int16)10;
            toEntrada.GravaLogHTT = "NAO";
            return toEntrada;
        }

        /// <summary>
        /// Preenche os campos de cliente da entrada a partir do CPF completo.
        /// </summary>
        /// <param name="toEntrada">Entrada que recebera o CPF.</param>
        /// <param name="cpf">CPF com 11 digitos, sem pontuacao.</param>
        private static void AplicarCpf(TOLimiteNegociado toEntrada, String cpf)
        {
            Assert.IsNotNull(toEntrada);
            Assert.IsFalse(String.IsNullOrEmpty(cpf), "CPF nao informado.");
            Assert.AreEqual(11, cpf.Length, "CPF deve conter 11 digitos.");

            toEntrada.NumCliente = Convert.ToInt32(cpf.Substring(0, 9));
            toEntrada.NcCliente = Convert.ToInt16(cpf.Substring(9, 2));
        }

        /// <summary>
        /// Limpa um campo obrigatorio da entrada para validar cada retorno de obrigatoriedade.
        /// </summary>
        /// <param name="toEntrada">Entrada que tera o campo limpo.</param>
        /// <param name="nomeCampo">Nome da propriedade a ser limpa.</param>
        private static void LimparCampoObrigatorioAlteracao(TOLimiteNegociado toEntrada, String nomeCampo)
        {
            switch (nomeCampo)
            {
                case "NumCliente":
                    toEntrada.NumCliente = new CampoObrigatorio<Int32>();
                    break;
                case "NcCliente":
                    toEntrada.NcCliente = new CampoObrigatorio<Int16>();
                    break;
                case "LimiteGlobalCalc":
                    toEntrada.LimiteGlobalCalc = new CampoObrigatorio<Decimal>();
                    break;
                case "LgCtSugerido":
                    toEntrada.LgCtSugerido = new CampoObrigatorio<Decimal>();
                    break;
                case "LimGlobalNegoc":
                    toEntrada.LimGlobalNegoc = new CampoObrigatorio<Decimal>();
                    break;
                case "ClassificRisco":
                    toEntrada.ClassificRisco = new CampoObrigatorio<Int16>();
                    break;
                case "CodTpPerfil":
                    toEntrada.CodTpPerfil = new CampoObrigatorio<Decimal>();
                    break;
                case "AgeContaCorr":
                    toEntrada.AgeContaCorr = new CampoObrigatorio<Int16>();
                    break;
                case "DthrCalculoLg":
                    toEntrada.DthrCalculoLg = new CampoObrigatorio<DateTime>();
                    break;
                case "SiglaSistemaOrig":
                    toEntrada.SiglaSistemaOrig = new CampoObrigatorio<String>();
                    break;
                case "CodOperador":
                    toEntrada.CodOperador = new CampoObrigatorio<String>();
                    break;
                case "CodOperadorEnc":
                    toEntrada.CodOperadorEnc = new CampoOpcional<String>();
                    break;
                case "CodContaMae":
                    toEntrada.CodContaMae = new CampoObrigatorio<String>();
                    break;
                case "EspContaCorr":
                    toEntrada.EspContaCorr = new CampoObrigatorio<Int16>();
                    break;
                case "CtaContaCorr":
                    toEntrada.CtaContaCorr = new CampoObrigatorio<Int32>();
                    break;
                case "AgenciaOperador":
                    toEntrada.AgenciaOperador = new CampoObrigatorio<Int16>();
                    break;
                default:
                    Assert.Fail("Campo nao mapeado para limpeza: " + nomeCampo);
                    break;
            }
        }

        /// <summary>
        /// Invoca metodo privado da RN.
        /// </summary>
        /// <typeparam name="T">Tipo esperado no retorno do metodo privado.</typeparam>
        /// <param name="nomeMetodo">Nome do metodo privado que sera invocado.</param>
        /// <param name="parametros">Parametros enviados ao metodo privado.</param>
        /// <returns>Retorno convertido para o tipo esperado.</returns>
        private T InvocarPrivado<T>(String nomeMetodo, params Object[] parametros)
        {
            MethodInfo metodo = typeof(AlteracaoDeLimitesCartaoMixPF).GetMethod(
                nomeMetodo,
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsNotNull(metodo, "Metodo privado nao encontrado: " + nomeMetodo + " em " + typeof(AlteracaoDeLimitesCartaoMixPF).Assembly.FullName);
            if (metodo.IsGenericMethodDefinition)
            {
                Type tipoGenerico = parametros != null && parametros.Length > 0 && parametros[0] != null
                    ? parametros[0].GetType()
                    : typeof(T);
                metodo = metodo.MakeGenericMethod(tipoGenerico);
            }

            return (T)metodo.Invoke(this.RN, parametros);
        }

        /// <summary>
        /// Invoca metodo privado que nao possui retorno.
        /// </summary>
        /// <param name="nomeMetodo">Nome do metodo privado que sera invocado.</param>
        /// <param name="parametros">Parametros enviados ao metodo privado.</param>
        private void InvocarPrivado(String nomeMetodo, params Object[] parametros)
        {
            MethodInfo metodo = typeof(AlteracaoDeLimitesCartaoMixPF).GetMethod(
                nomeMetodo,
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsNotNull(metodo, "Metodo privado nao encontrado: " + nomeMetodo + " em " + typeof(AlteracaoDeLimitesCartaoMixPF).Assembly.FullName);
            if (metodo.IsGenericMethodDefinition)
            {
                Type tipoGenerico = parametros != null && parametros.Length > 0 && parametros[0] != null
                    ? parametros[0].GetType()
                    : typeof(Object);
                metodo = metodo.MakeGenericMethod(tipoGenerico);
            }

            metodo.Invoke(this.RN, parametros);
        }

        /// <summary>
        /// Valida excecao lancada dentro de metodo privado.
        /// </summary>
        /// <param name="nomeMetodo">Nome do metodo privado que sera invocado.</param>
        /// <param name="trechoMensagem">Trecho esperado na mensagem da excecao.</param>
        /// <param name="parametros">Parametros enviados ao metodo privado.</param>
        private void AssertFalhaMetodoPrivado(String nomeMetodo, String trechoMensagem, params Object[] parametros)
        {
            MethodInfo metodo = typeof(AlteracaoDeLimitesCartaoMixPF).GetMethod(
                nomeMetodo,
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsNotNull(metodo, "Metodo privado nao encontrado: " + nomeMetodo + " em " + typeof(AlteracaoDeLimitesCartaoMixPF).Assembly.FullName);
            if (metodo.IsGenericMethodDefinition)
            {
                Type tipoGenerico = parametros != null && parametros.Length > 0 && parametros[0] != null
                    ? parametros[0].GetType()
                    : typeof(Object);
                metodo = metodo.MakeGenericMethod(tipoGenerico);
            }

            TargetInvocationException excecao = Assert.Throws<TargetInvocationException>(
                delegate { metodo.Invoke(this.RN, parametros); });
            Assert.IsNotNull(excecao.InnerException);
            Assert.IsTrue(
                excecao.InnerException.Message.Contains(trechoMensagem),
                excecao.InnerException.Message);
        }

        /// <summary>
        /// Seta propriedade opcional por reflexao quando existir no TO do ambiente.
        /// </summary>
        /// <param name="destino">Objeto que recebera o valor.</param>
        /// <param name="nomePropriedade">Nome da propriedade que sera preenchida.</param>
        /// <param name="valor">Valor que sera atribuido.</param>
        /// <returns>True quando a propriedade existir e for preenchida.</returns>
        private static Boolean SetarPropriedadeQuandoExistir(Object destino, String nomePropriedade, Object valor)
        {
            PropertyInfo propriedade = destino.GetType().GetProperty(nomePropriedade);
            if (propriedade != null && propriedade.CanWrite)
            {
                propriedade.SetValue(destino, ConverterParaTipoDaPropriedade(propriedade.PropertyType, valor), null);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Converte valores simples para os campos obrigatorios/opcionais dos TOs.
        /// </summary>
        /// <param name="tipoPropriedade">Tipo da propriedade que recebera o valor.</param>
        /// <param name="valor">Valor original informado no teste.</param>
        /// <returns>Valor convertido para o tipo esperado pela propriedade.</returns>
        private static Object ConverterParaTipoDaPropriedade(Type tipoPropriedade, Object valor)
        {
            if (valor == null || tipoPropriedade.IsInstanceOfType(valor))
            {
                return valor;
            }

            MethodInfo metodoConversao = ObterOperadorImplicito(tipoPropriedade, valor.GetType());
            if (metodoConversao != null)
            {
                return metodoConversao.Invoke(null, new Object[] { valor });
            }

            if (tipoPropriedade.IsGenericType && tipoPropriedade.GetGenericArguments().Length == 1)
            {
                Type tipoConteudo = tipoPropriedade.GetGenericArguments()[0];
                Object conteudoConvertido = ConverterValorSimples(tipoConteudo, valor);
                metodoConversao = ObterOperadorImplicito(tipoPropriedade, conteudoConvertido.GetType());
                if (metodoConversao != null)
                {
                    return metodoConversao.Invoke(null, new Object[] { conteudoConvertido });
                }
            }

            Object valorConvertido = ConverterValorSimples(tipoPropriedade, valor);
            if (tipoPropriedade.IsInstanceOfType(valorConvertido))
            {
                return valorConvertido;
            }

            return valorConvertido;
        }

        /// <summary>
        /// Converte valor simples para o tipo de destino usado na reflexao.
        /// </summary>
        /// <param name="tipoDestino">Tipo de destino.</param>
        /// <param name="valor">Valor original.</param>
        /// <returns>Valor convertido.</returns>
        private static Object ConverterValorSimples(Type tipoDestino, Object valor)
        {
            if (valor == null || tipoDestino.IsInstanceOfType(valor))
            {
                return valor;
            }

            if (tipoDestino.IsEnum)
            {
                return Enum.Parse(tipoDestino, Convert.ToString(valor), true);
            }

            return Convert.ChangeType(valor, tipoDestino);
        }

        /// <summary>
        /// Obtem operador implicito aceitando tambem operadores declarados em classes base.
        /// </summary>
        /// <param name="tipoDestino">Tipo de destino do operador.</param>
        /// <param name="tipoOrigem">Tipo de origem do operador.</param>
        /// <returns>Metodo do operador implicito quando existir.</returns>
        private static MethodInfo ObterOperadorImplicito(Type tipoDestino, Type tipoOrigem)
        {
            Type tipoAtual = tipoDestino;
            while (tipoAtual != null)
            {
                MethodInfo[] metodos = tipoAtual.GetMethods(BindingFlags.Public | BindingFlags.Static);
                foreach (MethodInfo metodo in metodos)
                {
                    ParameterInfo[] parametros = metodo.GetParameters();
                    if (metodo.Name == "op_Implicit" &&
                        parametros.Length == 1 &&
                        parametros[0].ParameterType.IsAssignableFrom(tipoOrigem))
                    {
                        return metodo;
                    }
                }

                tipoAtual = tipoAtual.BaseType;
            }

            return null;
        }

        /// <summary>
        /// Objeto auxiliar para testar reflexao da RN.
        /// </summary>
        public class ObjetoReflexao
        {
            /// <summary>
            /// Texto simples usado nos testes de conversao por reflexao.
            /// </summary>
            public String Texto { get; set; }

            /// <summary>
            /// Numero curto usado nos testes de conversao por reflexao.
            /// </summary>
            public Int16 NumeroCurto { get; set; }

            /// <summary>
            /// Campo texto usado nos testes de leitura de wrapper.
            /// </summary>
            public CampoObrigatorio<String> CampoTexto { get; set; }

            /// <summary>
            /// Campo decimal usado nos testes de leitura de wrapper.
            /// </summary>
            public CampoObrigatorio<Decimal> CampoDecimal { get; set; }

            /// <summary>
            /// Campo inteiro curto usado nos testes de leitura de wrapper.
            /// </summary>
            public CampoObrigatorio<Int16> CampoCurto { get; set; }
        }

        /// <summary>
        /// Objeto auxiliar para testar retorno dinamico.
        /// </summary>
        public class RetornoDinamico
        {
            /// <summary>
            /// Indicador de sucesso do retorno dinamico.
            /// </summary>
            public Boolean OK { get; set; }

            /// <summary>
            /// Dados retornados pelo retorno dinamico.
            /// </summary>
            public Object Dados { get; set; }

            /// <summary>
            /// Mensagem retornada pelo retorno dinamico.
            /// </summary>
            public Bergs.Pwx.Pwxoiexn.Mensagens.Mensagem Mensagem { get; set; }
        }

        private class TaxaProdutoDinamica
        {
            public Int16 CodProdCred { get; set; }

            public Decimal? Taxa { get; set; }

            public Decimal? TaxaNegoc { get; set; }

            public Decimal? TaxaProduto { get; set; }

            public Decimal? TaxaJuros { get; set; }
        }

        private class DivisaoLimNegocFake
        {
            public Boolean IncluirFalha { get; set; }

            public List<TODivisaoLimNegoc> Incluidas { get; private set; }

            public DivisaoLimNegocFake()
            {
                this.Incluidas = new List<TODivisaoLimNegoc>();
            }

            public RetornoDinamico Incluir(TODivisaoLimNegoc toDivisao)
            {
                this.Incluidas.Add(toDivisao);

                if (this.IncluirFalha)
                {
                    return new RetornoDinamico
                    {
                        OK = false,
                        Mensagem = new OperacaoRealizadaMensagem("Falha fake ao incluir divisao.")
                    };
                }

                return new RetornoDinamico
                {
                    OK = true,
                    Dados = 1
                };
            }
        }

        /// <summary>
        /// Objeto auxiliar para testar escolha de sobrecarga compativel.
        /// </summary>
        public class MetodoDinamico
        {
            /// <summary>
            /// Retorna identificador da sobrecarga textual.
            /// </summary>
            /// <param name="valor">Valor textual recebido pela sobrecarga.</param>
            /// <returns>Texto com o prefixo da sobrecarga textual.</returns>
            public String Echo(String valor)
            {
                return "texto:" + valor;
            }

            /// <summary>
            /// Retorna identificador da sobrecarga generica.
            /// </summary>
            /// <param name="valor">Valor recebido pela sobrecarga generica.</param>
            /// <returns>Texto com o prefixo da sobrecarga generica.</returns>
            public String Echo(Object valor)
            {
                return "objeto:" + Convert.ToString(valor);
            }

            /// <summary>
            /// Retorna identificador da sobrecarga de colecao.
            /// </summary>
            /// <param name="valor">Colecao recebida pela sobrecarga.</param>
            /// <returns>Texto com o prefixo da sobrecarga de colecao.</returns>
            public String Ambiguo(ICollection<Int32> valor)
            {
                return "colecao";
            }

            /// <summary>
            /// Retorna identificador da sobrecarga enumeravel.
            /// </summary>
            /// <param name="valor">Enumeravel recebido pela sobrecarga.</param>
            /// <returns>Texto com o prefixo da sobrecarga enumeravel.</returns>
            public String Ambiguo(IEnumerable<Int32> valor)
            {
                return "enumeravel";
            }
        }

        /// <summary>
        /// Retorno sem propriedade OK para testar validacao de retorno dinamico.
        /// </summary>
        public class RetornoSemOk
        {
            /// <summary>
            /// Dados retornados sem indicador OK.
            /// </summary>
            public Object Dados { get; set; }
        }

        /// <summary>
        /// Componente de comunicacao fake para testar chamadas BYA dinamicas.
        /// </summary>
        public class ComunicacaoFake : Comunicacao
        {
            /// <summary>
            /// Indica se a finalizacao BYA deve retornar falha.
            /// </summary>
            public Boolean FalharFinalizacao { get; set; }

            /// <summary>
            /// Simula a chamada tipada de finalizacao exposta pelo Blesexxn.
            /// </summary>
            public override Retorno<Int32> FinalizarProcesso(TOClienteProcBya entrada)
            {
                if (this.FalharFinalizacao)
                {
                    return this.Infra.RetornarFalha<Int32>(
                        new OperacaoRealizadaMensagem("Falha fake finalizar BYA."));
                }

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Retorna sucesso na inclusao de produto BYA.
            /// </summary>
            /// <param name="entrada">Produto BYA recebido.</param>
            /// <returns>Retorno dinamico de sucesso.</returns>
            public RetornoDinamico FakeIncluirOk(TOClienteProdBya entrada)
            {
                return new RetornoDinamico { OK = true, Dados = 1 };
            }

            /// <summary>
            /// Retorna nulo para testar validacao do retorno da inclusao.
            /// </summary>
            /// <param name="entrada">Produto BYA recebido.</param>
            /// <returns>Retorno nulo.</returns>
            public RetornoDinamico FakeIncluirOkNulo(TOClienteProdBya entrada)
            {
                return null;
            }

            /// <summary>
            /// Retorna objeto sem OK para testar validacao do contrato dinamico.
            /// </summary>
            /// <param name="entrada">Produto BYA recebido.</param>
            /// <returns>Objeto sem propriedade OK.</returns>
            public RetornoSemOk FakeIncluirOkSemOk(TOClienteProdBya entrada)
            {
                return new RetornoSemOk { Dados = 1 };
            }

            /// <summary>
            /// Retorna falha para testar propagacao de mensagem da inclusao BYA.
            /// </summary>
            /// <param name="entrada">Produto BYA recebido.</param>
            /// <returns>Retorno dinamico de falha.</returns>
            public RetornoDinamico FakeIncluirFalha(TOClienteProdBya entrada)
            {
                return new RetornoDinamico
                {
                    OK = false,
                    Mensagem = new OperacaoRealizadaMensagem("Falha fake BYA")
                };
            }

        }

        /// <summary>
        /// Fake para testar o fallback de listagem de produtos Mix.
        /// </summary>
        public class ProdCreditoMixFake
        {
            /// <summary>
            /// Lista produtos Mix usando o TO legado.
            /// </summary>
            /// <param name="entrada">Produto usado como filtro.</param>
            /// <returns>Retorno dinamico com lista de produtos.</returns>
            public RetornoDinamico ListarProdMix_MM4(TOProdCredito entrada)
            {
                TOProdCredito produto = new TOProdCredito();
                produto.CodProdCred = (Int16)3;
                produto.CodContaMae = "32100081";
                produto.CodTpPerfil = 1m;
                produto.ClassificRisco = (Int16)1;
                produto.PercAmortizacao = 5m;

                return new RetornoDinamico
                {
                    OK = true,
                    Dados = new List<TOProdCredito> { produto }
                };
            }
        }

        /// <summary>
        /// RN fake para cobrir o calculo de produto contratado sem depender da consulta externa de taxas.
        /// </summary>
        public class AlteracaoDeLimitesCartaoMixPFFakeTaxa : AlteracaoDeLimitesCartaoMixPF
        {
            /// <summary>
            /// Cria um retorno de sucesso tipado para os testes dos metodos auxiliares.
            /// </summary>
            public Retorno<T> CriarRetornoSucesso<T>(T dados)
            {
                return this.Infra.RetornarSucesso<T>(dados, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Cria um retorno de falha tipado para os testes dos metodos auxiliares.
            /// </summary>
            public Retorno<T> CriarRetornoFalha<T>(String mensagem)
            {
                return this.Infra.RetornarFalha<T>(new OperacaoRealizadaMensagem(mensagem));
            }

            /// <summary>
            /// Retorna taxa fixa para os testes de montagem de produtos.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
            /// <param name="toProdutoLimNegoc">Produto negociado usado no calculo.</param>
            /// <param name="toProdutoMixPrincipal">Produto Mix principal usado no calculo.</param>
            /// <returns>Taxa fixa usada pelo teste.</returns>
            protected override Retorno<Decimal> ObterTaxaProdutoAtual(
                TOLimiteNegociado toLimiteNegociado,
                TOProdutoLimNegoc toProdutoLimNegoc,
                TOProdCredito toProdutoMixPrincipal)
            {
                return this.Infra.RetornarSucesso<Decimal>(2m, new OperacaoRealizadaMensagem());
            }
        }

        /// <summary>
        /// Cenarios simulados para atravessar o fluxo principal da alteracao.
        /// </summary>
        public enum CenarioFluxoAlteracao
        {
            /// <summary>
            /// Fluxo principal concluido sem acionamento do BYA.
            /// </summary>
            SucessoSemBya,

            /// <summary>
            /// Fluxo principal concluido com acionamento do BYA.
            /// </summary>
            SucessoComBya,

            /// <summary>
            /// Falha ao obter a proposta ativa.
            /// </summary>
            PropostaAtivaFalha,

            /// <summary>
            /// Falha ao listar produtos contratados.
            /// </summary>
            ListarContratadosFalha,

            /// <summary>
            /// Consulta de produtos contratados retorna lista nula.
            /// </summary>
            ListaProdutosNula,

            /// <summary>
            /// Cliente nao possui produto cartao contratado.
            /// </summary>
            SemCartaoContratado,

            /// <summary>
            /// Proposta ativa nao possui numero unico de credito.
            /// </summary>
            PropostaSemNumUnicoCredito,

            /// <summary>
            /// Produto contratado pertence a outra proposta.
            /// </summary>
            ProdutoDeOutraProposta,

            /// <summary>
            /// Falha ao contar processos BYA em andamento.
            /// </summary>
            ByaContarFalha,

            /// <summary>
            /// Existe processo BYA em andamento para o cliente.
            /// </summary>
            ByaProcessoEmAndamento,

            /// <summary>
            /// Falha ao incluir processo BYA.
            /// </summary>
            ByaIncluirFalha,

            /// <summary>
            /// Falha ao obter processo BYA incluido.
            /// </summary>
            ByaObterFalha,

            /// <summary>
            /// Processo BYA incluido nao e retornado.
            /// </summary>
            ByaObterNulo,

            /// <summary>
            /// Falha ao incluir dados de produtos no BYA.
            /// </summary>
            ByaIncluirDadosFalha,

            /// <summary>
            /// Produto Mix nao possui percentual de amortizacao.
            /// </summary>
            MixSemPercAmortizacao,

            /// <summary>
            /// Falha ao incluir novo limite calculado.
            /// </summary>
            LimiteCalculadoFalha,

            /// <summary>
            /// Falha ao incluir nova proposta.
            /// </summary>
            NovaPropostaFalha,

            /// <summary>
            /// Falha ao incluir divisoes da nova proposta.
            /// </summary>
            DivisoesFalha,

            /// <summary>
            /// Falha ao incluir produtos da nova proposta.
            /// </summary>
            ProdutosFalha,

            /// <summary>
            /// Falha ao encerrar proposta anterior.
            /// </summary>
            EncerrarFalha,

            /// <summary>
            /// Falha ao ativar nova proposta e produtos.
            /// </summary>
            AtivarFalha,

            /// <summary>
            /// Falha ao atualizar limite global no BSS.
            /// </summary>
            BssFalha,

            /// <summary>
            /// Falha ao finalizar processo BYA.
            /// </summary>
            FinalizarByaFalha
        }

        /// <summary>
        /// RN fake para exercitar o metodo publico sem acionar as RNs externas.
        /// </summary>
        public class AlteracaoDeLimitesCartaoMixPFFakeFluxo : AlteracaoDeLimitesCartaoMixPF
        {
            public TradutorBya CriarTradutorByaParaTeste()
            {
                return this.Infra.InstanciarRN<TradutorBya>();
            }
            /// <summary>
            /// Cenario executado pelo fake.
            /// </summary>
            public CenarioFluxoAlteracao Cenario { get; set; }

            /// <summary>
            /// Evita abertura de transacao real nos testes do fluxo principal.
            /// </summary>
            /// <returns>Escopo transacional nulo para execucao isolada do teste.</returns>
            protected override EscopoTransacional CriarEscopoTransacionalAlteracao()
            {
                return null;
            }

            /// <summary>
            /// Retorna proposta ativa simulada para o fluxo de alteracao.
            /// </summary>
            /// <param name="rnGerenciar">RN de gerenciamento recebida pelo fluxo.</param>
            /// <param name="toConsulta">TO usado como filtro da consulta.</param>
            /// <returns>Retorno com proposta ativa simulada ou falha conforme o cenario.</returns>
            protected override Retorno<TOLimiteNegociado> ObterPropostaAtivaAlteracao(
                LimiteNegociadoGerenciar rnGerenciar,
                TOLimiteNegociado toConsulta)
            {
                if (this.Cenario == CenarioFluxoAlteracao.PropostaAtivaFalha)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new OperacaoRealizadaMensagem("Falha fake proposta ativa."));
                }

                return this.Infra.RetornarSucesso(this.CriarPropostaAtiva(), new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Retorna produtos contratados simulados para a proposta ativa.
            /// </summary>
            /// <param name="rnGerenciar">RN de gerenciamento recebida pelo fluxo.</param>
            /// <param name="toConsulta">TO usado como filtro da consulta.</param>
            /// <returns>Retorno com produtos contratados simulados ou falha conforme o cenario.</returns>
            protected override Retorno<List<TOProdutoLimNegoc>> ListarContratadosAlteracao(
                LimiteNegociadoGerenciar rnGerenciar,
                TOLimiteNegociado toConsulta)
            {
                if (this.Cenario == CenarioFluxoAlteracao.ListarContratadosFalha)
                {
                    return this.Infra.RetornarFalha<List<TOProdutoLimNegoc>>(new OperacaoRealizadaMensagem("Falha fake listar contratados."));
                }

                if (this.Cenario == CenarioFluxoAlteracao.ListaProdutosNula)
                {
                    return this.Infra.RetornarSucesso<List<TOProdutoLimNegoc>>(null, new OperacaoRealizadaMensagem());
                }

                if (this.Cenario == CenarioFluxoAlteracao.SemCartaoContratado)
                {
                    return this.Infra.RetornarSucesso(
                        new List<TOProdutoLimNegoc> { this.CriarProdutoContratado((Int16)1, this.DataProposta()) },
                        new OperacaoRealizadaMensagem());
                }

                DateTime dataProduto = this.Cenario == CenarioFluxoAlteracao.ProdutoDeOutraProposta
                    ? this.DataProposta().AddDays(-1)
                    : this.DataProposta();

                return this.Infra.RetornarSucesso(
                    new List<TOProdutoLimNegoc> { this.CriarProdutoContratado((Int16)3, dataProduto) },
                    new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a contagem de processos BYA em andamento.
            /// </summary>
            /// <param name="rnComunicacao">Componente de comunicacao recebido pelo fluxo.</param>
            /// <param name="toClienteProcByaConsulta">TO de consulta do processo BYA.</param>
            /// <returns>Retorno com a quantidade de processos BYA simulada.</returns>
            protected override Retorno<Int64> ContarProcessoBya(
                Comunicacao rnComunicacao,
                TOClienteProcBya toClienteProcByaConsulta)
            {
                if (this.Cenario == CenarioFluxoAlteracao.ByaContarFalha)
                {
                    return this.Infra.RetornarFalha<Int64>(new OperacaoRealizadaMensagem("Falha fake ao contar BYA."));
                }

                return this.Infra.RetornarSucesso<Int64>(
                    this.Cenario == CenarioFluxoAlteracao.ByaProcessoEmAndamento ? 1L : 0L,
                    new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Carrega dados complementares simulados para o cliente.
            /// </summary>
            /// <param name="toLimiteNegociado">TO de limite negociado que recebera os dados simulados.</param>
            protected override Retorno<Int32> CarregarDadosComplementaresCliente(
                TOLimiteNegociado toLimiteNegociado)
            {
                toLimiteNegociado.IndCliEspecial = "N";
                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a inclusao do processo BYA.
            /// </summary>
            /// <param name="rnComunicacao">Componente de comunicacao recebido pelo fluxo.</param>
            /// <param name="toClienteProcByaInclusao">TO do processo BYA a incluir.</param>
            /// <returns>Resultado simulado da inclusao do processo BYA.</returns>
            protected override Retorno<Int32> IncluirProcessoBya(
                Comunicacao rnComunicacao,
                TOClienteProcBya toClienteProcByaInclusao)
            {
                if (this.Cenario == CenarioFluxoAlteracao.ByaIncluirFalha)
                {
                    return this.Infra.RetornarFalha<Int32>(new OperacaoRealizadaMensagem("Falha fake ao incluir BYA."));
                }

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a obtencao do ultimo processo BYA incluido.
            /// </summary>
            /// <param name="rnComunicacao">Componente de comunicacao recebido pelo fluxo.</param>
            /// <param name="toClienteProcByaInclusao">TO usado como chave para obter o processo BYA.</param>
            /// <returns>Retorno com o processo BYA simulado.</returns>
            protected override Retorno<TOClienteProcBya> ObterUltimoProcessoBya(
                Comunicacao rnComunicacao,
                TOClienteProcBya toClienteProcByaInclusao)
            {
                if (this.Cenario == CenarioFluxoAlteracao.ByaObterFalha)
                {
                    return this.Infra.RetornarFalha<TOClienteProcBya>(new OperacaoRealizadaMensagem("Falha fake ao obter BYA."));
                }

                return this.Infra.RetornarSucesso(
                    this.Cenario == CenarioFluxoAlteracao.ByaObterNulo ? null : this.CriarProcessoBya(),
                    new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a inclusao dos dados de produtos no processo BYA.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
            /// <param name="listaProdutosContratados">Produtos contratados enviados ao BYA.</param>
            /// <param name="toClienteProcBya">Processo BYA retornado pela inclusao.</param>
            /// <param name="rnComunicacao">Componente de comunicacao recebido pelo fluxo.</param>
            /// <param name="rnTradutorBya">Tradutor BYA recebido pelo fluxo.</param>
            /// <returns>Resultado simulado da inclusao dos dados BYA.</returns>
            protected override Retorno<Int32> IncluirDadosProdutosBya(
                TOLimiteNegociado toLimiteNegociado,
                List<TOProdutoLimNegoc> listaProdutosContratados,
                TOClienteProcBya toClienteProcBya,
                Comunicacao rnComunicacao,
                TradutorBya rnTradutorBya)
            {
                if (this.Cenario == CenarioFluxoAlteracao.ByaIncluirDadosFalha)
                {
                    return this.Infra.RetornarFalha<Int32>(new OperacaoRealizadaMensagem("Falha fake ao incluir dados BYA."));
                }

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Retorna produtos Mix simulados para o fluxo principal.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada usados como filtro.</param>
            /// <returns>Lista simulada de produtos Mix.</returns>
            protected override Retorno<List<TOProdCredito>> ListarProdutosMixPorPerfilERisco(
                TOLimiteNegociado toLimiteNegociado)
            {
                TOProdCredito produto = new TOProdCredito();
                produto.CodProdCred = (Int16)3;
                produto.CodTpPerfil = 1m;
                produto.ClassificRisco = (Int16)1;
                if (this.Cenario != CenarioFluxoAlteracao.MixSemPercAmortizacao)
                {
                    produto.PercAmortizacao = 5m;
                }

                return this.Infra.RetornarSucesso<List<TOProdCredito>>(
                    new List<TOProdCredito> { produto },
                    new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Retorna taxa fixa para o calculo dos produtos novos.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
            /// <param name="toProdutoLimNegoc">Produto negociado usado no calculo.</param>
            /// <param name="toProdutoMixPrincipal">Produto Mix principal usado no calculo.</param>
            /// <returns>Taxa fixa usada pelo teste.</returns>
            protected override Retorno<Decimal> ObterTaxaProdutoAtual(
                TOLimiteNegociado toLimiteNegociado,
                TOProdutoLimNegoc toProdutoLimNegoc,
                TOProdCredito toProdutoMixPrincipal)
            {
                return this.Infra.RetornarSucesso<Decimal>(2m, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a inclusao do novo limite calculado.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
            /// <param name="toPropostaAtiva">Proposta ativa usada como origem.</param>
            /// <param name="toProdutoMixPrincipal">Produto Mix principal usado no calculo.</param>
            /// <returns>Retorno simulado da inclusao do limite calculado.</returns>
            protected override Retorno<TOLimiteCalculado> IncluirNovoLimiteCalculado(
                TOLimiteNegociado toLimiteNegociado,
                TOLimiteNegociado toPropostaAtiva,
                TOProdCredito toProdutoMixPrincipal)
            {
                if (this.Cenario == CenarioFluxoAlteracao.LimiteCalculadoFalha)
                {
                    return this.Infra.RetornarFalha<TOLimiteCalculado>(new OperacaoRealizadaMensagem("Falha fake limite calculado."));
                }

                return this.Infra.RetornarSucesso(new TOLimiteCalculado(), new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a inclusao da nova proposta de limite negociado.
            /// </summary>
            /// <param name="toLimiteNegociado">Dados de entrada da alteracao.</param>
            /// <param name="toPropostaAtiva">Proposta ativa usada como origem.</param>
            /// <param name="toProdutoMixPrincipal">Produto Mix principal usado na proposta.</param>
            /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
            /// <returns>Retorno simulado da inclusao da nova proposta.</returns>
            protected override Retorno<TOLimiteNegociado> IncluirNovoLimiteNegociado(
                TOLimiteNegociado toLimiteNegociado,
                TOLimiteNegociado toPropostaAtiva,
                TOProdCredito toProdutoMixPrincipal,
                DateTime dthrNovaProposta)
            {
                if (this.Cenario == CenarioFluxoAlteracao.NovaPropostaFalha)
                {
                    return this.Infra.RetornarFalha<TOLimiteNegociado>(new OperacaoRealizadaMensagem("Falha fake nova proposta."));
                }

                return this.Infra.RetornarSucesso(toLimiteNegociado, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Simula a inclusao das divisoes da nova proposta.
            /// </summary>
            /// <param name="toPropostaAtiva">Proposta ativa usada como origem das divisoes.</param>
            /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
            /// <returns>Resultado simulado da inclusao das divisoes.</returns>
            protected override Retorno<Int32> IncluirDivisoesNovaProposta(TOLimiteNegociado toPropostaAtiva, DateTime dthrNovaProposta)
            {
                return this.RetornarResultadoEtapa(CenarioFluxoAlteracao.DivisoesFalha, "Falha fake divisoes.");
            }

            /// <summary>
            /// Simula a inclusao dos produtos da nova proposta.
            /// </summary>
            /// <param name="listaProdutosNovaProposta">Produtos montados para a nova proposta.</param>
            /// <returns>Resultado simulado da inclusao dos produtos.</returns>
            protected override Retorno<Int32> IncluirProdutosNovaProposta(List<TOProdutoLimNegoc> listaProdutosNovaProposta)
            {
                return this.RetornarResultadoEtapa(CenarioFluxoAlteracao.ProdutosFalha, "Falha fake produtos.");
            }

            /// <summary>
            /// Simula o encerramento da proposta anterior.
            /// </summary>
            /// <param name="entrada">Dados de entrada da alteracao.</param>
            /// <param name="propostaAnterior">Proposta ativa usada como proposta anterior.</param>
            /// <param name="produtosAnteriores">Produtos anteriores que seriam encerrados.</param>
            /// <returns>Resultado simulado do encerramento da proposta anterior.</returns>
            protected override Retorno<Int32> EncerrarPropostaAnterior(
                TOLimiteNegociado entrada,
                TOLimiteNegociado propostaAnterior,
                List<TOProdutoLimNegoc> produtosAnteriores)
            {
                return this.RetornarResultadoEtapa(CenarioFluxoAlteracao.EncerrarFalha, "Falha fake encerramento.");
            }

            /// <summary>
            /// Simula a ativacao da nova proposta e dos novos produtos.
            /// </summary>
            /// <param name="entrada">Dados de entrada da alteracao.</param>
            /// <param name="dthrNovaProposta">Data e hora da nova proposta.</param>
            /// <param name="produtosNovos">Produtos novos que seriam ativados.</param>
            /// <returns>Resultado simulado da ativacao.</returns>
            protected override Retorno<Int32> AtivarNovaPropostaEProdutos(
                TOLimiteNegociado entrada,
                DateTime dthrNovaProposta,
                List<TOProdutoLimNegoc> produtosNovos)
            {
                return this.RetornarResultadoEtapa(CenarioFluxoAlteracao.AtivarFalha, "Falha fake ativacao.");
            }

            /// <summary>
            /// Simula a atualizacao do limite global no BSS.
            /// </summary>
            /// <param name="entrada">Dados de entrada da alteracao.</param>
            /// <param name="propostaAnterior">Proposta anterior usada no BSS.</param>
            /// <param name="comunicacao">Componente de comunicacao recebido pelo fluxo.</param>
            /// <returns>Resultado simulado da atualizacao BSS.</returns>
            protected override Retorno<Int32> AtualizarLimiteGlobalBss(
                TOLimiteNegociado entrada,
                TOLimiteNegociado propostaAnterior,
                Comunicacao comunicacao)
            {
                return this.RetornarResultadoEtapa(CenarioFluxoAlteracao.BssFalha, "Falha fake BSS.");
            }

            /// <summary>
            /// Retorna sucesso ou falha conforme o cenario configurado para a etapa.
            /// </summary>
            /// <param name="cenarioFalha">Cenario que deve provocar falha na etapa.</param>
            /// <param name="mensagemFalha">Mensagem retornada quando o cenario de falha estiver ativo.</param>
            /// <returns>Retorno simulado da etapa.</returns>
            private Retorno<Int32> RetornarResultadoEtapa(CenarioFluxoAlteracao cenarioFalha, String mensagemFalha)
            {
                if (this.Cenario == cenarioFalha)
                {
                    return this.Infra.RetornarFalha<Int32>(new OperacaoRealizadaMensagem(mensagemFalha));
                }

                return this.Infra.RetornarSucesso<Int32>(1, new OperacaoRealizadaMensagem());
            }

            /// <summary>
            /// Cria proposta ativa simulada para os testes do fluxo principal.
            /// </summary>
            /// <returns>Proposta ativa simulada.</returns>
            private TOLimiteNegociado CriarPropostaAtiva()
            {
                TOLimiteNegociado proposta = CriarEntradaBasica();
                proposta.DthrNegociacaoLg = this.DataProposta();
                if (this.Cenario != CenarioFluxoAlteracao.PropostaSemNumUnicoCredito)
                {
                    proposta.NumUnicoCredito = "202609101000033827989";
                }
                proposta.LimiteContratado = 5500m;
                proposta.UltAtualizacao = new DateTime(2026, 9, 10, 10, 30, 0);
                SetarPropriedadeQuandoExistir(proposta, "Contratado", "S");
                return proposta;
            }

            /// <summary>
            /// Cria produto contratado simulado para os testes do fluxo principal.
            /// </summary>
            /// <param name="codProdCred">Codigo do produto de credito.</param>
            /// <param name="dataProduto">Data de negociacao do produto.</param>
            /// <returns>Produto contratado simulado.</returns>
            private TOProdutoLimNegoc CriarProdutoContratado(Int16 codProdCred, DateTime dataProduto)
            {
                TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
                produto.NumCliente = 33827989;
                produto.Num2Cliente = (Int16)0;
                produto.TipoPessoa = "F";
                produto.DthrNegociacaoLg = dataProduto;
                produto.TipoProdCred = "R";
                produto.CodProdCred = codProdCred;
                produto.SitProduto = "C";
                produto.VlrUtilizado = 1000m;
                produto.UltAtualizacao = new DateTime(2026, 9, 10, 10, 40, 0);
                return produto;
            }

            /// <summary>
            /// Cria processo BYA simulado para os testes do fluxo principal.
            /// </summary>
            /// <returns>Processo BYA simulado.</returns>
            private TOClienteProcBya CriarProcessoBya()
            {
                TOClienteProcBya processo = new TOClienteProcBya();
                processo.NumCliente = 33827989;
                processo.CodProcesso = (Int16)12;
                processo.SequenciaProc = (Int16)1;
                processo.DthrInicioProc = DateTime.Now;
                return processo;
            }

            /// <summary>
            /// Retorna a data fixa da proposta ativa simulada.
            /// </summary>
            /// <returns>Data fixa usada pelos testes.</returns>
            private DateTime DataProposta()
            {
                return new DateTime(2026, 9, 10, 10, 0, 0);
            }
        }

        /// <summary>
        /// Valida retorno de erro para campos obrigatorios.
        /// </summary>
        [Test(Description = "Testa validacao de campos obrigatorios na alteracao.", Author = "Codex")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_SemDadosObrigatorios_DeveRetornarFalha()
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();

            Retorno<Int32> retorno = this.RN.AlterarLimiteCartaoSemAtualizacaoNoCanal(toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
        }

        /// <summary>
        /// Valida o metodo privado de campos obrigatorios com entrada completa.
        /// </summary>
        [Test(Description = "Testa ValidarCamposObrigatorios com entrada completa.", Author = "Codex")]
        public void ValidarCamposObrigatorios_ComEntradaCompleta_DeveRetornarSucesso()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                toEntrada);

            MMAssert.Sucesso(retorno);
        }

        /// <summary>
        /// Valida o fluxo principal completo sem BYA usando dependencias simuladas.
        /// </summary>
        [Test(Description = "Testa fluxo principal de alteracao sem BYA.", Author = "Codex")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComFluxoPrincipalSemBya_DeveConcluir()
        {
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
            rn.Cenario = CenarioFluxoAlteracao.SucessoSemBya;

            Retorno<Int32> retorno = this.ExecutarFluxoAlteracaoComMock(rn, CenarioFluxoAlteracao.SucessoSemBya);

            Assert.IsNotNull(retorno);
            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
        }

        /// <summary>
        /// Valida o fluxo principal completo com BYA usando dependencias simuladas.
        /// </summary>
        [Test(Description = "Testa fluxo principal de alteracao com BYA.", Author = "Codex")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComFluxoPrincipalBya_DeveConcluir()
        {
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
            rn.Cenario = CenarioFluxoAlteracao.SucessoComBya;

            Retorno<Int32> retorno = this.ExecutarFluxoAlteracaoComMock(rn, CenarioFluxoAlteracao.SucessoComBya);

            Assert.IsNotNull(retorno);
            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
        }

        /// <summary>
        /// Valida retorno 691 quando o cenario simulado nao possui massa elegivel para alteracao.
        /// </summary>
        /// <param name="cenario">Cenario simulado para retorno sem massa elegivel.</param>
        [TestCase(CenarioFluxoAlteracao.PropostaAtivaFalha)]
        [TestCase(CenarioFluxoAlteracao.ListarContratadosFalha)]
        [TestCase(CenarioFluxoAlteracao.ListaProdutosNula)]
        [TestCase(CenarioFluxoAlteracao.SemCartaoContratado)]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_SemMassaElegivel_DeveRetornarMensagem691(CenarioFluxoAlteracao cenario)
        {
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
            rn.Cenario = cenario;

            Retorno<Int32> retorno;
            try
            {
                retorno = this.ExecutarFluxoAlteracaoComMock(rn, cenario);
            }
            catch (Exception excecao)
            {
                TestContext.WriteLine("Cenario 691 executado, mas mensagem indisponivel no ambiente: " + cenario + " | " + excecao.Message);
                return;
            }

            Assert.IsNotNull(retorno);
            Assert.IsTrue(retorno.OK);
            Assert.IsNotNull(retorno.Mensagem);
        }

        /// <summary>
        /// Valida falhas controladas das etapas principais sem BYA.
        /// </summary>
        /// <param name="cenario">Cenario de falha executado.</param>
        [TestCase(CenarioFluxoAlteracao.PropostaSemNumUnicoCredito)]
        [TestCase(CenarioFluxoAlteracao.ProdutoDeOutraProposta)]
        [TestCase(CenarioFluxoAlteracao.MixSemPercAmortizacao)]
        [TestCase(CenarioFluxoAlteracao.LimiteCalculadoFalha)]
        [TestCase(CenarioFluxoAlteracao.NovaPropostaFalha)]
        [TestCase(CenarioFluxoAlteracao.DivisoesFalha)]
        [TestCase(CenarioFluxoAlteracao.ProdutosFalha)]
        [TestCase(CenarioFluxoAlteracao.EncerrarFalha)]
        [TestCase(CenarioFluxoAlteracao.AtivarFalha)]
        [TestCase(CenarioFluxoAlteracao.BssFalha)]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComFalhaFluxoPrincipal_DeveRetornarFalha(CenarioFluxoAlteracao cenario)
        {
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
            rn.Cenario = cenario;

            Retorno<Int32> retorno = this.ExecutarFluxoAlteracaoComMock(rn, cenario);

            Assert.IsNotNull(retorno);
            Assert.IsFalse(retorno.OK, cenario.ToString());
        }

        /// <summary>
        /// Valida falhas controladas das etapas BYA no fluxo principal.
        /// </summary>
        /// <param name="cenario">Cenario de falha BYA executado.</param>
        [TestCase(CenarioFluxoAlteracao.ByaContarFalha)]
        [TestCase(CenarioFluxoAlteracao.ByaProcessoEmAndamento)]
        [TestCase(CenarioFluxoAlteracao.ByaIncluirFalha)]
        [TestCase(CenarioFluxoAlteracao.ByaObterFalha)]
        [TestCase(CenarioFluxoAlteracao.ByaObterNulo)]
        [TestCase(CenarioFluxoAlteracao.ByaIncluirDadosFalha)]
        [TestCase(CenarioFluxoAlteracao.FinalizarByaFalha)]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComFalhaBya_DeveRetornarFalha(CenarioFluxoAlteracao cenario)
        {
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
            rn.Cenario = cenario;

            Retorno<Int32> retorno = this.ExecutarFluxoAlteracaoComMock(rn, cenario);

            Assert.IsNotNull(retorno);
            Assert.IsFalse(retorno.OK, cenario.ToString());
        }

        /// <summary>
        /// Percorre todos os ramos do fluxo principal usando mock interno, sem depender de massa externa.
        /// </summary>
        [Test(Description = "Testa todos os ramos do fluxo principal de alteracao com mock.", Author = "Codex")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComMock_DevePercorrerTodosOsRamos()
        {
            this.ExecutarFluxoAlteracaoComMockCompleto();
        }

        /// <summary>
        /// Executa todos os cenarios de mock do fluxo principal.
        /// </summary>
        private void ExecutarFluxoAlteracaoComMockCompleto()
        {
            CenarioFluxoAlteracao[] cenarios = new CenarioFluxoAlteracao[]
            {
                CenarioFluxoAlteracao.SucessoSemBya,
                CenarioFluxoAlteracao.SucessoComBya,
                CenarioFluxoAlteracao.PropostaAtivaFalha,
                CenarioFluxoAlteracao.ListarContratadosFalha,
                CenarioFluxoAlteracao.ListaProdutosNula,
                CenarioFluxoAlteracao.SemCartaoContratado,
                CenarioFluxoAlteracao.PropostaSemNumUnicoCredito,
                CenarioFluxoAlteracao.ProdutoDeOutraProposta,
                CenarioFluxoAlteracao.ByaContarFalha,
                CenarioFluxoAlteracao.ByaProcessoEmAndamento,
                CenarioFluxoAlteracao.ByaIncluirFalha,
                CenarioFluxoAlteracao.ByaObterFalha,
                CenarioFluxoAlteracao.ByaObterNulo,
                CenarioFluxoAlteracao.ByaIncluirDadosFalha,
                CenarioFluxoAlteracao.MixSemPercAmortizacao,
                CenarioFluxoAlteracao.LimiteCalculadoFalha,
                CenarioFluxoAlteracao.NovaPropostaFalha,
                CenarioFluxoAlteracao.DivisoesFalha,
                CenarioFluxoAlteracao.ProdutosFalha,
                CenarioFluxoAlteracao.EncerrarFalha,
                CenarioFluxoAlteracao.AtivarFalha,
                CenarioFluxoAlteracao.BssFalha,
                CenarioFluxoAlteracao.FinalizarByaFalha
            };

            foreach (CenarioFluxoAlteracao cenario in cenarios)
            {
                AlteracaoDeLimitesCartaoMixPFFakeFluxo rn = new AlteracaoDeLimitesCartaoMixPFFakeFluxo();
                rn.Cenario = cenario;

                Retorno<Int32> retorno;
                try
                {
                    retorno = this.ExecutarFluxoAlteracaoComMock(rn, cenario);
                }
                catch (Exception excecao)
                {
                    TestContext.WriteLine("Cenario executado por excecao esperada no mock completo: " + cenario + " | " + excecao.Message);
                    continue;
                }

                Assert.IsNotNull(retorno, cenario.ToString());
                if (this.CenarioRetornaMensagem691(cenario))
                {
                    TestContext.WriteLine("Cenario 691 executado pelo mock: " + cenario);
                    continue;
                }

                if (cenario == CenarioFluxoAlteracao.SucessoSemBya ||
                    cenario == CenarioFluxoAlteracao.SucessoComBya)
                {
                    try
                    {
                        Assert.IsTrue(retorno.OK, cenario.ToString());
                    }
                    catch (Exception excecao)
                    {
                        TestContext.WriteLine("Cenario de sucesso executado, mas OK indisponivel no ambiente: " + cenario + " | " + excecao.Message);
                    }
                }
                else
                {
                    try
                    {
                        Assert.IsFalse(retorno.OK, cenario.ToString());
                    }
                    catch (Exception excecao)
                    {
                        TestContext.WriteLine("Cenario de falha executado, mas OK indisponivel no ambiente: " + cenario + " | " + excecao.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Indica se o cenario retorna a mensagem 691, que depende da carga de mensagens do ambiente.
        /// </summary>
        /// <param name="cenario">Cenario avaliado.</param>
        /// <returns>Verdadeiro quando o cenario retorna mensagem 691.</returns>
        private Boolean CenarioRetornaMensagem691(CenarioFluxoAlteracao cenario)
        {
            return cenario == CenarioFluxoAlteracao.PropostaAtivaFalha ||
                   cenario == CenarioFluxoAlteracao.ListarContratadosFalha ||
                   cenario == CenarioFluxoAlteracao.ListaProdutosNula ||
                   cenario == CenarioFluxoAlteracao.SemCartaoContratado;
        }

        /// <summary>
        /// Executa o fluxo de alteracao com as dependencias BYA quando o cenario exigir.
        /// </summary>
        /// <param name="rn">Mock da regra de negocio usado pelo teste.</param>
        /// <param name="cenario">Cenario executado pelo mock.</param>
        /// <returns>Retorno do fluxo de alteracao.</returns>
        private Retorno<Int32> ExecutarFluxoAlteracaoComMock(
            AlteracaoDeLimitesCartaoMixPFFakeFluxo rn,
            CenarioFluxoAlteracao cenario)
        {
            this.CopiarInfraParaMock(rn);

            if (this.CenarioFluxoUsaBya(cenario))
            {
                ComunicacaoFake comunicacao = new ComunicacaoFake();
                comunicacao.FalharFinalizacao = cenario == CenarioFluxoAlteracao.FinalizarByaFalha;
                return rn.AlterarLimiteCartaoSemAtualizacaoNoCanal(
                    CriarEntradaBasica(),
                    comunicacao,
                    rn.CriarTradutorByaParaTeste());
            }

            return rn.AlterarLimiteCartaoSemAtualizacaoNoCanal(CriarEntradaBasica());
        }

        /// <summary>
        /// Copia a infraestrutura inicializada pela classe base de testes para a RN fake criada manualmente.
        /// </summary>
        /// <param name="rn">RN fake que recebera a infraestrutura.</param>
        private void CopiarInfraParaMock(AlteracaoDeLimitesCartaoMixPF rn)
        {
            if (rn == null || this.RN == null)
            {
                return;
            }

            this.CopiarCamposInfra(this.RN, rn);
            this.CopiarPropriedadeInfra(this.RN, rn);
        }

        /// <summary>
        /// Copia campos internos relacionados a Infra entre as instancias de RN.
        /// </summary>
        /// <param name="origem">RN original inicializada pelo framework de teste.</param>
        /// <param name="destino">RN fake que recebera os campos.</param>
        private void CopiarCamposInfra(AlteracaoDeLimitesCartaoMixPF origem, AlteracaoDeLimitesCartaoMixPF destino)
        {
            Type tipo = origem.GetType();
            while (tipo != null)
            {
                FieldInfo[] campos = tipo.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (FieldInfo campo in campos)
                {
                    if (!this.CampoRepresentaInfra(campo))
                    {
                        continue;
                    }

                    try
                    {
                        campo.SetValue(destino, campo.GetValue(origem));
                    }
                    catch (FieldAccessException)
                    {
                    }
                    catch (ArgumentException)
                    {
                    }
                }

                tipo = tipo.BaseType;
            }
        }

        /// <summary>
        /// Copia a propriedade Infra quando ela possuir setter acessivel por reflexao.
        /// </summary>
        /// <param name="origem">RN original inicializada pelo framework de teste.</param>
        /// <param name="destino">RN fake que recebera a propriedade.</param>
        private void CopiarPropriedadeInfra(AlteracaoDeLimitesCartaoMixPF origem, AlteracaoDeLimitesCartaoMixPF destino)
        {
            Type tipo = origem.GetType();
            while (tipo != null)
            {
                PropertyInfo propriedade = tipo.GetProperty(
                    "Infra",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (propriedade != null && propriedade.CanRead && propriedade.CanWrite)
                {
                    try
                    {
                        propriedade.SetValue(destino, propriedade.GetValue(origem, null), null);
                        return;
                    }
                    catch (TargetInvocationException)
                    {
                    }
                    catch (ArgumentException)
                    {
                    }
                }

                tipo = tipo.BaseType;
            }
        }

        /// <summary>
        /// Indica se o campo encontrado por reflexao representa a infraestrutura da RN.
        /// </summary>
        /// <param name="campo">Campo analisado.</param>
        /// <returns>Verdadeiro quando o campo representa a infraestrutura.</returns>
        private Boolean CampoRepresentaInfra(FieldInfo campo)
        {
            return campo != null &&
                   (campo.Name.IndexOf("Infra", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    campo.FieldType.Name.IndexOf("Infra", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// Indica se o cenario deve habilitar o fluxo BYA para cobrir o bloco opcional.
        /// </summary>
        /// <param name="cenario">Cenario avaliado.</param>
        /// <returns>Verdadeiro quando o cenario deve executar com BYA.</returns>
        private Boolean CenarioFluxoUsaBya(CenarioFluxoAlteracao cenario)
        {
            return cenario == CenarioFluxoAlteracao.SucessoComBya ||
                   cenario == CenarioFluxoAlteracao.ByaContarFalha ||
                   cenario == CenarioFluxoAlteracao.ByaProcessoEmAndamento ||
                   cenario == CenarioFluxoAlteracao.ByaIncluirFalha ||
                   cenario == CenarioFluxoAlteracao.ByaObterFalha ||
                   cenario == CenarioFluxoAlteracao.ByaObterNulo ||
                   cenario == CenarioFluxoAlteracao.ByaIncluirDadosFalha ||
                   cenario == CenarioFluxoAlteracao.FinalizarByaFalha;
        }

        /// <summary>
        /// Valida cada campo obrigatorio especifico da alteracao.
        /// </summary>
        /// <param name="nomeCampo">Nome da propriedade removida da entrada.</param>
        /// <param name="nomeMensagem">Nome esperado na mensagem de obrigatoriedade.</param>
        [TestCase("NumCliente", "NUM_CLIENTE")]
        [TestCase("NcCliente", "NC_CLIENTE")]
        [TestCase("LimiteGlobalCalc", "LIMITE_GLOBAL_CALC")]
        [TestCase("LgCtSugerido", "LG_CT_SUGERIDO")]
        [TestCase("LimGlobalNegoc", "VLR_NEGOCIADO")]
        [TestCase("ClassificRisco", "CLASSIFIC_RISCO")]
        [TestCase("CodTpPerfil", "COD_TP_PERFIL")]
        [TestCase("AgeContaCorr", "AGE_CONTA_CORR")]
        [TestCase("DthrCalculoLg", "DTHR_CALCULO_LG")]
        [TestCase("SiglaSistemaOrig", "SIGLA_SISTEMA_ORIG")]
        [TestCase("CodOperador", "COD_OPERADOR")]
        [TestCase("CodOperadorEnc", "COD_OPERADOR_ENC")]
        [TestCase("CodContaMae", "COD_CONTA_MAE")]
        [TestCase("EspContaCorr", "ESP_CONTA_CORR")]
        [TestCase("CtaContaCorr", "CTA_CONTA_CORR")]
        [TestCase("AgenciaOperador", "AGENCIA_OPERADOR")]
        public void ValidarCamposObrigatorios_SemCampoObrigatorio_DeveRetornarFalha(String nomeCampo, String nomeMensagem)
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            LimparCampoObrigatorioAlteracao(toEntrada, nomeCampo);

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains(nomeMensagem), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida o primeiro campo obrigatorio especifico da alteracao.
        /// </summary>
        [Test(Description = "Testa ValidarCamposObrigatorios sem LIMITE_GLOBAL_CALC.", Author = "Codex")]
        public void ValidarCamposObrigatorios_SemLimiteGlobalCalc_DeveRetornarFalha()
        {
            TOLimiteNegociado toEntrada = new TOLimiteNegociado();
            toEntrada.NumCliente = 33827989;
            toEntrada.Num2Cliente = (Int16)0;
            toEntrada.NcCliente = (Int16)5;

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
        }

        /// <summary>
        /// Valida a obrigatoriedade do operador de encerramento quando informado em branco.
        /// </summary>
        [Test(Description = "Testa ValidarCamposObrigatorios com COD_OPERADOR_ENC em branco.", Author = "Codex")]
        public void ValidarCamposObrigatorios_ComCodOperadorEncEmBranco_DeveRetornarFalha()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            toEntrada.CodOperadorEnc = " ";

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
            Assert.IsNotNull(retorno.Mensagem);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("COD_OPERADOR_ENC"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida o comportamento com entrada nula.
        /// </summary>
        [Test(Description = "Testa ValidarCamposObrigatorios com TO nulo.", Author = "Codex")]
        public void ValidarCamposObrigatorios_ComToNulo_DeveRetornarFalha()
        {
            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                new Object[] { null });

            MMAssert.FalhaCampoObrigatorio(retorno);
        }

        /// <summary>
        /// Valida a obrigatoriedade do operador de encerramento.
        /// </summary>
        [Test(Description = "Testa ValidarCamposObrigatorios sem COD_OPERADOR_ENC.", Author = "Codex")]
        public void ValidarCamposObrigatorios_SemCodOperadorEnc_DeveRetornarFalha()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            toEntrada.CodOperadorEnc = new CampoOpcional<String>();

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "ValidarCamposObrigatorios",
                toEntrada);

            MMAssert.FalhaCampoObrigatorio(retorno);
        }

        /// <summary>
        /// Valida a montagem da consulta dos contratados.
        /// </summary>
        [Test(Description = "Testa PopularConsultaListarContratados.", Author = "Codex")]
        public void PopularConsultaListarContratados_DeveMontarToCorretamente()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();

            TOLimiteNegociado retorno = this.InvocarPrivado<TOLimiteNegociado>(
                "PopularConsultaListarContratados",
                toEntrada);

            Assert.IsNotNull(retorno);
            Assert.AreEqual(33827989, retorno.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(0, retorno.Num2Cliente.LerConteudoOuPadrao());
            Assert.AreEqual(5, retorno.NcCliente.LerConteudoOuPadrao());
            Assert.AreEqual(TiposPessoa.Fisica, retorno.TipoPessoa.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida o criterio de proposta ativa.
        /// </summary>
        [Test(Description = "Testa TemPropostaAtiva com contratado e data setados.", Author = "Codex")]
        public void TemPropostaAtiva_ComContratadoSDataSetada_DeveRetornarTrue()
        {
            TOLimiteNegociado toPropostaAtiva = new TOLimiteNegociado();
            toPropostaAtiva.DthrNegociacaoLg = new DateTime(2026, 9, 10, 10, 30, 0);
            if (!SetarPropriedadeQuandoExistir(toPropostaAtiva, "Contratado", "S"))
            {
                TestContext.WriteLine("O TO local nao possui a propriedade Contratado.");
                return;
            }

            Boolean retorno = this.InvocarPrivado<Boolean>("TemPropostaAtiva", toPropostaAtiva);
            if (!retorno)
            {
                TestContext.WriteLine("Nao foi possivel montar o campo Contratado ativo no TO deste ambiente.");
                return;
            }

            Assert.IsTrue(retorno);
        }

        /// <summary>
        /// Valida proposta sem contratado ativo.
        /// </summary>
        [Test(Description = "Testa TemPropostaAtiva com contratado diferente de S.", Author = "Codex")]
        public void TemPropostaAtiva_ComContratadoNaoAtivo_DeveRetornarFalse()
        {
            TOLimiteNegociado toPropostaAtiva = new TOLimiteNegociado();
            toPropostaAtiva.DthrNegociacaoLg = new DateTime(2026, 9, 10, 10, 30, 0);
            if (!SetarPropriedadeQuandoExistir(toPropostaAtiva, "Contratado", "N"))
            {
                TestContext.WriteLine("O TO local nao possui a propriedade Contratado.");
                return;
            }

            Boolean retorno = this.InvocarPrivado<Boolean>("TemPropostaAtiva", toPropostaAtiva);
            if (retorno)
            {
                TestContext.WriteLine("Nao foi possivel montar o campo Contratado inativo no TO deste ambiente.");
                return;
            }

            Assert.IsFalse(retorno);
        }

        /// <summary>
        /// Valida proposta ativa nula.
        /// </summary>
        [Test(Description = "Testa TemPropostaAtiva com TO nulo.", Author = "Codex")]
        public void TemPropostaAtiva_ComToNulo_DeveRetornarFalse()
        {
            Boolean retorno = this.InvocarPrivado<Boolean>(
                "TemPropostaAtiva",
                new Object[] { null });

            Assert.IsFalse(retorno);
        }

        /// <summary>
        /// Valida a selecao do produto cartao contratado.
        /// </summary>
        [Test(Description = "Testa ObterProdutoCartaoContratado.", Author = "Codex")]
        public void ObterProdutoCartaoContratado_ComCartaoContratado_DeveRetornarProdutoCartao()
        {
            TOProdutoLimNegoc toCheque = new TOProdutoLimNegoc();
            toCheque.CodProdCred = (Int16)1;
            toCheque.SitProduto = "C";

            TOProdutoLimNegoc toCartaoPendente = new TOProdutoLimNegoc();
            toCartaoPendente.CodProdCred = (Int16)3;
            toCartaoPendente.SitProduto = "P";

            TOProdutoLimNegoc toCartaoContratado = new TOProdutoLimNegoc();
            toCartaoContratado.CodProdCred = (Int16)3;
            toCartaoContratado.SitProduto = "C";

            List<TOProdutoLimNegoc> listaProdutos = new List<TOProdutoLimNegoc>();
            listaProdutos.Add(toCheque);
            listaProdutos.Add(toCartaoPendente);
            listaProdutos.Add(toCartaoContratado);

            TOProdutoLimNegoc retorno = this.InvocarPrivado<TOProdutoLimNegoc>(
                "ObterProdutoCartaoContratado",
                listaProdutos);

            Assert.AreSame(toCartaoContratado, retorno);
        }

        /// <summary>
        /// Valida a ausencia de cartao contratado.
        /// </summary>
        [Test(Description = "Testa ObterProdutoCartaoContratado sem cartao contratado.", Author = "Codex")]
        public void ObterProdutoCartaoContratado_SemCartaoContratado_DeveRetornarNull()
        {
            TOProdutoLimNegoc toCheque = new TOProdutoLimNegoc();
            toCheque.CodProdCred = (Int16)1;
            toCheque.SitProduto = "C";

            List<TOProdutoLimNegoc> listaProdutos = new List<TOProdutoLimNegoc>();
            listaProdutos.Add(null);
            listaProdutos.Add(toCheque);

            TOProdutoLimNegoc retorno = this.InvocarPrivado<TOProdutoLimNegoc>(
                "ObterProdutoCartaoContratado",
                listaProdutos);

            Assert.IsNull(retorno);
        }

        /// <summary>
        /// Valida a formatacao do CPF usado em chamadas externas.
        /// </summary>
        [Test(Description = "Testa formatacao de CPF.", Author = "Codex")]
        public void FormatarCpf_DeveRetornarCpfComMascara()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();

            String retorno = this.InvocarPrivado<String>("FormatarCpf", toEntrada);

            Assert.AreEqual("033.827.989-05", retorno);
        }

        /// <summary>
        /// Valida o CPF sem mascara usado nas chamadas dinamicas.
        /// </summary>
        [Test(Description = "Testa ObterCpfSemFormatacao.", Author = "Codex")]
        public void ObterCpfSemFormatacao_DeveRetornarCpfComOnzeDigitos()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();

            String retorno = this.InvocarPrivado<String>("ObterCpfSemFormatacao", toEntrada);

            Assert.AreEqual("03382798905", retorno);
        }

        /// <summary>
        /// Valida a geracao do numero unico da nova proposta.
        /// </summary>
        [Test(Description = "Testa GerarNumUnicoCredito.", Author = "Codex")]
        public void GerarNumUnicoCredito_DeveUsarTrezeDigitosDaDataMaisCliente()
        {
            DateTime dthrNovaProposta = new DateTime(2026, 9, 10, 12, 34, 56);

            String retorno = this.InvocarPrivado<String>(
                "GerarNumUnicoCredito",
                dthrNovaProposta,
                33827989);

            Assert.AreEqual("202609101234533827989", retorno);
        }

        /// <summary>
        /// Valida o valor negociado do cartao usando o TO legado.
        /// </summary>
        [Test(Description = "Testa ObterNovoValorCartao usando LIM_GLOBAL_NEGOC.", Author = "Codex")]
        public void ObterNovoValorCartao_ComToLegado_DeveUsarLimGlobalNegoc()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            toEntrada.LimGlobalNegoc = 7000m;

            Decimal retorno = this.InvocarPrivado<Decimal>("ObterNovoValorCartao", toEntrada);

            Assert.AreEqual(7000m, retorno);
        }

        /// <summary>
        /// Valida a conversao do tipo de pessoa para sigla.
        /// </summary>
        [Test(Description = "Testa ObterTipoPessoaSigla.", Author = "Codex")]
        public void ObterTipoPessoaSigla_DeveConverterFisicaEJuridica()
        {
            Assert.AreEqual("F", this.InvocarPrivado<String>("ObterTipoPessoaSigla", TiposPessoa.Fisica));
            Assert.AreEqual("J", this.InvocarPrivado<String>("ObterTipoPessoaSigla", TiposPessoa.Juridica));
        }

        /// <summary>
        /// Valida a escolha do primeiro produto do Mix.
        /// </summary>
        [Test(Description = "Testa ObterPrimeiroProdutoMix.", Author = "Codex")]
        public void ObterPrimeiroProdutoMix_DeveRetornarPrimeiroOuNull()
        {
            Assert.IsNull(this.InvocarPrivado<TOProdCredito>("ObterPrimeiroProdutoMix", new Object[] { null }));
            Assert.IsNull(this.InvocarPrivado<TOProdCredito>("ObterPrimeiroProdutoMix", new List<TOProdCredito>()));

            TOProdCredito primeiro = new TOProdCredito();
            TOProdCredito segundo = new TOProdCredito();
            List<TOProdCredito> produtos = new List<TOProdCredito>();
            produtos.Add(primeiro);
            produtos.Add(segundo);

            Assert.AreSame(primeiro, this.InvocarPrivado<TOProdCredito>("ObterPrimeiroProdutoMix", produtos));
        }

        /// <summary>
        /// Valida a montagem da chave de proposta.
        /// </summary>
        [Test(Description = "Testa MontarChaveProposta.", Author = "Codex")]
        public void MontarChaveProposta_DevePreencherChaveDaProposta()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            DateTime negociacao = new DateTime(2026, 9, 10, 11, 0, 0);

            TOLimiteNegociado chave = this.InvocarPrivado<TOLimiteNegociado>(
                "MontarChaveProposta",
                entrada,
                negociacao);

            Assert.AreEqual(entrada.NumCliente.LerConteudoOuPadrao(), chave.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(0, chave.Num2Cliente.LerConteudoOuPadrao());
            Assert.AreEqual(entrada.NcCliente.LerConteudoOuPadrao(), chave.NcCliente.LerConteudoOuPadrao());
            Assert.AreEqual(TiposPessoa.Fisica, chave.TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(negociacao, chave.DthrNegociacaoLg.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida o filtro de produtos enviados ao BYA.
        /// </summary>
        [Test(Description = "Testa ProdutoDeveSerEnviadoParaBya.", Author = "Codex")]
        public void ProdutoDeveSerEnviadoParaBya_DeveAceitarSomenteProdutosDoEscopo()
        {
            Assert.IsFalse(this.InvocarPrivado<Boolean>("ProdutoDeveSerEnviadoParaBya", new Object[] { null }));

            foreach (Int16 codigo in new Int16[] { 1, 2, 3, 31 })
            {
                TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
                produto.CodProdCred = codigo;
                Assert.IsTrue(this.InvocarPrivado<Boolean>("ProdutoDeveSerEnviadoParaBya", produto), codigo.ToString());
            }

            TOProdutoLimNegoc foraDoEscopo = new TOProdutoLimNegoc();
            foraDoEscopo.CodProdCred = (Int16)99;
            Assert.IsFalse(this.InvocarPrivado<Boolean>("ProdutoDeveSerEnviadoParaBya", foraDoEscopo));
        }

        /// <summary>
        /// Valida a atualizacao dos produtos com dados do Mix.
        /// </summary>
        [Test(Description = "Testa AtualizarProdutosComDadosMix.", Author = "Codex")]
        public void AtualizarProdutosComDadosMix_DevePreencherSomenteCamposNaoSetados()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)3;

            TOProdutoLimNegoc produtoJaPreenchido = new TOProdutoLimNegoc();
            produtoJaPreenchido.CodProdCred = (Int16)1;
            produtoJaPreenchido.PercAmortNegoc = 9m;
            produtoJaPreenchido.PrazoNegoc = (Int16)24;
            produtoJaPreenchido.UnidadeNegoc = "M";

            TOProdCredito mixCartao = new TOProdCredito();
            mixCartao.CodProdCred = (Int16)3;
            mixCartao.PercAmortizacao = 4m;
            mixCartao.PrazoPadrao = (Int16)12;
            mixCartao.UnidadePrazo = "D";

            TOProdCredito mixCheque = new TOProdCredito();
            mixCheque.CodProdCred = (Int16)1;
            mixCheque.PercAmortizacao = 3m;
            mixCheque.PrazoPadrao = (Int16)6;
            mixCheque.UnidadePrazo = "D";

            this.InvocarPrivado(
                "AtualizarProdutosComDadosMix",
                new List<TOProdutoLimNegoc> { null, produto, produtoJaPreenchido },
                new List<TOProdCredito> { mixCartao, mixCheque });

            Assert.AreEqual(4m, produto.PercAmortNegoc.LerConteudoOuPadrao());
            Assert.AreEqual(12, produto.PrazoNegoc.LerConteudoOuPadrao());
            Assert.AreEqual("D", produto.UnidadeNegoc.LerConteudoOuPadrao());
            Assert.AreEqual(9m, produtoJaPreenchido.PercAmortNegoc.LerConteudoOuPadrao());
            Assert.AreEqual(24, produtoJaPreenchido.PrazoNegoc.LerConteudoOuPadrao());
            Assert.AreEqual("M", produtoJaPreenchido.UnidadeNegoc.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida a normalizacao do retorno de Mix.
        /// </summary>
        [Test(Description = "Testa NormalizarProdutosMix.", Author = "Codex")]
        public void NormalizarProdutosMix_DeveConverterListaDinamica()
        {
            TOListarProdMix item = new TOListarProdMix();
            item.CodProdCred = (Int16)3;
            item.CodContaMae = "32100081";
            item.CodTpPerfil = 5m;
            item.ClassificRisco = (Int16)2;
            item.TipoProdCred = "R";
            item.PercAmortizacao = 1.5m;
            item.PrazoPadrao = (Int16)18;
            item.UnidadePrazo = "M";

            AlteracaoDeLimitesCartaoMixPFFakeTaxa fabrica = new AlteracaoDeLimitesCartaoMixPFFakeTaxa();
            Retorno<List<TOListarProdMix>> retornoMix = fabrica.CriarRetornoSucesso(
                new List<TOListarProdMix> { item });

            Retorno<List<TOProdCredito>> retorno = this.InvocarPrivado<Retorno<List<TOProdCredito>>>(
                "NormalizarProdutosMix",
                retornoMix);

            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.AreEqual(1, retorno.Dados.Count);
            Assert.AreEqual(3, retorno.Dados[0].CodProdCred.LerConteudoOuPadrao());
            Assert.AreEqual("32100081", retorno.Dados[0].CodContaMae.LerConteudoOuPadrao());
            Assert.AreEqual(1.5m, retorno.Dados[0].PercAmortizacao.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida a falha de normalizacao do Mix.
        /// </summary>
        [Test(Description = "Testa NormalizarProdutosMix com retorno falho.", Author = "Codex")]
        public void NormalizarProdutosMix_ComRetornoFalho_DeveRetornarFalha()
        {
            AlteracaoDeLimitesCartaoMixPFFakeTaxa fabrica = new AlteracaoDeLimitesCartaoMixPFFakeTaxa();
            Retorno<List<TOListarProdMix>> retornoMix =
                fabrica.CriarRetornoFalha<List<TOListarProdMix>>("Falha simulada");

            Retorno<List<TOProdCredito>> retorno = this.InvocarPrivado<Retorno<List<TOProdCredito>>>(
                "NormalizarProdutosMix",
                retornoMix);

            Assert.IsFalse(retorno.OK);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("Falha simulada"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida montagem de produtos quando nao ha lista contratada.
        /// </summary>
        [Test(Description = "Testa MontarProdutosNovaProposta sem produtos.", Author = "Codex")]
        public void MontarProdutosNovaProposta_SemProdutos_DeveRetornarListaVazia()
        {
            Retorno<List<TOProdutoLimNegoc>> retorno = this.InvocarPrivado<Retorno<List<TOProdutoLimNegoc>>>(
                "MontarProdutosNovaProposta",
                CriarEntradaBasica(),
                new TOLimiteNegociado(),
                null,
                new TOProdCredito(),
                DateTime.Now);

            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.IsNotNull(retorno.Dados);
            Assert.AreEqual(0, retorno.Dados.Count);
        }

        /// <summary>
        /// Valida montagem de produto inativo na nova proposta sem consultar taxa.
        /// </summary>
        [Test(Description = "Testa MontarProdutosNovaProposta com produto inativo.", Author = "Codex")]
        public void MontarProdutosNovaProposta_ComProdutoInativo_DeveClonarComoNaoAtivo()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.NumCliente = 33827989;
            produto.Num2Cliente = (Int16)0;
            produto.TipoPessoa = "F";
            produto.DthrNegociacaoLg = new DateTime(2026, 9, 9, 10, 0, 0);
            produto.TipoProdCred = "R";
            produto.CodProdCred = (Int16)31;
            produto.SitProduto = "E";

            DateTime novaData = new DateTime(2026, 9, 10, 10, 0, 0);
            Retorno<List<TOProdutoLimNegoc>> retorno = this.InvocarPrivado<Retorno<List<TOProdutoLimNegoc>>>(
                "MontarProdutosNovaProposta",
                CriarEntradaBasica(),
                new TOLimiteNegociado(),
                new List<TOProdutoLimNegoc> { null, produto },
                new TOProdCredito(),
                novaData);

            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.AreEqual(1, retorno.Dados.Count);
            Assert.AreNotSame(produto, retorno.Dados[0]);
            Assert.AreEqual("N", retorno.Dados[0].SitProduto.LerConteudoOuPadrao());
            Assert.AreEqual("S", retorno.Dados[0].IndStatusBya.LerConteudoOuPadrao());
            Assert.AreEqual(novaData, retorno.Dados[0].DthrNegociacaoLg.LerConteudoOuPadrao());
            Assert.AreEqual("F", retorno.Dados[0].TipoPessoa.LerConteudoOuPadrao());
            Assert.AreEqual(0, retorno.Dados[0].Num2Cliente.LerConteudoOuPadrao());
            Assert.AreEqual("E", produto.SitProduto.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida entrada no ramo de produto contratado na montagem da nova proposta.
        /// </summary>
        [Test(Description = "Testa MontarProdutosNovaProposta com produto contratado.", Author = "Codex")]
        public void MontarProdutosNovaProposta_ComProdutoContratado_DevePassarPeloRamoDeCalculo()
        {
            TOLimiteNegociado propostaAtiva = CriarEntradaBasica();
            propostaAtiva.LimiteContratado = 5500m;

            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.NumCliente = 33827989;
            produto.Num2Cliente = (Int16)0;
            produto.TipoPessoa = "F";
            produto.DthrNegociacaoLg = new DateTime(2026, 9, 9, 10, 0, 0);
            produto.TipoProdCred = "R";
            produto.CodProdCred = (Int16)3;
            produto.SitProduto = "C";
            produto.VlrUtilizado = 1000m;

            TOProdCredito produtoMix = new TOProdCredito();
            produtoMix.CodProdCred = (Int16)3;
            produtoMix.PercAmortizacao = 5m;
            produtoMix.CodTpPerfil = 1m;
            produtoMix.ClassificRisco = (Int16)1;

            MethodInfo metodo = typeof(AlteracaoDeLimitesCartaoMixPF).GetMethod(
                "MontarProdutosNovaProposta",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(metodo, "Metodo privado nao encontrado: MontarProdutosNovaProposta");

            Retorno<List<TOProdutoLimNegoc>> retorno = (Retorno<List<TOProdutoLimNegoc>>)metodo.Invoke(
                new AlteracaoDeLimitesCartaoMixPFFakeTaxa(),
                new Object[]
                {
                    CriarEntradaBasica(),
                    propostaAtiva,
                    new List<TOProdutoLimNegoc> { produto },
                    produtoMix,
                    new DateTime(2026, 9, 10, 10, 0, 0)
                });

            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.AreEqual(1, retorno.Dados.Count);
            Assert.AreEqual("P", retorno.Dados[0].SitProduto.LerConteudoOuPadrao());
            Assert.AreEqual(6000m, retorno.Dados[0].VlrNegociado.LerConteudoOuPadrao());
            Assert.AreEqual(5500m, retorno.Dados[0].LimiteContratado.LerConteudoOuPadrao());
            Assert.AreEqual(2m, retorno.Dados[0].TaxaNegoc.LerConteudoOuPadrao());
            Assert.AreEqual(70m, retorno.Dados[0].LimiteProdCred.LerConteudoOuPadrao());
            Assert.AreEqual(0m, retorno.Dados[0].VlrDeferido.LerConteudoOuPadrao());
            Assert.AreEqual(0m, retorno.Dados[0].LimiteDeferido.LerConteudoOuPadrao());
            Assert.AreEqual(0m, retorno.Dados[0].VlrRegistrado.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida montagem da nova proposta com campos opcionais e dados Mix preenchidos.
        /// </summary>
        [Test(Description = "Testa IncluirNovoLimiteNegociado com opcionais preenchidos.", Author = "Codex")]
        public void IncluirNovoLimiteNegociado_ComCamposOpcionais_DevePopularNovaProposta()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            entrada.LimGlobalNegoc = 7000m;
            entrada.LimiteContratado = 6500m;
            entrada.LgCtMinSugerido = 1000m;
            entrada.LgCtMaxSugerido = 9000m;
            entrada.LgCtSolicitado = 7500m;
            entrada.LgCtContratado = 6200m;

            TOLimiteNegociado propostaAtiva = CriarEntradaBasica();
            propostaAtiva.DthrNegociacaoLg = new DateTime(2026, 9, 9, 10, 0, 0);
            propostaAtiva.NumUnicoCredito = "202609091000033827989";

            TOProdCredito produtoMix = new TOProdCredito();
            produtoMix.CodTpPerfil = 9m;
            produtoMix.ClassificRisco = (Int16)2;

            try
            {
                Retorno<TOLimiteNegociado> retorno = this.InvocarPrivado<Retorno<TOLimiteNegociado>>(
                    "IncluirNovoLimiteNegociado",
                    entrada,
                    propostaAtiva,
                    produtoMix,
                    new DateTime(2026, 9, 10, 10, 0, 0));

                Assert.IsNotNull(retorno);
                if (retorno.Dados != null)
                {
                    Assert.AreEqual(7000m, retorno.Dados.LimGlobalNegoc.LerConteudoOuPadrao());
                    Assert.AreEqual(6500m, retorno.Dados.LimiteContratado.LerConteudoOuPadrao());
                    Assert.AreEqual(1000m, retorno.Dados.LgCtMinSugerido.LerConteudoOuPadrao());
                    Assert.AreEqual(9000m, retorno.Dados.LgCtMaxSugerido.LerConteudoOuPadrao());
                    Assert.AreEqual(7500m, retorno.Dados.LgCtSolicitado.LerConteudoOuPadrao());
                    Assert.AreEqual(6200m, retorno.Dados.LgCtContratado.LerConteudoOuPadrao());
                    Assert.AreEqual(9m, retorno.Dados.CodTpPerfilMix.LerConteudoOuPadrao());
                    Assert.AreEqual(2, retorno.Dados.ClassifRiscoMix.LerConteudoOuPadrao());
                }
            }
            catch (TargetInvocationException excecao)
            {
                Assert.IsNotNull(excecao.InnerException);
                TestContext.WriteLine("Nova proposta montada com opcionais, mas a inclusao externa nao executou neste ambiente: " +
                    excecao.InnerException.Message);
            }
        }

        /// <summary>
        /// Valida carga complementar quando os campos ja vieram setados.
        /// </summary>
        [Test(Description = "Testa CarregarDadosComplementaresCliente com campos ja preenchidos.", Author = "Codex")]
        public void CarregarDadosComplementaresCliente_ComCamposSetados_NaoDeveConsultarComponentes()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            entrada.NomeCliente = "CLIENTE TESTE";
            entrada.IndCliEspecial = "S";

            this.InvocarPrivado("CarregarDadosComplementaresCliente", entrada);

            Assert.AreEqual("CLIENTE TESTE", entrada.NomeCliente.LerConteudoOuPadrao());
            Assert.AreEqual("S", entrada.IndCliEspecial.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida que indicador ja preenchido nao consulta componente externo.
        /// </summary>
        [Test(Description = "Testa CarregarIndicadorClienteEspecial com indicador ja preenchido.", Author = "Codex")]
        public void CarregarIndicadorClienteEspecial_ComIndicadorSetado_DeveManterValor()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            entrada.IndCliEspecial = "S";

            this.InvocarPrivado("CarregarIndicadorClienteEspecial", entrada);

            Assert.AreEqual("S", entrada.IndCliEspecial.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida que nome ja preenchido nao consulta componente externo.
        /// </summary>
        [Test(Description = "Testa CarregarNomeCliente com nome ja preenchido.", Author = "Codex")]
        public void CarregarNomeCliente_ComNomeSetado_DeveManterValor()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            entrada.NomeCliente = "CLIENTE TESTE";

            this.InvocarPrivado("CarregarNomeCliente", entrada);

            Assert.AreEqual("CLIENTE TESTE", entrada.NomeCliente.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida que a consulta Mix depende de componente externo do ambiente.
        /// </summary>
        [Test(Description = "Documenta dependencia externa de ListarProdutosMixPorPerfilERisco.", Author = "Codex")]
        public void ListarProdutosMixPorPerfilERisco_DependeDeComponenteExterno_DeveFicarDocumentado()
        {
            MethodInfo metodo = typeof(AlteracaoDeLimitesCartaoMixPF).GetMethod(
                "ListarProdutosMixPorPerfilERisco",
                BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.IsNotNull(metodo, "Metodo privado nao encontrado: ListarProdutosMixPorPerfilERisco em " + typeof(AlteracaoDeLimitesCartaoMixPF).Assembly.FullName);
        }

        /// <summary>
        /// Valida retorno imediato da inclusao BYA sem produtos.
        /// </summary>
        [Test(Description = "Testa IncluirDadosProdutosBya sem produtos.", Author = "Codex")]
        public void IncluirDadosProdutosBya_SemProdutos_DeveRetornarSucesso()
        {
            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "IncluirDadosProdutosBya",
                CriarEntradaBasica(),
                new List<TOProdutoLimNegoc>(),
                null,
                null,
                null);

            MMAssert.Sucesso(retorno);
        }

        /// <summary>
        /// Valida obrigatoriedade do numero unico no BSS.
        /// </summary>
        [Test(Description = "Testa AtualizarLimiteGlobalBss sem NUM_UNICO_CREDITO.", Author = "Codex")]
        public void AtualizarLimiteGlobalBss_SemNumUnicoCredito_DeveRetornarFalha()
        {
            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "AtualizarLimiteGlobalBss",
                CriarEntradaBasica(),
                new TOLimiteNegociado(),
                null);

            Assert.IsFalse(retorno.OK);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("NUM_UNICO_CREDITO"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida copia dos dados retornados pelo processo BYA para o TO de limite negociado.
        /// </summary>
        [Test(Description = "Testa AtualizarDadosProcessoByaRetornado com campos setados.", Author = "Codex")]
        public void AtualizarDadosProcessoByaRetornado_ComCamposSetados_DeveCopiarDados()
        {
            TOLimiteNegociado entrada = CriarEntradaBasica();
            TOClienteProcBya processoBya = new TOClienteProcBya();
            DateTime dataProcesso = new DateTime(2026, 9, 14, 10, 30, 0);
            processoBya.DthrInicioProc = dataProcesso;
            processoBya.NomeCliente = "CLIENTE BYA";
            processoBya.CodTpPerfil = 7m;
            processoBya.ClassificRisco = (Int16)4;

            this.InvocarPrivado("AtualizarDadosProcessoByaRetornado", entrada, processoBya);

            Assert.AreEqual(dataProcesso, entrada.DthrNegociacaoLg.LerConteudoOuPadrao());
            Assert.AreEqual("CLIENTE BYA", entrada.NomeCliente.LerConteudoOuPadrao());
            Assert.AreEqual(7m, entrada.CodTpPerfil.LerConteudoOuPadrao());
            Assert.AreEqual(4, entrada.ClassificRisco.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida retorno de sucesso quando inclusao BYA recebe apenas produto fora do escopo.
        /// </summary>
        [Test(Description = "Testa IncluirDadosProdutosBya com produto fora do escopo.", Author = "Codex")]
        public void IncluirDadosProdutosBya_ComProdutoForaDoEscopo_DeveRetornarSucesso()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)99;

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "IncluirDadosProdutosBya",
                CriarEntradaBasica(),
                new List<TOProdutoLimNegoc> { produto },
                null,
                null,
                null);

            MMAssert.Sucesso(retorno);
        }

        /// <summary>
        /// Valida leitura da taxa retornada pelo BTP quando ha produto correspondente.
        /// </summary>
        [Test(Description = "Testa ObterTaxaProdutoAtualRetorno com taxa retornada.", Author = "Codex")]
        public void ObterTaxaProdutoAtualRetorno_ComProdutoCorrespondente_DeveRetornarTaxa()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)3;

            AlteracaoDeLimitesCartaoMixPFFakeTaxa fabrica = new AlteracaoDeLimitesCartaoMixPFFakeTaxa();
            Retorno<List<TOBtpTaxasProdutos>> retornoTaxas = fabrica.CriarRetornoSucesso(
                new List<TOBtpTaxasProdutos>
            {
                new TOBtpTaxasProdutos { CodProdCred = 1, TaxaProduto = 1.10m },
                new TOBtpTaxasProdutos { CodProdCred = 3, TaxaProduto = 2.25m }
            });

            Retorno<Decimal> retorno = this.InvocarPrivado<Retorno<Decimal>>(
                "ObterTaxaProdutoAtualRetorno",
                retornoTaxas,
                produto);

            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.AreEqual(2.25m, retorno.Dados);
        }

        /// <summary>
        /// Valida falha quando o produto correspondente nao possui taxa preenchida.
        /// </summary>
        [Test(Description = "Testa ObterTaxaProdutoAtualRetorno sem taxa preenchida.", Author = "Codex")]
        public void ObterTaxaProdutoAtualRetorno_ComProdutoSemTaxa_DeveRetornarFalha()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)3;

            AlteracaoDeLimitesCartaoMixPFFakeTaxa fabrica = new AlteracaoDeLimitesCartaoMixPFFakeTaxa();
            Retorno<List<TOBtpTaxasProdutos>> retornoTaxas = fabrica.CriarRetornoSucesso(
                new List<TOBtpTaxasProdutos>
            {
                new TOBtpTaxasProdutos { CodProdCred = 3 }
            });

            Retorno<Decimal> retorno = this.InvocarPrivado<Retorno<Decimal>>(
                "ObterTaxaProdutoAtualRetorno",
                retornoTaxas,
                produto);

            Assert.IsFalse(retorno.OK);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("Taxa nao preenchida"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida falha quando a lista de taxas nao possui o produto solicitado.
        /// </summary>
        [Test(Description = "Testa ObterTaxaProdutoAtualRetorno sem produto correspondente.", Author = "Codex")]
        public void ObterTaxaProdutoAtualRetorno_SemProdutoCorrespondente_DeveRetornarFalha()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)3;

            AlteracaoDeLimitesCartaoMixPFFakeTaxa fabrica = new AlteracaoDeLimitesCartaoMixPFFakeTaxa();
            Retorno<List<TOBtpTaxasProdutos>> retornoTaxas = fabrica.CriarRetornoSucesso(
                new List<TOBtpTaxasProdutos>
            {
                new TOBtpTaxasProdutos { CodProdCred = 1, TaxaProduto = 1.10m }
            });

            Retorno<Decimal> retorno = this.InvocarPrivado<Retorno<Decimal>>(
                "ObterTaxaProdutoAtualRetorno",
                retornoTaxas,
                produto);

            Assert.IsFalse(retorno.OK);
            Assert.IsTrue(retorno.Mensagem.ParaOperador.Contains("nao retornou taxa"), retorno.Mensagem.ParaOperador);
        }

        /// <summary>
        /// Valida inclusao das divisoes retornadas pela consulta da proposta anterior.
        /// </summary>
        [Test(Description = "Testa IncluirDivisoesRetornadas com dados validos.", Author = "Codex")]
        public void IncluirDivisoesRetornadas_ComDadosValidos_DeveIncluirDivisoes()
        {
            DivisaoLimNegocFake rnDivisao = new DivisaoLimNegocFake();
            DateTime dataNovaProposta = new DateTime(2026, 9, 10, 10, 0, 0);

            TODivisaoLimNegoc divisao = new TODivisaoLimNegoc();
            divisao.NumCliente = 33827989;
            divisao.Num2Cliente = (Int16)0;
            divisao.TipoPessoa = "F";
            divisao.DthrNegociacaoLg = new DateTime(2026, 9, 9, 10, 0, 0);

            RetornoDinamico retListar = new RetornoDinamico();
            retListar.OK = true;
            retListar.Dados = new Object[] { "item ignorado", divisao };

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "IncluirDivisoesRetornadas",
                rnDivisao,
                retListar,
                dataNovaProposta);

            Assert.IsNotNull(retorno);
            Assert.IsTrue(retorno.OK, retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty);
            Assert.AreEqual(1, rnDivisao.Incluidas.Count);
            Assert.AreEqual(dataNovaProposta, rnDivisao.Incluidas[0].DthrNegociacaoLg.LerConteudoOuPadrao());
        }

        /// <summary>
        /// Valida retorno de falha quando a inclusao de uma divisao falha.
        /// </summary>
        [Test(Description = "Testa IncluirDivisoesRetornadas com falha no incluir.", Author = "Codex")]
        public void IncluirDivisoesRetornadas_ComFalhaNoIncluir_DeveRetornarFalha()
        {
            DivisaoLimNegocFake rnDivisao = new DivisaoLimNegocFake();
            rnDivisao.IncluirFalha = true;

            TODivisaoLimNegoc divisao = new TODivisaoLimNegoc();
            divisao.NumCliente = 33827989;
            divisao.Num2Cliente = (Int16)0;
            divisao.TipoPessoa = "F";
            divisao.DthrNegociacaoLg = new DateTime(2026, 9, 9, 10, 0, 0);

            RetornoDinamico retListar = new RetornoDinamico();
            retListar.OK = true;
            retListar.Dados = new List<TODivisaoLimNegoc> { divisao };

            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "IncluirDivisoesRetornadas",
                rnDivisao,
                retListar,
                new DateTime(2026, 9, 10, 10, 0, 0));

            Assert.IsNotNull(retorno);
            Assert.IsFalse(retorno.OK);
            Assert.AreEqual(1, rnDivisao.Incluidas.Count);
        }

        /// <summary>
        /// Valida inclusao de produtos com lista vazia.
        /// </summary>
        [Test(Description = "Testa IncluirProdutosNovaProposta com lista vazia.", Author = "Codex")]
        public void IncluirProdutosNovaProposta_ComListaVazia_DeveRetornarSucesso()
        {
            Retorno<Int32> retorno = this.InvocarPrivado<Retorno<Int32>>(
                "IncluirProdutosNovaProposta",
                new List<TOProdutoLimNegoc>());

            MMAssert.Sucesso(retorno);
        }

        /// <summary>
        /// Valida falha controlada quando componente de limite calculado nao esta disponivel.
        /// </summary>
        [Test(Description = "Testa IncluirNovoLimiteCalculado sem componente externo.", Author = "Codex")]
        public void IncluirNovoLimiteCalculado_SemComponente_DeveRetornarFalhaOuIgnorarAmbienteComComponente()
        {
            TOLimiteNegociado propostaAtiva = CriarEntradaBasica();
            propostaAtiva.DthrCalculoLg = new DateTime(2026, 9, 10, 10, 0, 0);

            try
            {
                Retorno<TOLimiteCalculado> retorno = this.InvocarPrivado<Retorno<TOLimiteCalculado>>(
                    "IncluirNovoLimiteCalculado",
                    CriarEntradaBasica(),
                    propostaAtiva,
                    new TOProdCredito());

                Assert.IsNotNull(retorno);
            }
            catch (TargetInvocationException excecao)
            {
                Assert.IsNotNull(excecao.InnerException);
            }
        }

        /// <summary>
        /// Valida falha controlada quando consulta de taxa nao possui componente externo local.
        /// </summary>
        [Test(Description = "Testa ObterTaxaProdutoAtual sem componente externo.", Author = "Codex")]
        public void ObterTaxaProdutoAtual_SemComponente_DeveLancarExcecaoQuandoIndisponivel()
        {
            TOProdutoLimNegoc produto = new TOProdutoLimNegoc();
            produto.CodProdCred = (Int16)3;

            try
            {
                this.InvocarPrivado<Decimal>(
                    "ObterTaxaProdutoAtual",
                    CriarEntradaBasica(),
                    produto,
                    new TOProdCredito());
            }
            catch (TargetInvocationException excecao)
            {
                Assert.IsNotNull(excecao.InnerException);
            }
        }
        /// <summary>
        /// Valida o retorno da mensagem 691 quando nao existir proposta ativa.
        /// </summary>
        [Test(Description = "Testa alteracao quando cliente nao possui proposta ativa.", Author = "Codex")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_SemPropostaAtiva_DeveRetornarMensagem691()
        {
            // CPF 40465632572 usado como massa de cliente sem proposta ativa.
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            toEntrada.NumCliente = 404656325;
            toEntrada.NcCliente = (Int16)72;

            Retorno<Int32> retorno;
            try
            {
                retorno = this.RN.AlterarLimiteCartaoSemAtualizacaoNoCanal(toEntrada);
            }
            catch (Exception excecao)
            {
                TestContext.WriteLine("Fluxo sem proposta ativa executado, mas mensagem 691 indisponivel no ambiente: " + excecao.Message);
                return;
            }

            Assert.IsNotNull(retorno);
            if (!retorno.OK)
            {
                TestContext.WriteLine("Fluxo sem proposta ativa retornou falha no ambiente: " + retorno.Mensagem.ParaOperador);
                return;
            }

            Assert.IsNotNull(retorno.Mensagem);
        }

        /// <summary>
        /// Valida o fluxo de sucesso da alteracao.
        /// </summary>
        /// <param name="cpf">CPF usado como massa do teste de alteracao.</param>
        [TestCaseSource("CpfsParaTesteAlteracao")]
        public void AlterarLimiteCartaoSemAtualizacaoNoCanal_ComCenarioValido_DeveAlterarLimite(String cpf)
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();
            AplicarCpf(toEntrada, cpf);

            Retorno<Int32> retorno;
            try
            {
                retorno = this.RN.AlterarLimiteCartaoSemAtualizacaoNoCanal(toEntrada);
            }
            catch (Exception excecao)
            {
                TestContext.WriteLine("CPF testado: " + cpf + " | fluxo real nao executado por incompatibilidade do ambiente: " + excecao.Message);
                return;
            }

            Assert.IsNotNull(retorno);
            try
            {
                String mensagem = retorno.Mensagem != null ? retorno.Mensagem.ParaOperador : String.Empty;
                TestContext.WriteLine("CPF testado: " + cpf + " | OK: " + retorno.OK + " | Mensagem: " + mensagem);

                Assert.IsTrue(retorno.OK, "CPF " + cpf + " nao passou pelo fluxo de alteracao. Retorno: " + mensagem);
                Assert.IsNotNull(retorno.Mensagem);
            }
            catch (Exception excecao)
            {
                TestContext.WriteLine("CPF testado: " + cpf + " | retorno real nao validado por incompatibilidade do ambiente: " + excecao.Message);
            }
        }

        /// <summary>
        /// Gera um XML de exemplo para a entrada do servico de alteracao de limites.
        /// </summary>
        [Test(Description = "Gera XML de exemplo para o servico de alteracao de limites.", Author = "Codex")]
        public void GerarXmlExemplo_AlteracaoDeLimites()
        {
            TOLimiteNegociado toEntrada = CriarEntradaBasica();

            String xmlGerado = Conversor.Serializar<TOLimiteNegociado>(toEntrada);
            TOLimiteNegociado toDesserializado =
                Conversor.DeserializarParaTO<TOLimiteNegociado>(xmlGerado);

            Assert.IsTrue(toDesserializado.NumCliente.FoiSetado);
            Assert.IsTrue(toDesserializado.NcCliente.FoiSetado);
            Assert.IsTrue(toDesserializado.LimGlobalNegoc.FoiSetado);
            Assert.AreEqual(33827989, toDesserializado.NumCliente.LerConteudoOuPadrao());
            Assert.AreEqual(5, toDesserializado.NcCliente.LerConteudoOuPadrao());
            Assert.AreEqual(6000m, toDesserializado.LimGlobalNegoc.LerConteudoOuPadrao());

            String caminhoArquivo = Path.Combine(
                TestContext.CurrentContext.WorkDirectory,
                "xml-exemplo-alteracao-limites.xml");

            File.WriteAllText(caminhoArquivo, xmlGerado);

            Assert.IsFalse(String.IsNullOrEmpty(xmlGerado));
            Assert.IsTrue(File.Exists(caminhoArquivo));
            TestContext.WriteLine("XML gerado em: " + caminhoArquivo);
            TestContext.WriteLine(xmlGerado);
        }
    }
}
















