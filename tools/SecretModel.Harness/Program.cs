// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29, from the design approved by
// Edwin West on 2026-11-29 (Task 10). AI-generated.
//
// The PowerShell harness's .NET tool (README §11.1). Invoke-Harness.ps1 runs it; it can also be run alone:
//
//   journal --out <folder> [--cards 20] [--seed 1] [--history 300]
//     writes the synthetic journal and prints its full path. The folder must be outside any git repository.
//
//   score --url <https://host:port> --client-pfx <file> --server-thumbprint <SHA-256 hex> [--cards 20] [--seed 1] [--history 300]
//     sends the purchases to score and prints the counts (docs/formats/harness-counts-v1.md). The
//     .pfx password comes from SECRETMODEL_CERT_PASSWORD.
//
//   negative --url <https://host:port> --client-pfx <file> --other-client-pfx <file> --server-thumbprint <SHA-256 hex> [--cards 20] [--seed 1] [--history 300]
//     sends the six requests of the negative suite and prints what came back
//     (docs/formats/harness-negative-v1.md). Added 2026-11-30 (Task 11). Both .pfx files use the
//     password in SECRETMODEL_CERT_PASSWORD.

using SecretModel.Harness;

return HarnessCommand.Run(args, Console.Out, Console.Error);
