// Executa o fonte real dos itens 13/14 com dependencias simuladas.
// Nao substitui testes de integracao PWX, DB2, BYA ou BSS.
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Bergs.Ble.Blebtoxn;
using Bergs.Ble.Bleslnxn;
using Bergs.Ble.Blesplxn;
using Bergs.Ble.Blesexxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;

namespace Bergs.Pwx.Pwxoiexn.Mensagens
{
    public class Mensagem { public string ParaOperador; }
    public class CampoObrigatorioMensagem : Mensagem { public CampoObrigatorioMensagem(string campo) { ParaOperador = campo; } }
    public class OperacaoRealizadaMensagem : Mensagem { public OperacaoRealizadaMensagem() { } public OperacaoRealizadaMensagem(string texto) { ParaOperador = texto; } }
}
namespace Bergs.Pwx.Pwxoiexn
{
    public struct Campo<T>
    {
        private T valor;
        public bool FoiSetado { get; private set; }
        public T LerConteudoOuPadrao() { return valor; }
        public static implicit operator Campo<T>(T v) { return new Campo<T> { valor = v, FoiSetado = true }; }
    }
    public class Retorno<T>
    {
        public bool OK { get; set; } = true;
        public T Dados { get; set; }
        public Mensagem Mensagem { get; set; } = new Mensagem();
    }
    public class InfraTeste
    {
        public ProdutoLimNegoc Produto = new ProdutoLimNegoc();
        public LimiteNegociado Limite = new LimiteNegociado();
        public Comunicacao Comunicacao = new Comunicacao();
        public T InstanciarRN<T>()
        {
            if (typeof(T) == typeof(ProdutoLimNegoc)) return (T)(object)Produto;
            if (typeof(T) == typeof(LimiteNegociado)) return (T)(object)Limite;
            return (T)(object)Comunicacao;
        }
        public Retorno<T> RetornarSucesso<T>(T dados, Mensagem msg) { return new Retorno<T> { Dados = dados, Mensagem = msg }; }
        public Retorno<T> RetornarFalha<T>(Mensagem msg) { return new Retorno<T> { OK = false, Mensagem = msg }; }
    }
}
namespace Bergs.Ble.Blebtoxn
{
    public enum SimNao { Sim, Nao }
    public enum TiposPessoa { Fisica, Juridica }
    public enum EnumCodCanalDemanda { Mobile = 'M', Intranet = 'I' }
    public class TOLimiteNegociado
    {
        public Campo<string> CodCliente { get; set; }
        public Campo<int> NumCliente; public Campo<short> Num2Cliente; public Campo<short> NcCliente;
        public Campo<TiposPessoa> TipoPessoa; public Campo<DateTime> DthrNegociacaoLg;
        public Campo<DateTime> UltAtualizacao; public Campo<DateTime> DtEncerramento;
        public Campo<string> CodOperadorEnc; public Campo<short> SitNegociacao;
        public Campo<string> NumUnicoCredito;
        public Campo<decimal> LimGlobalNegoc { get; set; }
        public Campo<decimal> LimiteContratado { get; set; }
    }
    public class TOProdutoLimNegoc
    {
        public Campo<String> AuxDthrNegociacaoLg { get; set; }
        public Campo<Decimal> PercUtilizDistr { get; set; }
        public Campo<String> AuxUltAtualizacao { get; set; }
        public Campo<Int16> CodLg { get; set; }
        public Campo<Decimal> PercAmortNegoc { get; set; }
        public Campo<Int16> PrazoNegoc { get; set; }
        public Campo<String> UnidadeNegoc { get; set; }
        public Campo<Int16> EctProduto { get; set; }
        public Campo<Int16> DiaVcto { get; set; }
        public Campo<Int32> CodPlanoTarifa { get; set; }
        public Campo<DateTime> IdOperacaoBju { get; set; }
        public Campo<String> IndLimiteCanal { get; set; }
        public Campo<String> IndValorBpv { get; set; }
        public Campo<List<TOBssLimiteCartao>> CartoesCredito { get; set; }
        public Campo<String> SitDeferimento { get; set; }
        public Campo<String> DescrEncerramento { get; set; }
        public Campo<String> IndAutorizaBxf { get; set; }
        public Campo<int> NumCliente { get; set; } public Campo<short> Num2Cliente { get; set; } public Campo<string> TipoPessoa { get; set; }
        public Campo<DateTime> DthrNegociacaoLg { get; set; } public Campo<DateTime> UltAtualizacao { get; set; }
        public Campo<string> TipoProdCred { get; set; } public Campo<short> CodProdCred { get; set; }
        public Campo<string> SitProduto { get; set; } public Campo<short> CodEncerramento { get; set; }
        public Campo<DateTime> DtEncerramento { get; set; } public Campo<string> CodOperadorEnc { get; set; }
        public Campo<string> IndStatusBya { get; set; } public Campo<decimal> VlrUtilizado { get; set; }
        public Campo<decimal> VlrNegociado { get; set; } public Campo<decimal> VlrContratado { get; set; }
        public Campo<decimal> LimiteContratado { get; set; } public Campo<decimal> TaxaNegoc { get; set; }
        public Campo<decimal> LimiteProdCred { get; set; } public Campo<decimal> VlrDeferido { get; set; }
        public Campo<decimal> LimiteDeferido { get; set; } public Campo<decimal> VlrRegistrado { get; set; }
        public Campo<SimNao> IndValidaSaldo { get; set; }
    }
    public class TOProdCredito
    {
        public Campo<decimal> PercAmortizacao { get; set; }
    }
    public class TOBssLimiteCartao
    {
        public Campo<decimal> CodCliente { get; set; } public object TipoPessoa { get; set; }
        public Campo<long> NovoLimite { get; set; } public string NumSistLimite { get; set; }
        public Campo<EnumCodCanalDemanda> CodCanalDemanda { get; set; } public bool AcessaCalculadoraBle { get; set; }
        public Campo<short> CodCanalDemandaEspecifica { get; set; }
    }
}
namespace Bergs.Ble.Bleslnxn
{
    public class LimiteNegociado
    {
        public Func<TOLimiteNegociado, Retorno<TOLimiteNegociado>> AoObter;
        public Func<TOLimiteNegociado, Retorno<int>> AoAlterar;
        public Retorno<TOLimiteNegociado> Obter(TOLimiteNegociado to) { return AoObter(to); }
        public Retorno<int> Alterar(TOLimiteNegociado to) { return AoAlterar(to); }
    }
}
namespace Bergs.Ble.Blesplxn
{
    public class ProdutoLimNegoc
    {
        public Func<TOProdutoLimNegoc, Retorno<TOProdutoLimNegoc>> AoObter;
        public Func<TOProdutoLimNegoc, Retorno<int>> AoAlterar;
        public Retorno<TOProdutoLimNegoc> Obter(TOProdutoLimNegoc to) { return AoObter(to); }
        public Retorno<int> Alterar(TOProdutoLimNegoc to) { return AoAlterar(to); }
    }
}
namespace Bergs.Ble.Blesexxn
{
    public class Comunicacao
    {
        public TOBssLimiteCartao Enviado;
        public Retorno<int> Resultado = new Retorno<int> { Dados = 1 };
        public Retorno<int> BssAlteraLimiteAutomatico(TOBssLimiteCartao to) { Enviado = to; return Resultado; }
    }
}
namespace Bergs.Ble.Blessexn
{
    public partial class AlteracaoDeLimitesCartaoMixPF
    {
        public InfraTeste Infra = new InfraTeste();
        // Adaptadores externos simulados; a logica dos itens 13/14 e compilada do arquivo real.
        private object CriarInstanciaPorTipo(string tipo) { return new TOBssLimiteCartao(); }
        private void DefinirPropriedade(object destino, string nome, object valor) { destino.GetType().GetProperty(nome).SetValue(destino, valor); }
        private object InvocarMetodo(object destino, string nome, object[] args) { return destino.GetType().GetMethod(nome).Invoke(destino, args); }
        private bool RetornoEstaOk(object ret) { return ((Retorno<int>)ret).OK; }
        private Mensagem ObterMensagemRetorno(object ret) { return ((Retorno<int>)ret).Mensagem; }
        private string ObterCpfSemFormatacao(TOLimiteNegociado to) { return to.NumCliente.LerConteudoOuPadrao().ToString("D9") + to.NcCliente.LerConteudoOuPadrao().ToString("D2"); }
        public Retorno<int> Encerrar(TOLimiteNegociado e, TOLimiteNegociado p, List<TOProdutoLimNegoc> l) { return EncerrarPropostaAnterior(e, p, l); }
        public Retorno<int> Ativar(TOLimiteNegociado e, DateTime d, List<TOProdutoLimNegoc> l) { return AtivarNovaPropostaEProdutos(e, d, l); }
        public Retorno<int> Bss(TOLimiteNegociado e, TOLimiteNegociado p, Comunicacao c = null) { return AtualizarLimiteGlobalBss(e, p, c); }
    }
}
public static partial class Program
{
    private static readonly DateTime Antiga = new DateTime(2026, 1, 1);
    private static readonly DateTime Nova = new DateTime(2026, 9, 10, 12, 0, 0);
    private static readonly DateTime Versao = Nova.AddTicks(123456);
    private static TOLimiteNegociado Entrada() { return new TOLimiteNegociado { NumCliente = 1234, NcCliente = 5, TipoPessoa = TiposPessoa.Fisica, CodOperadorEnc = "T00001" }; }
    private static TOLimiteNegociado Anterior() { return new TOLimiteNegociado { DthrNegociacaoLg = Antiga, UltAtualizacao = Versao, NumUnicoCredito = "credito-anterior" }; }
    private static TOProdutoLimNegoc Produto(short codigo, string situacao = "P") { return new TOProdutoLimNegoc { CodProdCred = codigo, TipoProdCred = "R", TipoPessoa = "Fisica", SitProduto = situacao, UltAtualizacao = Versao }; }
    private static void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
    private static void EsperarErro(Func<Retorno<int>> acao, string campo)
    {
        var retorno = acao();
        Check(retorno != null && !retorno.OK && retorno.Mensagem != null &&
            retorno.Mensagem.ParaOperador.Contains(campo), "Esperado retorno de falha: " + campo);
    }
    public static void Main()
    {
        VerificarFontesEConversoes();
        VerificarCalculoEClonagem();
        VerificarTaxaTipada();
        VerificarMixTipado();
        VerificarContratoLimiteNegociado();
        VerificarChamadasBya();
        VerificarTradutorSemReflexao();
        var servico = new Bergs.Ble.Blessexn.AlteracaoDeLimitesCartaoMixPF();
        var entrada = Entrada(); var proposta = Anterior();
        var produtos = new List<TOProdutoLimNegoc> { Produto(1, "C"), Produto(3, "C") };
        var ordem = new List<string>();
        servico.Infra.Produto.AoAlterar = to => {
            Check(to.TipoPessoa.LerConteudoOuPadrao() == "F", "TipoPessoa produto");
            Check(to.DthrNegociacaoLg.LerConteudoOuPadrao() == Antiga, "Chave antiga");
            Check(to.UltAtualizacao.LerConteudoOuPadrao() == Versao, "Concorrencia antiga");
            Check(to.CodEncerramento.LerConteudoOuPadrao() == 108 && to.SitProduto.LerConteudoOuPadrao() == "E", "Encerramento");
            Check(to.CodOperadorEnc.LerConteudoOuPadrao() == "T00001", "Operador");
            ordem.Add("produto"); return new Retorno<int>();
        };
        servico.Infra.Limite.AoAlterar = to => {
            Check(to.DthrNegociacaoLg.LerConteudoOuPadrao() == Antiga && to.UltAtualizacao.LerConteudoOuPadrao() == Versao, "Proposta antiga");
            ordem.Add("proposta"); return new Retorno<int>();
        };
        Check(servico.Encerrar(entrada, proposta, produtos).OK, "Encerrar");
        Check(string.Join(",", ordem) == "produto,produto,proposta", "Ordem encerramento");
        Check(produtos.All(p => p.SitProduto.LerConteudoOuPadrao() == "C") && !proposta.DtEncerramento.FoiSetado, "Nao mutar originais");
        Console.WriteLine("PASS encerramento, chaves antigas, operador, tipo F e preservacao dos originais");

        var falha = new Retorno<int> { OK = false };
        ordem.Clear(); servico.Infra.Produto.AoAlterar = to => falha;
        Check(ReferenceEquals(servico.Encerrar(entrada, proposta, produtos), falha) && ordem.Count == 0, "Parar antes de encerrar proposta");
        EsperarErro(() => servico.Encerrar(entrada, proposta, new List<TOProdutoLimNegoc> { new TOProdutoLimNegoc() }), "ULT_ATUALIZACAO");
        Console.WriteLine("PASS propagacao de falha no produto e ausencia de versao");

        ordem.Clear();
        servico.Infra.Limite.AoObter = to => { Check(to.DthrNegociacaoLg.LerConteudoOuPadrao() == Nova, "Consulta chave nova"); ordem.Add("obter-proposta"); return new Retorno<TOLimiteNegociado> { Dados = new TOLimiteNegociado { UltAtualizacao = Versao } }; };
        servico.Infra.Limite.AoAlterar = to => { Check(to.UltAtualizacao.LerConteudoOuPadrao() == Versao && to.SitNegociacao.LerConteudoOuPadrao() == 2, "Ativar proposta"); ordem.Add("ativar-proposta"); return new Retorno<int>(); };
        servico.Infra.Produto.AoObter = to => { Check(to.TipoPessoa.LerConteudoOuPadrao() == "F" && to.DthrNegociacaoLg.LerConteudoOuPadrao() == Nova, "Consulta produto novo"); ordem.Add("obter-produto"); return new Retorno<TOProdutoLimNegoc> { Dados = new TOProdutoLimNegoc { UltAtualizacao = Versao.AddTicks(5) } }; };
        servico.Infra.Produto.AoAlterar = to => { Check(to.UltAtualizacao.LerConteudoOuPadrao() == Versao.AddTicks(5) && to.SitProduto.LerConteudoOuPadrao() == "C", "Versao persistida produto"); ordem.Add("ativar-produto"); return new Retorno<int>(); };
        Check(servico.Ativar(entrada, Nova, new List<TOProdutoLimNegoc> { Produto(3), Produto(1, "N") }).OK, "Ativar");
        Check(string.Join(",", ordem) == "obter-proposta,ativar-proposta,obter-produto,ativar-produto", "Ordem e filtro P");
        Console.WriteLine("PASS ativacao, versoes obtidas do banco e filtro de produtos P");

        ordem.Clear();
        servico.Infra.Limite.AoObter = to => new Retorno<TOLimiteNegociado> { OK = false, Mensagem = falha.Mensagem };
        Check(!servico.Ativar(entrada, Nova, produtos).OK && ordem.Count == 0, "Falha consulta nao altera");
        servico.Infra.Limite.AoObter = to => new Retorno<TOLimiteNegociado> { Dados = new TOLimiteNegociado() };
        EsperarErro(() => servico.Ativar(entrada, Nova, produtos), "ULT_ATUALIZACAO");
        Console.WriteLine("PASS falha e ausencia de versao na consulta de ativacao");

        // As validacoes devem retornar falha antes da chamada dependente.
        servico.Infra.Produto.AoAlterar = to => { throw new Exception("Nao alterar produto invalido"); };
        servico.Infra.Limite.AoAlterar = to => { throw new Exception("Nao alterar proposta invalida"); };
        EsperarErro(() => servico.Encerrar(entrada, new TOLimiteNegociado(), new List<TOProdutoLimNegoc>()), "ULT_ATUALIZACAO");
        var semChave = new TOProdutoLimNegoc { UltAtualizacao = Versao, SitProduto = "P" };
        EsperarErro(() => servico.Encerrar(entrada, proposta, new List<TOProdutoLimNegoc> { semChave }), "TIPO_PROD_CRED");
        servico.Infra.Limite.AoObter = to => new Retorno<TOLimiteNegociado> { Dados = new TOLimiteNegociado { UltAtualizacao = Versao } };
        servico.Infra.Limite.AoAlterar = to => new Retorno<int>();
        servico.Infra.Produto.AoObter = to => { throw new Exception("Nao consultar produto sem chave"); };
        EsperarErro(() => servico.Ativar(entrada, Nova, new List<TOProdutoLimNegoc> { semChave }), "TIPO_PROD_CRED");
        servico.Infra.Produto.AoObter = to => new Retorno<TOProdutoLimNegoc> { Dados = new TOProdutoLimNegoc() };
        EsperarErro(() => servico.Ativar(entrada, Nova, new List<TOProdutoLimNegoc> { Produto(3) }), "ULT_ATUALIZACAO");
        Console.WriteLine("PASS validacoes retornam falha e impedem consultas/alteracoes dependentes");

        Check(servico.Bss(entrada, proposta).OK, "BSS sem BYA");
        TOBssLimiteCartao bss = servico.Infra.Comunicacao.Enviado;
        Check(bss.CodCliente.FoiSetado && bss.CodCliente.LerConteudoOuPadrao() == 123405m && bss.NumSistLimite == "credito-anterior", "CPF numerico e credito BSS");
        Check(bss.NovoLimite.FoiSetado && bss.NovoLimite.LerConteudoOuPadrao() == 0L && bss.CodCanalDemanda.FoiSetado && bss.CodCanalDemanda.LerConteudoOuPadrao() == EnumCodCanalDemanda.Mobile && !bss.AcessaCalculadoraBle && bss.CodCanalDemandaEspecifica.FoiSetado && bss.CodCanalDemandaEspecifica.LerConteudoOuPadrao() == 27, "Contrato BSS");
        var comunicacao = new Comunicacao { Resultado = falha };
        Check(!servico.Bss(entrada, proposta, comunicacao).OK && comunicacao.Enviado != null, "Falha BSS");
        Check(!servico.Bss(entrada, proposta, new Comunicacao { Resultado = null }).OK, "Retorno BSS nulo");
        var semMensagem = servico.Bss(entrada, proposta, new Comunicacao { Resultado = new Retorno<int> { OK = false, Mensagem = null } });
        Check(!semMensagem.OK && semMensagem.Mensagem != null, "Falha BSS sem mensagem");
        EsperarErro(() => servico.Bss(entrada, new TOLimiteNegociado()), "NUM_UNICO_CREDITO");
        Console.WriteLine("PASS payload BSS, dependencia opcional BYA e propagacao de falhas");
    }

    private static void VerificarFontesEConversoes()
    {
        string pasta = Path.Combine(AppContext.BaseDirectory, "Fontes");
        foreach (string fonte in Directory.GetFiles(pasta, "*.cs"))
        {
            var arvore = CSharpSyntaxTree.ParseText(File.ReadAllText(fonte), new CSharpParseOptions(LanguageVersion.CSharp7_3));
            var erros = arvore.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
            Check(erros.Length == 0, string.Join(Environment.NewLine, erros.Select(e => e.ToString())));
            if (Path.GetFileName(fonte) == "Ativacao.cs")
            {
                var nos = arvore.GetRoot().DescendantNodes().ToArray();
                Check(nos.OfType<IfStatementSyntax>().All(i => i.Statement is BlockSyntax), "Todos os ifs da ativacao devem usar chaves");
                Check(!nos.OfType<ThrowStatementSyntax>().Any(), "Validacoes da ativacao devem retornar falha");
                Check(!nos.OfType<UsingDirectiveSyntax>().Any(u => u.Alias != null), "Ativacao sem alias de using");
            }
        }
        string principal = File.ReadAllText(Path.Combine(pasta, "Principal.cs"));
        var raizPrincipal = CSharpSyntaxTree.ParseText(principal).GetRoot();
        Check(raizPrincipal.DescendantNodes().OfType<IfStatementSyntax>()
                .All(item => item.Statement is BlockSyntax),
            "Todos os ifs da classe de alteracao devem usar chaves");
        Check(!raizPrincipal.DescendantNodes().OfType<ThrowStatementSyntax>().Any(),
            "Classe de alteracao nao deve usar throw para retornar falhas");
        string[] reflectionProibida =
        {
            "System.Reflection", "MethodInfo", "PropertyInfo", "BindingFlags",
            ".GetMethod(", ".GetMethods(", ".GetProperty(", ".Invoke(",
            "Activator.", "Type.GetType(", "MakeGenericMethod"
        };
        Check(reflectionProibida.All(item => !principal.Contains(item)),
            "Classe de alteracao nao deve conter APIs de reflection");
        string arquivoTestes = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "bleu01xn_tests", "pgm", "Bleu01xn_AlteracaoDeLimitesCartaoMixPFTests.cs"));
        var arvoreTestes = CSharpSyntaxTree.ParseText(
            File.ReadAllText(arquivoTestes),
            new CSharpParseOptions(LanguageVersion.CSharp7_3));
        var errosTestes = arvoreTestes.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .ToArray();
        Check(errosTestes.Length == 0, string.Join(Environment.NewLine, errosTestes.Select(e => e.ToString())));
        Console.WriteLine("PASS sintaxe C# 7.3 e ausencia de APIs de reflection na classe de alteracao");
    }
}
