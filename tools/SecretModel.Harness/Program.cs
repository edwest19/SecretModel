// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10). AI-generated.
//
// The PowerShell harness's .NET tool (README §11.1). Writes the synthetic journal:
//
//   dotnet run -c Release --project tools/SecretModel.Harness -- journal --out <folder> [--cards 20] [--seed 1] [--history 300]
//
// It prints the journal's full path. The folder must be outside any git repository.

using SecretModel.Harness;

return HarnessCommand.Run(args, Console.Out, Console.Error);
