using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static partial class Program
{
    private static void VerificarTradutorSemReflexao()
    {
        string original = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TradutorOriginal.cs.txt"));
        string atual = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fontes", "Tradutor.cs"));
        Check(!atual.Contains("System.Reflection") && !atual.Contains("GetType(") && !atual.Contains(".Invoke("), "Tradutor sem reflection");
        string[] nomes = { "ConverterTOProdutoLimNegocParaListaTOClienteCampoBya", "CriarClienteCampoBya", "AdicionarCampoOpcionalPorReflexao", "TryLerCampoComoString", "AdicionarCampoOpcional", "ObterValorLimiteBya" };
        string estrutura = @"
using System;
using System.Collections.Generic;
using System.Reflection;
public struct Campo<T> {
    public bool FoiSetado { get; set; }
    private T valor;
    public T LerConteudoOuPadrao() { return valor; }
    public static implicit operator Campo<T>(T v) { return new Campo<T> { FoiSetado = true, valor = v }; }
}
public class TOLimiteNegociado {
    public Campo<int> NumCliente; public Campo<short> NcCliente; public Campo<string> TipoPessoa;
}
public class TOProdutoLimNegoc {
    public Campo<short> CodProdCred { get; set; }
    public Campo<decimal> VlrUtilizado { get; set; }
    public Campo<decimal> VlrContratado { get; set; }
    public Campo<short> EctProduto { get; set; }
    public Campo<short> DiaVcto { get; set; }
    public Campo<string> IndValorBpv { get; set; }
}
public class TOClienteCampoBya {
    public short CodProcesso, CodProdCred, CodSeqCampo, Num2Cliente, NcCliente;
    public int NumCliente; public string TipoPessoa, Conteudo; public DateTime UltAtualizacao;
}
public class TradutorTeste {
    public InfraSimulada Infra = new InfraSimulada();
@METODOS@
    public static string Executar() {
        var t = new TradutorTeste();
        var e = new TOLimiteNegociado { NumCliente = 1234, NcCliente = 5, TipoPessoa = ""F"" };
        var saida = new List<string>();
        foreach (short produto in new short[] { 1, 2, 3, 31 }) {
            for (int modo = 0; modo < 3; modo++) {
                var p = new TOProdutoLimNegoc { CodProdCred = produto, VlrUtilizado = 12.34m, VlrContratado = 500m };
                if (modo > 0) {
                    p.VlrContratado = modo == 1 ? 700m : 0m;
                    p.EctProduto = 1; p.DiaVcto = 10;
                    p.IndValorBpv = modo == 1 ? ""S"" : """";
                }
                foreach (var c in t.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(e, p)) {
                    saida.Add(produto + "":"" + modo + "":"" + c.CodProcesso + "":"" + c.CodSeqCampo + "":"" + c.Conteudo + "":"" + c.NumCliente + "":"" + c.NcCliente + "":"" + c.TipoPessoa);
                }
            }
        }
        @VALIDAR_FALHA@
        return String.Join(""|"", saida);
    }
} ";
        estrutura += @"
public class Retorno<T> { public bool OK; public T Dados; public string Mensagem; }
public class OperacaoRealizadaMensagem { }
public class CampoObrigatorioMensagem { public string Campo; public CampoObrigatorioMensagem(string campo) { Campo = campo; } }
public class InfraSimulada {
 public Retorno<T> RetornarSucesso<T>(T dados, OperacaoRealizadaMensagem m) { return new Retorno<T> { OK = true, Dados = dados }; }
 public Retorno<T> RetornarFalha<T>(CampoObrigatorioMensagem m) { return new Retorno<T> { OK = false, Mensagem = m.Campo }; }
 public Retorno<T> TratarExcecao<T>(Exception ex) { return new Retorno<T> { OK = false, Mensagem = ex.Message }; }
}";
        var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator)
            .Select(p => MetadataReference.CreateFromFile(p)).ToArray();
        var culturaAnterior = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            foreach (string cultura in new[] { "pt-BR", "en-US" })
            {
                System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(cultura);
                var resultados = new System.Collections.Generic.List<string>();
                foreach (string fonte in new[] { original, atual })
                {
                    var metodos = CSharpSyntaxTree.ParseText(fonte).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>()
                        .Where(m => nomes.Contains(m.Identifier.Text));
                    string codigo = estrutura.Replace("@METODOS@", string.Join(Environment.NewLine, metodos.Select(m => m.ToFullString())));
                    if (fonte == atual)
                    {
                        codigo = codigo.Replace("t.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(e, p))", "t.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(e, p).Dados)");
                        codigo = codigo.Replace("@VALIDAR_FALHA@", "var falha = t.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(e, new TOProdutoLimNegoc()); if (falha.OK || falha.Mensagem != \"VLR_CONTRATADO\") throw new Exception(\"Faltou retorno de falha\"); var excecao = t.ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(e, null); if (excecao.OK) throw new Exception(\"Faltou tratar excecao\"); saida.Add(\"limite ausente\");");
                    }
                    else
                    {
                        codigo = codigo.Replace("@VALIDAR_FALHA@", "try { t.ObterValorLimiteBya(new TOProdutoLimNegoc()); throw new Exception(\"Faltou validar limite ausente\"); } catch (InvalidOperationException) { saida.Add(\"limite ausente\"); }");
                    }
                    var compilacao = CSharpCompilation.Create("TradutorTeste" + Guid.NewGuid().ToString("N"), new[] { CSharpSyntaxTree.ParseText(codigo) }, referencias,
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
                    using (var memoria = new MemoryStream())
                    {
                        var resultado = compilacao.Emit(memoria);
                        Check(resultado.Success, string.Join(Environment.NewLine, resultado.Diagnostics));
                        resultados.Add((string)Assembly.Load(memoria.ToArray()).GetType("TradutorTeste").GetMethod("Executar").Invoke(null, null));
                    }
                }
                Check(resultados[0] == resultados[1], "Tradutor preserva campos, ordem, formatos e falha: " + cultura);
            }
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = culturaAnterior; }
        Console.WriteLine("PASS tradutor sem reflection: equivalencia com original para produtos 1/2/3/31, opcionais, limites e culturas; TOs simulados");
    }
}
