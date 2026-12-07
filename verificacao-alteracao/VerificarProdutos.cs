using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Bergs.Ble.Blebtoxn;
using Bergs.Pwx.Pwxoiexn;

public static partial class Program
{
    private static void VerificarCalculoEClonagem()
    {
        var raiz = CSharpSyntaxTree.ParseText(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fontes", "Principal.cs"))).GetRoot();
        string[] nomes = { "MontarProdutosNovaProposta", "ClonarProdutoLimNegoc", "ObterNovoValorCartao", "PrepararIdentificacaoEntrada" };
        var metodos = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>().Where(m => nomes.Contains(m.Identifier.Text)).ToArray();
        Check(metodos.Length == nomes.Length, "Metodos reais de calculo");
        string codigo = "using System; using System.Linq; using System.Collections.Generic; using System.Globalization; using System.Reflection; using Bergs.Ble.Blebtoxn; using Bergs.Pwx.Pwxoiexn; using Bergs.Pwx.Pwxoiexn.Mensagens; public class ProdutosReais { public InfraTeste Infra = new InfraTeste(); " +
            string.Join(Environment.NewLine, metodos.Select(m => m.ToFullString())) +
            " private Retorno<Decimal> ObterTaxaProdutoAtual(TOLimiteNegociado e, TOProdutoLimNegoc p, TOProdCredito m) { return Infra.RetornarSucesso<Decimal>(2m, new OperacaoRealizadaMensagem()); } }";
        var referencias = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(Path.PathSeparator)
            .Select(p => MetadataReference.CreateFromFile(p)).ToList();
        referencias.Add(MetadataReference.CreateFromFile(typeof(Program).Assembly.Location));
        var compilacao = CSharpCompilation.Create("ProdutosReais", new[] { CSharpSyntaxTree.ParseText(codigo) }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using (var stream = new MemoryStream())
        {
            var resultado = compilacao.Emit(stream);
            Check(resultado.Success, string.Join(Environment.NewLine, resultado.Diagnostics.Select(d => d.ToString())));
            Type tipo = Assembly.Load(stream.ToArray()).GetType("ProdutosReais");
            object instancia = Activator.CreateInstance(tipo);
            var identificar = tipo.GetMethod("PrepararIdentificacaoEntrada", BindingFlags.NonPublic | BindingFlags.Instance);
            var identificacao = new TOLimiteNegociado { CodCliente = "00012345678901" };
            var retIdentificacao = (Retorno<int>)identificar.Invoke(instancia, new object[] { identificacao });
            Check(retIdentificacao.OK, "CPF valido aceito");
            Check(identificacao.NumCliente.LerConteudoOuPadrao() == 123456789 && identificacao.NcCliente.LerConteudoOuPadrao() == 1, "CPF lido diretamente do campo tipado");
            var semCpf = Entrada();
            Check(((Retorno<int>)identificar.Invoke(instancia, new object[] { semCpf })).OK, "Entrada legada aceita");
            Check(semCpf.NumCliente.LerConteudoOuPadrao() == 1234 && semCpf.NcCliente.LerConteudoOuPadrao() == 5, "Entrada legada sem CPF preservada");
            var retCpfInvalido = (Retorno<int>)identificar.Invoke(
                instancia,
                new object[] { new TOLimiteNegociado { CodCliente = "abc" } });
            Check(!retCpfInvalido.OK, "CPF invalido rejeitado por retorno");
            var montar = tipo.GetMethod("MontarProdutosNovaProposta", BindingFlags.NonPublic | BindingFlags.Instance);
            var entrada = Entrada(); entrada.LimGlobalNegoc = 5000m;
            var proposta = Anterior(); proposta.LimiteContratado = 800m;
            var cartao = Produto(3, "C"); cartao.VlrNegociado = 2000m; cartao.VlrContratado = 1900m;
            cartao.CartoesCredito = new List<TOBssLimiteCartao> { new TOBssLimiteCartao() };
            cartao.PercUtilizDistr = 0m;
            cartao.DescrEncerramento = (string)null;
            cartao.VlrUtilizado = 100m; cartao.DthrNegociacaoLg = Antiga; cartao.LimiteContratado = 700m;
            var cheque = Produto(1, "C"); cheque.VlrNegociado = 400m; cheque.VlrUtilizado = 200m;
            var inativo = Produto(31, "E"); inativo.VlrNegociado = 300m;
            var produtos = new List<TOProdutoLimNegoc> { cartao, cheque, inativo };
            var mix = new TOProdCredito { PercAmortizacao = 3m };
            var retNovos = (Retorno<List<TOProdutoLimNegoc>>)montar.Invoke(
                instancia,
                new object[] { entrada, proposta, produtos, mix, Nova });
            Check(retNovos.OK, "Montagem dos produtos retornou sucesso");
            var novos = retNovos.Dados;
            Check(novos.Count == 3 && !ReferenceEquals(novos[0], cartao), "Clones independentes");
            Check(ReferenceEquals(novos[0].CartoesCredito.LerConteudoOuPadrao(), cartao.CartoesCredito.LerConteudoOuPadrao()), "Preservar referencia da lista como na copia original");
            Check(novos[0].PercUtilizDistr.FoiSetado && novos[0].PercUtilizDistr.LerConteudoOuPadrao() == 0m &&
                novos[0].DescrEncerramento.FoiSetado && novos[0].DescrEncerramento.LerConteudoOuPadrao() == null &&
                !novos[0].PrazoNegoc.FoiSetado, "Preservar zero informado, nulo informado e campo nao informado");
            var clonar = tipo.GetMethod("ClonarProdutoLimNegoc", BindingFlags.NonPublic | BindingFlags.Instance);
            var vazio = (TOProdutoLimNegoc)clonar.Invoke(instancia, new object[] { null });
            Check(vazio != null && !vazio.NumCliente.FoiSetado, "Origem nula gera novo produto vazio");
            Check(novos[0].VlrNegociado.LerConteudoOuPadrao() == 5000m && novos[0].VlrContratado.LerConteudoOuPadrao() == 1900m, "Alterar somente valor negociado solicitado");
            Check(novos[0].LimiteContratado.LerConteudoOuPadrao() == 800m && novos[0].LimiteProdCred.LerConteudoOuPadrao() == 5m, "Limite da proposta e amortizacao do Mix");
            Check(novos[0].IndValidaSaldo.LerConteudoOuPadrao() == SimNao.Nao, "Valida saldo com enum SimNao.Nao");
            Check(novos[1].VlrNegociado.LerConteudoOuPadrao() == 400m && novos[1].LimiteProdCred.LerConteudoOuPadrao() == 10m, "Demais valores preservados");
            Check(novos[0].SitProduto.LerConteudoOuPadrao() == "P" && novos[2].SitProduto.LerConteudoOuPadrao() == "N", "Situacoes da nova proposta");
            Check(novos.All(p => p.DthrNegociacaoLg.LerConteudoOuPadrao() == Nova && p.TipoPessoa.LerConteudoOuPadrao() == "F"), "Chaves novas e codigo F");
            Check(cartao.VlrNegociado.LerConteudoOuPadrao() == 2000m && cartao.DthrNegociacaoLg.LerConteudoOuPadrao() == Antiga && cartao.SitProduto.LerConteudoOuPadrao() == "C", "Proposta anterior preservada ate encerramento");
            var novoValor = tipo.GetMethod("ObterNovoValorCartao", BindingFlags.NonPublic | BindingFlags.Instance);
            var legado = Entrada(); legado.LimGlobalNegoc = 123m;
            Check((decimal)novoValor.Invoke(instancia, new object[] { legado }) == 123m, "Compatibilidade TO legado");
        }
        Console.WriteLine("PASS calculo e clonagem reais: valor do cartao, amortizacao Mix, proposta anterior preservada");
    }
}
