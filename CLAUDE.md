# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repository is

A working copy (not a buildable solution) of C# sources from the **BLE** system (credit limits: proposals, negotiated limits, Mix PF card limits), built on the corporate **PWX** framework (`Bergs.Pwx.Pwxoiexn`), .NET Framework 4.8, DB2. Projects were copied from SVN (`.svn` folders, `$URL`/`$Revision` headers) into git for task work. Documentation, specs and task notes are in Portuguese; code identifiers are Portuguese too.

**The `.csproj` files don't build as-is here.** They reference corporate DLLs through HintPaths under `C:\soft\pwx\bin` and `..\..\soft\Ble\bin`, and run the `pwxoaoxn.exe` pre/post-build events. The real build, the DB2 access and the NUnit runs happen in the user's Visual Studio environment (`C:\Desenvhome\BLE\branches\<CRE...>\...`). The user copies files from this repo into that environment and commits them to SVN. Don't change csproj files, GUIDs, HintPaths or AssemblyInfo unless asked; the user maintains working versions of these. `TreatWarningsAsErrors` and `CheckForOverflowUnderflow` are on, so every public member needs an XML doc comment (`/// <summary>`, `<param>`, `<returns>`).

A copy of the corporate DLLs is in `C:\Users\felipe.alves\Documents\GitHub\dlls-banri`: BLE DLLs sit in hashed subfolders (search by name, e.g. `Blessexn.dll`), and PWX DLLs are in `dlls-banri\pwx`. Use them to check real signatures, or to compile against, instead of guessing APIs. If a type or method isn't there, ask the user for it (they can paste source or decompiled code). Don't invent it.

`git` is not on PATH in this shell.

## Local verification (the only things runnable here)

Both harnesses are .NET 8 programs that use Roslyn to compile real sources against **simulated** PWX/RN/TO stubs. A pass is not a substitute for compiling against the corporate DLLs or for DB2 testing.

```powershell
# Card limit change (AlteracaoDeLimitesCartaoMixPF / TradutorBya)
dotnet run --project verificacao-alteracao/Verificacao.csproj --configfile verificacao-alteracao/NuGet.Config

# Mensagem Massificada (Q/S/TO/W sources in "NOVO PROJETO")
dotnet run --project "NOVO PROJETO/verificacao/Verificar.csproj"
node "NOVO PROJETO/verificacao/verificar-telas.cjs"
```

NUnit tests in `bleu01xn_tests` (`AbstractTester<TRN>`, `MMAssert`, `TOPhaServidorBuild("BLE","MENSAGENS")`) only run in the corporate build server against a real database. Several have `TODO`s for real customer data.

## Naming and layering conventions

Module names follow `<sys><layer><2-letter id>xn`, for example `Bleslnxn` = BLE, layer **s**, id `ln` (LimiteNegociado). Namespace: `Bergs.Ble.<Module>`. Files: `<Module>_<Class>.cs` under `pgm/`. Web service `.asmx` files sit under `link/`.

- **`bto` (Blebtoxn)**: Transfer Objects (`TO*`) shared by every layer. Fields are `CampoObrigatorio<T>`/`CampoOpcional<T>` (`FoiSetado`, `LerConteudoOuPadrao()`). Keep a single definition per TO.
- **`q` (Bleq\*)**: data access, SQL against DB2 tables `BLE.*`. Only the S layer calls it, inside an `EscopoTransacional`.
- **`s` (Bles\*)**: business rules. Classes inherit `AplicacaoRegraNegocio`, return `Retorno<T>` through `this.Infra.RetornarSucesso/RetornarFalha/TratarExcecao`, and instantiate other RNs with `this.Infra.InstanciarRN<T>()`. Public methods are `virtual`.
- **`w` (Blew\*)**: web/screen layer (ASMX, XHTML and JS for the MM4 front end).
- **`u` (Bleu01xn)**: NUnit tests.

Build order is TO → Q → S → W.

## Main components

- `blessexn_ServicosExternos`: external-facing services (`ServicosExternosWebService.asmx`, mnemonic LESE) that take and return XML strings (`<xml><status .../><dados>...</dados></xml>`, ISO-8859-1). This is where the main features live:
  - `EncerramentoDeLimitesCartaoMixPF`: closes card limits (code 108, no BSS call), then closes the whole concession if no active limits remain. Returns message 691 when there is no active proposal.
  - `AlteracaoDeLimitesCartaoMixPF` plus `pgm/Ativacao/` (a separate partial/variant also compiled) and `TradutorBya` (BYA translator).
  - `ConsultaLimiteContratadoConsolidado` and `TermoUnico` (Termo Único for BCG).
- `blesmsxn_mensagens`: message catalog. `MensagensBLE` (and siblings `MensagensBBL`, `MensagensCA`) inherit `Pwx...Mensagens.Mensagem`, use an `IdsRN` enum plus a `switch` that builds text, and are called as `new MensagensBLE(MensagensBLE.IdsRN.X, args)`. `Mensagem`/`Mensagens` load DB-driven messages from `BLE.MENSAGEM` (see `tarefa.txt` and `README_TAREFAS.md`).
- `bleqsmxn_Mensagem`: Q layer for `BLE.MENSAGEM`.
- `bleslnxn_limitenegociado`, `blesplxn_produtolimnegoc`: negotiated limit and product RNs used by the services above.
- `blesxqxn_servidora`, `blesmpxn`: loose single-file sources from other modules, kept for reference or patching.
- Root `pgm/` plus `bjusrnxn_Mensagens.csproj`: a **reference example** from another system (BJU) showing the DB-driven message pattern. It is not part of BLE.

## Staging folders (not part of any project)

- `NOVO PROJETO/`: deliverable for Mensagem Massificada (CRE2507P, table `BLE.MENSAGEM_MASSIF`). Its `README.md` is the spec: transactional `LOCK TABLE`, code generated by `NVL(MAX)+1`, a single "principal" row, timestamp-based concurrency, and XHTML/JS that must stay ASCII-only (XML entities / `\uXXXX` escapes). `AJUSTE Q/` and `AJUSTE S/` are older isolated versions, superseded by `NOVO PROJETO`. The `.zip` files are snapshots.
- `diagnostico-db2/`: an instrumented copy of `Bleqplxn_ProdutoLimNegoc` for diagnosing SQLSTATE 22001. Its patch goes into the Bleqplxn component, **not** into Blessexn.
- `verificacao-alteracao/`: the local harness for the card limit change (see above).

Root `*.md`/`*.wiki` files are specs, reviews and wiki pages for these features, with example payloads in `xml-exemplo-*.xml`. Read the relevant one before changing a feature (for example `DOCUMENTACAO_SERVICO_ENCERRAMENTO_LIMITES.md`, `WIKI_ALTERACAO_LIMITES_TRADUTOR_BYA.md`).

## Conventions to preserve

- Keep SVN headers (`ATENCAO - NAO ALTERE A DOCUMENTACAO`, `$URL$`, `$Revision$`) at the top of existing files.
- Business failures go out as `Retorno` with a PWX `Mensagem` (`CampoObrigatorioMensagem`, `MensagensBLE`, `OperacaoRealizadaMensagem`), not as exceptions. Wrap method bodies in `try/catch` → `Infra.TratarExcecao<T>(ex)`.
- Don't invent BTR/audit codes, message IDs or table structures. Ask instead (several specs list these as pending external items).

## "Melhores Práticas" (MP) — the infra's code analyzer

Every delivery has to pass the infra team's Melhores Práticas review before approval. Write code that will pass it:

- **No reflection.** No `System.Reflection`, `GetType().GetProperty`, `Activator`, `dynamic`, or generic property copying. Read and write TO fields explicitly, property by property. Removing reflection from `Blessexn` (AlteracaoDeLimitesCartaoMixPF, TradutorBya, ServicosExternosWebService) took a lot of rework, so don't reintroduce it.
- `if` statements and `return`s follow the analyzer's rules. Mirror the style of code that already passed (the current `Blessexn` and `Bleqmmxn`/`Blesmmxn` sources). Always use braces, and validate required fields at the top with early `RetornarFalha(new CampoObrigatorioMensagem("CAMPO"))`.
- Q-layer writes run only through the S layer, inside `EscopoTransacional`.
- Don't leave temporary stubs (for example a method copied in only so the project compiles) in the final delivery.

## Patterns used in the team's deliveries

- **New external services** go in `blessexn_ServicosExternos` as a dedicated class (for example `EncerramentoDeLimitesCartaoMixPF`, `ConsultaLimiteContratadoConsolidado`, `TermoUnico`). They are exposed as a `[WebMethod]` in `Blessexn_ServicosExternosWebService.cs` that takes `String xmlParametros`. Add each new class to `Blessexn.csproj`.
- **Logging:** use the infra log (`RotinasGenericas.GravaLogBle(...)` / `LogsBLE.Entrada/Saida`). Log each input and output value as a separate entry, so a failure can be traced.
- **External calls** go through `Infra.ChamarTransacaoExterna<T>(asmx/metodo, dict)`, `ChamadaExterna.ChamarLista<...>`, or `ChamadaExterna.Mmd<T>(TOServicoMmd, to)`. Log before and after each call.
- **Reusing TOs from other systems** (`Bergs.Bcg.*`, `Blebt0xn`, ...): copy the TO into `Blebtoxn` under BLE's namespace instead of adding a reference to the other system's DLL.
- **Batch servers** (`blesxqxn_servidora`, called by BUX batch): fixed-width char buffers (`AreaControle`, `BufferVersao`, numbered "pedidos"). Monetary values are 15 digits with no separators, zero-padded, with the last 2 digits as decimals (100 → `000000000010000`). The calling program's name is a parameter, not hard-coded.
- **Termo Único (BCG):** the return follows the TOs agreed in the architecture email (`sistema_origem`, `modelo_documento`, `descr_documento`, `lista_parametros_documento` of `tag`/`valor`). Tags are the ones BCG asked for (`BLELIMCONTRCHESP`, ...).
- **Encoding:** keep accents exactly as in the original file. Don't re-encode existing files. In MM4 screens (XHTML is ISO-8859-1), use XML numeric entities in XHTML and `\uXXXX` escapes in JS.

## Tests (`bleu01xn_tests`)

- NUnit, `AbstractTester<TRN>`, XML doc comments on test methods too.
- There are two styles: mock/isolated tests, and `*RealTests` classes that call the real RN against the PHA database without mocks (e.g. `ConsultaLimiteContratadoConsolidadoRealTests`). Real tests need real CPF/agency/account data. The user provides that data; never invent it. When the user asks for one, a real test can write its results to a log file in the user's Documents folder.
- Calling the real RN already handles the PHA login, so a separate PHA setup isn't required.
