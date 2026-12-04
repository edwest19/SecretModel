// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D4); both builds and the allowlist of cryptography,
// 2026-12-04, from the design approved by Edwin West the same day (PR F, Verification and Privacy). AI-generated.
//
// SM-OPS-003: the vault secret used for tokenization must never be deployed to the server, under any
// configuration. The only code that takes the secret, ClientTokenizer, lives in the client-only library
// SecretModel.Client, which the server doesn't reference. These tests read what the server is built
// from, in each of the two configurations the .NET SDK defines, Debug and Release: SecretModel.Api is
// built once per configuration into a temporary folder, and the tests read its dependency list
// (SecretModel.Api.deps.json) and the metadata of every assembly SecretModel.Api.dll reaches through its
// references in that build's output. They don't run the server or read source code. A configuration
// someone defines under another name isn't built here.
//
// The server's own assemblies may refer to cryptography only from an allowlist: the X.509 types, and
// outside them only what the server uses today, none of it a keyed hash. Anything else, such as an
// HMAC, KMAC, HKDF or PBKDF2, fails until it is added to the list (cryptography changes need Edwin's
// yes). Azure's own libraries sign requests with HMAC (an account key), so the scan covers only
// SecretModel's own assemblies. No scan of metadata can see an HMAC written by hand from SHA-256.

using System.Diagnostics;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.Json;

namespace SecretModel.Tests.Privacy;

[TestClass]
public sealed class VaultSecretTests
{
    private const string Server = "SecretModel.Api";
    private const string ClientLibrary = "SecretModel.Client";
    private const string Cryptography = "System.Security.Cryptography";
    private const string X509 = "System.Security.Cryptography.X509Certificates";

    /// <summary>
    /// Outside the X.509 types, the only cryptography types the server's own assemblies may refer to:
    /// what they referred to on 2026-12-04, read from the Release build's metadata. None takes a key.
    /// </summary>
    private static readonly string[] AllowedCryptography =
    [
        Cryptography + ".CryptographicException",
        Cryptography + ".HashAlgorithmName",
        Cryptography + ".Oid",
        Cryptography + ".SHA256",
    ];

    private static readonly string[] Configurations = ["Debug", "Release"];

    private static readonly string BuildFolder = Path.Combine(Path.GetTempPath(), "secretmodel-vault-" + Guid.NewGuid().ToString("N"));

    private static readonly Lazy<Dictionary<string, string>> Builds = new(BuildTheServer);

    [ClassCleanup]
    public static void RemoveTheBuilds()
    {
        if (Directory.Exists(BuildFolder))
        {
            Directory.Delete(BuildFolder, recursive: true);
        }
    }

    [TestMethod]
    [TestCategory("SM-OPS-003")]
    public void TheServer_NeitherReferencesNorShipsTheClientLibrary()
    {
        foreach ((string configuration, string output) in Builds.Value)
        {
            List<string> reached = ServerAssemblies(output);
            CollectionAssert.Contains(reached, "SecretModel.Core", $"{configuration}: the walk must reach SecretModel.Core, or it proves nothing.");
            CollectionAssert.DoesNotContain(reached, ClientLibrary, $"{configuration}: the server's assemblies reach the client library.");
            Assert.IsFalse(File.Exists(Path.Combine(output, ClientLibrary + ".dll")), $"{configuration}: the server's build output holds the client library.");

            using JsonDocument deps = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output, Server + ".deps.json")));
            string[] libraries = [.. deps.RootElement.GetProperty("libraries").EnumerateObject().Select(p => p.Name)];
            Assert.IsTrue(libraries.Any(l => l.StartsWith("SecretModel.Core/", StringComparison.Ordinal)), $"{configuration}: the dependency list must name SecretModel.Core, or it proves nothing.");
            string[] client = [.. libraries.Where(l => l.StartsWith(ClientLibrary + "/", StringComparison.Ordinal))];
            Assert.IsEmpty(client, $"{configuration}: the server's dependency list ships the client library: " + string.Join(", ", client));
        }
    }

    [TestMethod]
    [TestCategory("SM-OPS-003")]
    public void NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash()
    {
        // The scan must find the tokenizer's HMAC in the client library, or it proves nothing.
        string[] inClient = [.. CryptographyOutsideTheAllowlist(Path.Combine(AppContext.BaseDirectory, ClientLibrary + ".dll"))];
        CollectionAssert.Contains(inClient, Cryptography + ".HMACSHA256", "The scan didn't find the client tokenizer's HMAC.");

        foreach ((string configuration, string output) in Builds.Value)
        {
            List<string> reached = ServerAssemblies(output);
            CollectionAssert.Contains(reached, "SecretModel.Core", $"{configuration}: the walk must reach SecretModel.Core, or it proves nothing.");
            string[] found = [.. reached
                .Where(name => name.StartsWith("SecretModel.", StringComparison.Ordinal))
                .SelectMany(name => CryptographyOutsideTheAllowlist(Path.Combine(output, name + ".dll")).Select(r => $"{name}: {r}"))];
            Assert.IsEmpty(found, $"{configuration}: the server's own assemblies refer to cryptography outside the allowlist: " + string.Join(", ", found));
        }
    }

    /// <summary>Builds SecretModel.Api in each configuration into a temporary folder; gives each build's output folder.</summary>
    private static Dictionary<string, string> BuildTheServer()
    {
        string project = Path.Combine(RepositoryRoot(), "src", Server, Server + ".csproj");
        var outputs = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string configuration in Configurations)
        {
            string path = Path.Combine(BuildFolder, configuration);
            (int code, string log) = Dotnet(["build", project, "-c", configuration, "--artifacts-path", path, "-nologo", "-v", "q", "--disable-build-servers"]);
            Assert.AreEqual(0, code, $"Building the server in {configuration} failed: {log}");
            string output = Path.Combine(path, "bin", Server, configuration.ToLowerInvariant());
            Assert.IsTrue(File.Exists(Path.Combine(output, Server + ".dll")), $"The {configuration} build put no {Server}.dll in {output}.");
            outputs[configuration] = output;
        }

        return outputs;
    }

    /// <summary>Runs `dotnet` with the arguments, at most five minutes; the output is stdout and stderr together.</summary>
    private static (int Code, string Output) Dotnet(string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string a in arguments)
        {
            start.ArgumentList.Add(a);
        }

        var text = new StringBuilder();
        using var process = new Process { StartInfo = start };
        process.OutputDataReceived += (_, e) => Append(text, e.Data);
        process.ErrorDataReceived += (_, e) => Append(text, e.Data);
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        if (!process.WaitForExit(TimeSpan.FromMinutes(5)))
        {
            process.Kill(entireProcessTree: true);
            throw new AssertFailedException("dotnet build didn't finish within five minutes.");
        }

        process.WaitForExit(); // lets the output handlers finish
        lock (text)
        {
            return (process.ExitCode, text.ToString());
        }
    }

    private static void Append(StringBuilder text, string? line)
    {
        if (line is not null)
        {
            lock (text)
            {
                text.AppendLine(line);
            }
        }
    }

    /// <summary>SecretModel.Api and every assembly it reaches through references found in the build's output folder.</summary>
    private static List<string> ServerAssemblies(string output)
    {
        var reached = new List<string>();
        var queue = new Queue<string>([Server]);
        while (queue.Count > 0)
        {
            string name = queue.Dequeue();
            string path = Path.Combine(output, name + ".dll");
            if (reached.Contains(name) || !File.Exists(path))
            {
                continue; // already seen, or part of the .NET runtime rather than the server's own files
            }

            reached.Add(name);
            using var pe = new PEReader(File.OpenRead(path));
            MetadataReader md = pe.GetMetadataReader();
            foreach (AssemblyReferenceHandle handle in md.AssemblyReferences)
            {
                queue.Enqueue(md.GetString(md.GetAssemblyReference(handle).Name));
            }
        }

        return reached;
    }

    /// <summary>Every cryptography type the assembly refers to, outside the X.509 types and the allowlist, by full name.</summary>
    private static SortedSet<string> CryptographyOutsideTheAllowlist(string assemblyPath)
    {
        using var pe = new PEReader(File.OpenRead(assemblyPath));
        MetadataReader md = pe.GetMetadataReader();
        var found = new SortedSet<string>(StringComparer.Ordinal);
        foreach (TypeReferenceHandle handle in md.TypeReferences)
        {
            string name = FullName(md, handle);
            bool cryptography = name.StartsWith(Cryptography + ".", StringComparison.Ordinal);
            bool x509 = name.StartsWith(X509 + ".", StringComparison.Ordinal);
            if (cryptography && !x509 && !AllowedCryptography.Contains(name, StringComparer.Ordinal))
            {
                found.Add(name);
            }
        }

        return found;
    }

    /// <summary>A referenced type's full name; a nested type's is its outer type's, then "+" and its own.</summary>
    private static string FullName(MetadataReader md, TypeReferenceHandle handle)
    {
        TypeReference type = md.GetTypeReference(handle);
        string name = md.GetString(type.Name);
        if (type.ResolutionScope.Kind == HandleKind.TypeReference)
        {
            return FullName(md, (TypeReferenceHandle)type.ResolutionScope) + "+" + name;
        }

        string ns = md.GetString(type.Namespace);
        return ns.Length == 0 ? name : ns + "." + name;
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
