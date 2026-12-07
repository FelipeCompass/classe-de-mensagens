using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static partial class Program
{
    private static void VerificarChamadasBya()
    {
        var raiz = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fontes", "Principal.cs"))).GetRoot();
        var nomes = new[] { "IncluirDadosProdutosBya", "ProdutoDeveSerEnviadoParaBya" };
        var metodos = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>()
            .Where(m => nomes.Contains(m.Identifier.Text)).ToArray();
        Check(metodos.Length == 2, "Metodos BYA reais encontrados");
        string codigo = @"
using System;
using System.Collections.Generic;
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;
using Bergs.Pwx.Pwxoiexn.Mensagens;
public class TOClienteProcBya { }
public class TOClienteProdBya { }
public class TOClienteCampoBya { }
public class Comunicacao {
    public int Produtos, Campos;
    public Retorno<long> Produto = new Retorno<long>();
    public Retorno<string> Campo = new Retorno<string>();
    public Retorno<long> ByaClienteProdutoIncluir(TOClienteProdBya to) { Produtos++; return Produto; }
    public Retorno<string> ByaClienteCampoIncluir(TOClienteCampoBya to) { Campos++; return Campo; }
}
public class TradutorBya {
    public bool FalharProduto, FalharCampos;
    public Retorno<TOClienteProdBya> ConverterTOProdutoLimNegocParaTOClienteProdBya(TOLimiteNegociado e, TOClienteProcBya p, TOProdutoLimNegoc t, short s) { return new Retorno<TOClienteProdBya> { OK = !FalharProduto, Dados = new TOClienteProdBya() }; }
    public Retorno<List<TOClienteCampoBya>> ConverterTOProdutoLimNegocParaListaTOClienteCampoBya(TOLimiteNegociado e, TOProdutoLimNegoc t) { return new Retorno<List<TOClienteCampoBya>> { OK = !FalharCampos, Dados = new List<TOClienteCampoBya> { new TOClienteCampoBya() } }; }
}
public class ByaReal {
    public InfraTeste Infra = new InfraTeste();
" + string.Join(Environment.NewLine, metodos.Select(m => m.ToFullString().Replace("Bergs.Ble.Blesexxn.Comunicacao", "Comunicacao"))) + @"
    public static void Testar() {
        var s = new ByaReal();
        var produtos = new List<TOProdutoLimNegoc> { new TOProdutoLimNegoc { CodProdCred = 3 } };
        var c = new Comunicacao();
        var t = new TradutorBya();
        var e = new TOLimiteNegociado();
        var p = new TOClienteProcBya();
        var r = s.IncluirDadosProdutosBya(e, produtos, p, c, t);
        Exigir(r.OK && r.Dados == 1 && c.Produtos == 1 && c.Campos == 1);
        var erro = new Mensagem { ParaOperador = ""erro produto"" };
        c = new Comunicacao { Produto = new Retorno<long> { OK = false, Mensagem = erro } };
        r = s.IncluirDadosProdutosBya(e, produtos, p, c, t);
        Exigir(!r.OK && ReferenceEquals(r.Mensagem, erro) && c.Campos == 0);
        c = new Comunicacao { Produto = null };
        Exigir(!s.IncluirDadosProdutosBya(e, produtos, p, c, t).OK && c.Campos == 0);
        c = new Comunicacao { Campo = new Retorno<string> { OK = false, Mensagem = erro } };
        r = s.IncluirDadosProdutosBya(e, produtos, p, c, t);
        Exigir(!r.OK && ReferenceEquals(r.Mensagem, erro));
        c = new Comunicacao { Campo = null };
        Exigir(!s.IncluirDadosProdutosBya(e, produtos, p, c, t).OK);
        c = new Comunicacao { Campo = new Retorno<string> { OK = false, Mensagem = null } };
        r = s.IncluirDadosProdutosBya(e, produtos, p, c, t);
        Exigir(!r.OK && r.Mensagem != null);
        c = new Comunicacao(); t.FalharProduto = true;
        Exigir(!s.IncluirDadosProdutosBya(e, produtos, p, c, t).OK && c.Produtos == 0 && c.Campos == 0);
        t.FalharProduto = false; t.FalharCampos = true;
        Exigir(!s.IncluirDadosProdutosBya(e, produtos, p, c, t).OK && c.Campos == 0);
    }
    private static void Exigir(bool ok) { if (!ok) throw new Exception(""Falha no fluxo BYA direto""); }
}";
        var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator)
            .Select(p => MetadataReference.CreateFromFile(p)).ToList();
        referencias.Add(MetadataReference.CreateFromFile(typeof(Program).Assembly.Location));
        var compilacao = CSharpCompilation.Create("ByaReal", new[] { CSharpSyntaxTree.ParseText(codigo) }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using (var stream = new MemoryStream())
        {
            var resultado = compilacao.Emit(stream);
            Check(resultado.Success, string.Join(Environment.NewLine, resultado.Diagnostics));
            Assembly.Load(stream.ToArray()).GetType("ByaReal").GetMethod("Testar").Invoke(null, null);
        }
        Console.WriteLine("PASS BYA direto: retornos genericos distintos, sucesso, falhas e retornos nulos");
    }
}
