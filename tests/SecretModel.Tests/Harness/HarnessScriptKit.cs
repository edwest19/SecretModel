// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-29. AI-generated.
//
// Helpers for the tests of Invoke-Harness.ps1 (README §11.1): the PowerShell versions to run it
// with (Windows PowerShell 5.1 and PowerShell 7 on Windows, PowerShell 7 elsewhere, so nothing is
// skipped), a runner that starts the script as its own process with every wait bounded, a stand-in
// server that calls every purchase LEGIT, and a stand-in for the server's ingestion that moves
// journal files to archive/ or quarantine/; and, added 2026-11-30, a stand-in that repeats each request
// back (SM-PS-004). All synthetic.

using System.Diagnostics;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using Microsoft.Extensions.Logging;
using SecretModel.Harness;
using SecretModel.Tests.Hosting;

namespace SecretModel.Tests.Harness;

internal static class HarnessScript
{
    /// <summary>Windows PowerShell 5.1 and PowerShell 7 on Windows; PowerShell 7 elsewhere.</summary>
    public static IReadOnlyList<string> Shells => OperatingSystem.IsWindows() ? ["powershell.exe", "pwsh"] : ["pwsh"];

    public static string ScriptPath => Path.Combine(RepositoryRoot(), "tools", "SecretModel.Harness", "Invoke-Harness.ps1");

    /// <summary>The harness tool, as the test project's build copied it.</summary>
    public static string ToolDll => Path.Combine(AppContext.BaseDirectory, "SecretModel.Harness.dll");

    /// <summary>Runs the script with <paramref name="shell"/>; the password is set only in the script's own environment.</summary>
    public static async Task<(int Code, string Output, string Error)> RunAsync(string shell, IEnumerable<string> arguments, string? password)
    {
        var start = new ProcessStartInfo(shell)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string a in (string[])["-NoProfile", "-NonInteractive", "-File", ScriptPath, .. arguments])
        {
            start.ArgumentList.Add(a);
        }

        // Windows PowerShell starts as a fresh window does. Started here it would inherit the module
        // path of whatever PowerShell 7 ran the tests (CI's steps do), and then can't load its own
        // modules: measured on CI, 2026-11-29, as "CommandNotFoundException: Get-FileHash". PowerShell
        // 7 removes its paths itself when it starts Windows PowerShell directly (about_PSModulePath).
        if (shell == "powershell.exe")
        {
            start.Environment.Remove("PSModulePath");
        }

        start.Environment.Remove("SECRETMODEL_CERT_PASSWORD");
        if (password is not null)
        {
            start.Environment["SECRETMODEL_CERT_PASSWORD"] = password;
        }

        using Process process = Process.Start(start) ?? throw new InvalidOperationException(shell + " didn't start.");
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        Task<string> error = process.StandardError.ReadToEndAsync();
        using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(3));
        try
        {
            await process.WaitForExitAsync(limit.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw new AssertFailedException(shell + ": the harness didn't finish within 3 minutes.");
        }

        return (process.ExitCode, await output, await error);
    }

    private static string RepositoryRoot()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SecretModel.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("SecretModel.slnx was not found above the test output folder.");
    }
}

/// <summary>
/// A stand-in server over TLS with the test server certificate. It answers every purchase with the
/// same verdict in the locked format, with no anomaly factors, or with 500 when the verdict is null.
/// </summary>
internal sealed class StandInServer : IAsyncDisposable
{
    private readonly WebApplication app;

    private StandInServer(WebApplication app)
    {
        this.app = app;
        Url = new Uri(app.Urls.First());
    }

    public Uri Url { get; }

    public static async Task<StandInServer> StartAsync(string? verdict)
    {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        X509Certificate2 certificate = X509CertificateLoader.LoadPkcs12(TestPki.Server.Export(X509ContentType.Pkcs12, TestPki.Password), TestPki.Password);
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, l => l.UseHttps(new HttpsConnectionAdapterOptions
        {
            ServerCertificate = certificate,
            ClientCertificateMode = Microsoft.AspNetCore.Server.Kestrel.Https.ClientCertificateMode.RequireCertificate,
            ClientCertificateValidation = (_, _, _) => true,
        })));
        WebApplication app = builder.Build();
        app.MapPost("/v1/score", async (HttpContext context) =>
        {
            if (verdict is null)
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                return;
            }

            using JsonDocument request = await JsonDocument.ParseAsync(context.Request.Body);
            string token = request.RootElement.GetProperty("transaction_token").GetString()!;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(
                "{\"transaction_token\":\"" + token + "\",\"fraud_score\":0,\"verdict\":\"" + verdict + "\",\"confidence\":1,\"anomaly_factors\":[]," +
                "\"window_log_likelihood\":-1,\"baseline_tail\":0.5,\"expected_range\":[-2,-1],\"viterbi_path\":[0]}");
        });
        await app.StartAsync();
        return new StandInServer(app);
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }
}

/// <summary>
/// A stand-in that accepts any certificate, or none, and answers every scoring request with 400,
/// repeating the request: in the body, or, when the card token starts with tok_, in a header.
/// Added 2026-11-30 (Task 11, SM-PS-004).
/// </summary>
internal sealed class EchoServer : IAsyncDisposable
{
    private readonly WebApplication app;

    private EchoServer(WebApplication app)
    {
        this.app = app;
        Url = new Uri(app.Urls.First());
    }

    public Uri Url { get; }

    public static async Task<EchoServer> StartAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        X509Certificate2 certificate = X509CertificateLoader.LoadPkcs12(TestPki.Server.Export(X509ContentType.Pkcs12, TestPki.Password), TestPki.Password);
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0, l => l.UseHttps(new HttpsConnectionAdapterOptions
        {
            ServerCertificate = certificate,
            ClientCertificateMode = Microsoft.AspNetCore.Server.Kestrel.Https.ClientCertificateMode.AllowCertificate,
            ClientCertificateValidation = (_, _, _) => true,
        })));
        WebApplication app = builder.Build();
        app.MapPost("/v1/score", async (HttpContext context) =>
        {
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8);
            string body = await reader.ReadToEndAsync();
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            if (body.Contains("\"tok_" + HarnessNegative.TestCardDigits + "\"", StringComparison.Ordinal))
            {
                context.Response.Headers["X-Request"] = body;
                return;
            }

            await context.Response.WriteAsync(body);
        });
        await app.StartAsync();
        return new EchoServer(app);
    }

    public async ValueTask DisposeAsync()
    {
        await app.StopAsync();
        await app.DisposeAsync();
    }
}

/// <summary>
/// Stands in for the server's ingestion: moves every journal file in the client folder to archive/ or
/// quarantine/, as the server names them, or deletes it when <c>to</c> is null.
/// </summary>
internal sealed class JournalMover : IAsyncDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly Task loop;

    public JournalMover(string clientFolder, string? to)
    {
        loop = Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                foreach (string file in Directory.GetFiles(clientFolder, "*.jsonl"))
                {
                    if (to is null)
                    {
                        File.Delete(file);
                        continue;
                    }

                    string target = Path.Combine(clientFolder, to);
                    Directory.CreateDirectory(target);
                    string stem = Path.GetFileNameWithoutExtension(file);
                    string name = Path.GetFileName(file);
                    for (int n = 1; File.Exists(Path.Combine(target, name)); n++)
                    {
                        name = $"{stem}.{n}.jsonl";
                    }

                    File.Move(file, Path.Combine(target, name));
                }

                try
                {
                    await Task.Delay(100, stop.Token);
                }
                catch (OperationCanceledException)
                {
                }
            }
        });
    }

    public async ValueTask DisposeAsync()
    {
        await stop.CancelAsync();
        await loop.WaitAsync(TimeSpan.FromSeconds(10));
        stop.Dispose();
    }
}
