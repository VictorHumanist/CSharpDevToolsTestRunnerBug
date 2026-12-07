# C# Dev Tools 1.17.7: non-literal InlineData reproduction

Standalone .NET 10 / Microsoft.Testing.Platform solution with **40 passing test cases**. The only direct package dependency is xunit.v3 4.0.3, which brings Microsoft.Testing.Platform 2.5.2 transitively.

**TestRunnerTests.cs** retains the previous 24 cases as controls. **NonLiteralArgumentTests.cs** adds 16 cases using generic enums, constants, classes, and arrays defined in this reproduction.

## Reproduce in VS Code

1. Install the .NET 10 SDK and C# Dev Tools (jakubkozera.csharp-dev-tools) **1.17.7**.
2. Open this folder as a separate VS Code workspace and select CSharpDevToolsTestRunnerBug.sln if prompted.
3. Run **dotnet test** from this folder to restore and build. All **40** cases pass.
4. Refresh Test Explorer. Choose **Run C# Tests** in standard mode with **Project > Namespace > Class** grouping. MTP is enabled by global.json and UseMicrosoftTestingPlatformRunner in the project.
5. Run all tests. The 24 original control cases receive results. The 16 original rows under **NonLiteralArgumentTests** remain unmarked; the extension adds 16 green runtime-generated rows instead.
6. Run any original NonLiteralArgumentTests row individually. Choose a label containing source expressions such as OperationKind.Create, ExampleResponseCodes.Ok, typeof(ExampleEntity), or new[] { 1, 2 }. It reports:

~~~text
Could not uniquely identify this test case in the runner results. Run the entire theory for details.
~~~

Generated runtime rows have evaluated labels such as operation: Create or statusCode: 200. Selecting one of those does not exercise the failing source-expression path.

## Cases

Every original row in these five theories reproduces the error:

| Method | Cases | Source representation | Runtime representation |
| --- | --- | --- | --- |
| EnumArguments_Passes | 3 | OperationKind.Create / Move / Delete | Create / Move / Delete |
| ConstArguments_Passes | 2 | ExampleResponseCodes.Ok / Unavailable | 200 / 503 |
| EnumAndConstArguments_Passes | 4 | ResultStatus.Success, ExampleResponseCodes.Ok, etc. | Success, 200, etc. |
| TypeArguments_Passes | 2 | typeof(ExampleEntity), typeof(OtherExampleEntity) | typeof with fully qualified class names |
| ArrayArguments_Passes | 5 | new int[] { } and new[] { 1, 2 }, alongside int/bool arguments | [] and [1, 2] |
| New cases | 16 | Original rows remain unmatched | Passing runtime rows are added |
| Previous controls | 24 | Strings, raw/verbatim literals, whitespace, URLs, and JSON | All source rows match in 1.17.7 |

The test assertions are simple and passing. OperationKind, ResultStatus, ExampleResponseCodes, ExampleEntity, and OtherExampleEntity are all declared in NonLiteralArgumentTests.cs.

## Terminal verification

Run from this folder:

~~~powershell
dotnet test
~~~

Expected: **total 40, succeeded 40, failed 0, skipped 0**.

To capture the same structured results used by the extension:

~~~powershell
dotnet test --output Detailed --pre-enumerate-theories off --print-max-string-length 0 --report-xunit-ctrf --report-xunit-ctrf-filename v1177-repro-results.json --results-directory TestResults
~~~

The report contains **40 passing results with 40 distinct runtime IDs**. The errors shown by individual source-row selection originate in the extension's matching logic.

## Verification scope and expected fix

Actual CLI execution and replay of the installed 1.17.7 discovery, CTRF parser, and controller methods were checked. The replay produced 24 matched original rows, 16 unmatched original rows, and 16 green fallback runtime rows. Each of the 16 original rows also emitted the exact error above through the individual-run handler. The VS Code UI itself was not automated.

The matcher compares unresolved C# source expression text with formatted runtime values. Reliable matching needs semantic argument resolution or a discovery-to-runtime case identity association. Correct behavior is 40 original source rows receiving their actual passing results, with each original row also passing when run individually.
## Duplicated entries after Run All

The affected class displays two representations of each of its 16 cases: the original source-expression row remains unreported, and an additional runtime-value row is green. For example, EnumArguments_Passes(OperationKind.Create) and EnumArguments_Passes(operation: Create) describe the same execution.

Thus the class has 32 visible case rows while its description says 16 tests. The whole solution has 56 case entries for 40 actual tests. The 40/40 counter reflects passing executions; the original hollow rows have no attached result. The native runner skips zero tests.
