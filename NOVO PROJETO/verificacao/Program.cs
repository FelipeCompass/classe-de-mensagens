using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

var raiz = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../.."));
var arquivos = Directory.GetFiles(raiz, "*.cs", SearchOption.AllDirectories)
    .Where(p => !p.StartsWith(Path.Combine(raiz, "verificacao") + Path.DirectorySeparatorChar))
    .ToArray();
if (arquivos.Length != 7) throw new Exception("Esperados sete fontes de producao.");
var erros = arquivos.SelectMany(p => CSharpSyntaxTree.ParseText(
    File.ReadAllText(p), new CSharpParseOptions(LanguageVersion.CSharp7_3), p)
    .GetDiagnostics()).Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
foreach (var erro in erros) Console.WriteLine(erro);
Console.WriteLine($"{arquivos.Length} arquivos: {erros.Length} erros de sintaxe. Nao valida DLLs PWX/BLE.");
if (erros.Length != 0) return 1;
// Verifica as duas regras reportadas pela analise da Q, sem depender do plugin corporativo.
var caminhoQ = Path.Combine(raiz, "Bleqmmxn_MensagemMassificada/pgm/Bleqmmxn_MensagemMassif.cs");
var arvoreQ = CSharpSyntaxTree.ParseText(File.ReadAllText(caminhoQ)).GetRoot();
var caminhoS = Path.Combine(raiz, "Blesmmxn_MensagemMassificada/pgm/Blesmmxn_MensagemMassificada.cs");
var arvoreS = CSharpSyntaxTree.ParseText(File.ReadAllText(caminhoS)).GetRoot();
if (System.Text.RegularExpressions.Regex.IsMatch(File.ReadAllText(caminhoS), @"(?:\r?\n)(?:[ \t]*\r?\n){2,}"))
    throw new Exception("S: mais de uma linha em branco entre blocos");
var nosW = Directory.GetFiles(Path.Combine(raiz, "Blewmmxn_MensagemMassificada/pgm"), "*.cs")
    .SelectMany(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), path: p).GetRoot().DescendantNodes());
foreach (var no in arvoreQ.DescendantNodes().Concat(arvoreS.DescendantNodes()).Concat(nosW)) {
    Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax corpo = no switch {
        Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax n => n.Statement,
        Microsoft.CodeAnalysis.CSharp.Syntax.ElseClauseSyntax n => n.Statement,
        Microsoft.CodeAnalysis.CSharp.Syntax.ForEachStatementSyntax n => n.Statement,
        Microsoft.CodeAnalysis.CSharp.Syntax.ForStatementSyntax n => n.Statement,
        Microsoft.CodeAnalysis.CSharp.Syntax.WhileStatementSyntax n => n.Statement,
        _ => null
    };
    if (corpo != null && corpo is not Microsoft.CodeAnalysis.CSharp.Syntax.BlockSyntax)
        throw new Exception("Bloco sem chaves: " + no.GetLocation().GetLineSpan());
    if (no is Microsoft.CodeAnalysis.CSharp.Syntax.ThrowStatementSyntax || no is Microsoft.CodeAnalysis.CSharp.Syntax.ThrowExpressionSyntax)
        throw new Exception("Q/S: throw explicito encontrado");
}
foreach (var chamada in nosW.OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()) {
    if (chamada.Expression is Microsoft.CodeAnalysis.CSharp.Syntax.MemberAccessExpressionSyntax acesso &&
        (acesso.Name.Identifier.Text == "RetornarSucesso" || acesso.Name.Identifier.Text == "RetornarFalha"))
        throw new Exception("W nao deve fabricar retornos tipados: " + chamada.GetLocation().GetLineSpan());
}
var parametroQ = arvoreQ.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax>()
    .Single(n => n.Identifier.Text == "CriarParametro");
var mapeadosQ = parametroQ.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.CaseSwitchLabelSyntax>()
    .Select(n => ((Microsoft.CodeAnalysis.CSharp.Syntax.LiteralExpressionSyntax)n.Value).Token.ValueText).ToHashSet();
var toArvore = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(raiz, "Blebtoxn/pgm/Blebtoxn_TOMensagemMassif.cs"))).GetRoot();
foreach (var atributo in toArvore.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.AttributeSyntax>().Where(a => a.Name.ToString() == "CampoTabela")) {
    var campo = ((Microsoft.CodeAnalysis.CSharp.Syntax.LiteralExpressionSyntax)atributo.ArgumentList.Arguments[0].Expression).Token.ValueText;
    if (!mapeadosQ.Contains(campo)) throw new Exception("Parametro sem mapeamento na Q: " + campo);
}
Console.WriteLine("OK: Q e S sem throw explicito e com chaves; todos os campos do TO mapeados na Q.");
var fontes = new[] {
    Path.Combine(raiz, "Blebtoxn/pgm/Blebtoxn_TOMensagemMassif.cs"),
    Path.Combine(raiz, "Blesmmxn_MensagemMassificada/pgm/Blesmmxn_MensagemMassificada.cs"),
    Path.Combine(raiz, "Blewmmxn_MensagemMassificada/pgm/Blewmmxn_EntradaMensagemMassif.cs"),
    Path.Combine(AppContext.BaseDirectory, "Cenarios.cs.txt")
};
var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator)
    .Select(p => MetadataReference.CreateFromFile(p));
var compilacao = CSharpCompilation.Create("VerificacaoRegra", fontes.Select(p =>
    CSharpSyntaxTree.ParseText(File.ReadAllText(p), new CSharpParseOptions(LanguageVersion.CSharp7_3), p)),
    referencias, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
using var memoria = new MemoryStream();
var resultado = compilacao.Emit(memoria);
if (!resultado.Success) {
    foreach (var erro in resultado.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)) Console.WriteLine(erro);
    return 1;
}
var assembly = System.Reflection.Assembly.Load(memoria.ToArray());
assembly.GetType("Cenarios").GetMethod("Executar").Invoke(null, null);
return 0;
