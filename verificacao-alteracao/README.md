# Verificação local da alteração de limite

Executar na raiz:

```powershell
dotnet run --project verificacao-alteracao/Verificacao.csproj --configfile verificacao-alteracao/NuGet.Config
```

Requer SDK .NET 8 instalado. Usa Roslyn que acompanha o SDK; não baixa pacotes NuGet. O projeto compila o fonte real de ativação e extrai métodos reais do fonte principal para testar clonagem, cálculo e conversões. As RNs, TOs, a infraestrutura PWX e o BSS são substituídos por simulações mínimas neste projeto.

Não usar os tipos simulados em produção. Um resultado positivo não substitui compilação com as DLLs do banco, testes de banco ou verificação da transação distribuída. O item 15 não faz parte desta entrega.
