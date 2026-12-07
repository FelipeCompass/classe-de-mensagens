using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static partial class Program
{
    private static void VerificarTaxaTipada()
    {
        var raiz = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fontes", "Principal.cs"))).GetRoot();
        var metodo = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(m => m.Identifier.Text == "ObterTaxaProdutoAtualRetorno");
        string codigo = @"
using System;
using System.Collections.Generic;
public struct Campo<T> {
 public bool FoiSetado; private T valor;
 public T LerConteudoOuPadrao() { return valor; }
 public static implicit operator Campo<T>(T v) { return new Campo<T> { FoiSetado = true, valor = v }; }
}
public class Mensagem { }
public class OperacaoRealizadaMensagem : Mensagem { public OperacaoRealizadaMensagem() { } public OperacaoRealizadaMensagem(string texto) { } }
public class Retorno<T> { public bool OK = true; public T Dados; public Mensagem Mensagem; }
public class InfraTeste {
 public Retorno<T> RetornarSucesso<T>(T dados, Mensagem mensagem) { return new Retorno<T> { Dados = dados, Mensagem = mensagem }; }
 public Retorno<T> RetornarFalha<T>(Mensagem mensagem) { return new Retorno<T> { OK = false, Mensagem = mensagem }; }
}
public class TOBtpTaxasProdutos { public Campo<short> CodProdCred; public Campo<decimal> TaxaProduto; }
public class TOProdutoLimNegoc { public Campo<short> CodProdCred; }
public class Teste {
 public InfraTeste Infra = new InfraTeste();
" + metodo.ToFullString() + @"
 public static void Executar() {
  var t = new Teste(); var produto = new TOProdutoLimNegoc { CodProdCred = 3 };
  var retorno = new Retorno<List<TOBtpTaxasProdutos>> { Dados = new List<TOBtpTaxasProdutos> {
   null, new TOBtpTaxasProdutos(), new TOBtpTaxasProdutos { CodProdCred = 1, TaxaProduto = 9m },
   new TOBtpTaxasProdutos { CodProdCred = 3, TaxaProduto = 2.45m } } };
  if (t.ObterTaxaProdutoAtualRetorno(retorno, produto).Dados != 2.45m) throw new Exception(""Produto incorreto"");
  retorno.Dados[3].TaxaProduto = 0m;
  if (t.ObterTaxaProdutoAtualRetorno(retorno, produto).Dados != 0m) throw new Exception(""Zero e taxa valida"");
  retorno.Dados[3].TaxaProduto = default(Campo<decimal>);
  if (t.ObterTaxaProdutoAtualRetorno(retorno, produto).OK) throw new Exception(""Taxa ausente deveria falhar"");
  retorno.Dados = null;
  if (t.ObterTaxaProdutoAtualRetorno(retorno, produto).OK) throw new Exception(""Produto ausente deveria falhar"");
 }
}";
        var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator)
            .Select(p => MetadataReference.CreateFromFile(p));
        var compilacao = CSharpCompilation.Create("TesteTaxaTipada", new[] { CSharpSyntaxTree.ParseText(codigo) }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using (var memoria = new MemoryStream())
        {
            var resultado = compilacao.Emit(memoria);
            Check(resultado.Success, string.Join(Environment.NewLine, resultado.Diagnostics));
            Assembly.Load(memoria.ToArray()).GetType("Teste").GetMethod("Executar").Invoke(null, null);
        }
        Console.WriteLine("PASS taxa tipada: produto correto, taxa zero, taxa ausente e lista nula; TOs simulados");
    }
}
