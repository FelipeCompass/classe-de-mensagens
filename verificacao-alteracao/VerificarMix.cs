using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static partial class Program
{
    private static void VerificarMixTipado()
    {
        var raiz = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fontes", "Principal.cs"))).GetRoot();
        var metodos = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>().Where(m =>
            m.Identifier.Text == "NormalizarProdutosMix" || m.Identifier.Text == "MapearParaTOProdCredito").ToArray();
        Check(metodos.Length == 2, "Metodos do Mix encontrados");
        string codigo = @"
using System;
using System.Collections.Generic;
using System.Globalization;
public struct Campo<T> {
 public bool FoiSetado; private T valor;
 public T LerConteudoOuPadrao() { return valor; }
 public static implicit operator Campo<T>(T v) { return new Campo<T> { FoiSetado = true, valor = v }; }
}
public class Mensagem { public string ParaOperador; }
public class OperacaoRealizadaMensagem : Mensagem { public OperacaoRealizadaMensagem() { } public OperacaoRealizadaMensagem(string texto) { ParaOperador = texto; } }
public class Retorno<T> { public bool OK = true; public T Dados; public Mensagem Mensagem; }
public class InfraTeste {
 public Retorno<T> RetornarSucesso<T>(T dados, Mensagem mensagem) { return new Retorno<T> { Dados = dados, Mensagem = mensagem }; }
 public Retorno<T> RetornarFalha<T>(Mensagem mensagem) { return new Retorno<T> { OK = false, Mensagem = mensagem }; }
}
public class TOProdCredito {
 public Campo<short> CodProdCred, ClassificRisco, PrazoPadrao;
 public Campo<string> CodContaMae, TipoProdCred, UnidadePrazo;
 public Campo<decimal> CodTpPerfil, PercAmortizacao;
}
public class TOListarProdMix : TOProdCredito { public Campo<decimal> CodTpPerfilMix, ClassifRiscoMix; }
public class Teste {
 public InfraTeste Infra = new InfraTeste();
" + string.Join(Environment.NewLine, metodos.Select(m => m.ToFullString())) + @"
 public static void Executar() {
  var t = new Teste();
  var origem = new TOListarProdMix { CodProdCred = 3, CodTpPerfil = 1m, ClassificRisco = 2,
   CodTpPerfilMix = 4m, ClassifRiscoMix = 5m, PercAmortizacao = 0m, TipoProdCred = """", UnidadePrazo = ""M"" };
  var r = new Retorno<List<TOListarProdMix>> { Dados = new List<TOListarProdMix> { null, origem } };
  var lista = t.NormalizarProdutosMix(r).Dados;
  if (lista.Count != 1) throw new Exception(""Itens nulos"");
  var d = lista[0];
  if (d.CodTpPerfil.LerConteudoOuPadrao() != 4m || d.ClassificRisco.LerConteudoOuPadrao() != 5) throw new Exception(""Precedencia Mix"");
  if (!d.PercAmortizacao.FoiSetado || d.PercAmortizacao.LerConteudoOuPadrao() != 0m || d.TipoProdCred.FoiSetado || d.PrazoPadrao.FoiSetado) throw new Exception(""Preservacao de campos"");
  if (origem.ClassificRisco.LerConteudoOuPadrao() != 2) throw new Exception(""Origem alterada"");
  origem.CodTpPerfilMix = default(Campo<decimal>); origem.ClassifRiscoMix = default(Campo<decimal>);
  d = t.MapearParaTOProdCredito(origem);
  if (d.CodTpPerfil.LerConteudoOuPadrao() != 1m || d.ClassificRisco.LerConteudoOuPadrao() != 2) throw new Exception(""Fallback de perfil/risco"");
  if (t.NormalizarProdutosMix(new Retorno<List<TOListarProdMix>>()).Dados.Count != 0) throw new Exception(""Lista nula"");
  if (t.NormalizarProdutosMix(new Retorno<List<TOListarProdMix>> { OK = false }).OK) throw new Exception(""Falha ignorada"");
 }
}";
        var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator).Select(p => MetadataReference.CreateFromFile(p));
        var compilacao = CSharpCompilation.Create("TesteMixTipado", new[] { CSharpSyntaxTree.ParseText(codigo) }, referencias, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using (var memoria = new MemoryStream())
        {
            var resultado = compilacao.Emit(memoria);
            Check(resultado.Success, string.Join(Environment.NewLine, resultado.Diagnostics));
            Assembly.Load(memoria.ToArray()).GetType("Teste").GetMethod("Executar").Invoke(null, null);
        }
        Console.WriteLine("PASS Mix tipado: precedencia, campos ausentes, zero, origem preservada e falhas; TOs simulados");
    }
}
