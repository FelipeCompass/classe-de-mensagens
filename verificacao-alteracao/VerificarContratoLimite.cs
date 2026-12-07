using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static partial class Program
{
    private static void VerificarContratoLimiteNegociado()
    {
        VerificarCoberturaClone("TOLimiteNegociado", "ClonarLimiteNegociado", 90);
        VerificarCoberturaClone("TOProdutoLimNegoc", "ClonarProdutoLimNegoc", 39);
        VerificarCoberturaClone("TOLimiteCalculado", "ClonarLimiteCalculado", 21);
        VerificarCoberturaClone("TODivisaoLimNegoc", "ClonarDivisaoLimNegoc", 14);
    }

    private static void VerificarCoberturaClone(string nomeTo, string metodo, int quantidade)
    {
        // O contrato e um recorte das declaracoes enviadas pelo usuario.
        // Confere cobertura para evitar perder campos na copia explicita.
        var contrato = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            nomeTo + "Contrato.cs.txt"))).GetRoot();
        var propriedades = contrato.DescendantNodes().OfType<PropertyDeclarationSyntax>()
            .Where(p => p.Modifiers.Any(SyntaxKind.PublicKeyword) && p.AccessorList != null &&
                p.AccessorList.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) &&
                p.AccessorList.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration)))
            .Select(p => p.Identifier.Text).OrderBy(n => n).ToArray();
        Check(propriedades.Length == quantidade, "Contrato completo: " + nomeTo);
        var fonte = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fontes", "Principal.cs"))).GetRoot();
        var clone = fonte.DescendantNodes().OfType<MethodDeclarationSyntax>()
            .Single(m => m.Identifier.Text == metodo);
        var copias = clone.DescendantNodes().OfType<AssignmentExpressionSyntax>().ToArray();
        var destinos = copias.Select(a => ((MemberAccessExpressionSyntax)a.Left).Name.Identifier.Text)
            .OrderBy(n => n).ToArray();
        Check(propriedades.SequenceEqual(destinos), "Clonagem deve copiar todos os campos do contrato, sem extras ou duplicatas");
        foreach (var copia in copias)
        {
            var destino = (MemberAccessExpressionSyntax)copia.Left;
            Check(destino.Expression.ToString() == "destino" &&
                copia.Right.ToString() == "origem." + destino.Name.Identifier.Text,
                "Preservar o wrapper e copiar o campo correspondente: " + destino.Name);
        }
        Check(!clone.DescendantNodes().OfType<InvocationExpressionSyntax>().Any(),
            "Clonagem nao deve converter valores nem invocar reflection");
        if (nomeTo == "TOLimiteNegociado")
        {
            Check(!propriedades.Contains("VlrNegociado"), "Contrato recebido usa LimGlobalNegoc");
        }
        Console.WriteLine("PASS contrato " + nomeTo + ": cobertura das " + quantidade + " propriedades na clonagem direta");
    }
}
