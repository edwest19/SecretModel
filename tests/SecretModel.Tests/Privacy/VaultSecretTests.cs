// Written by Claude Opus 5.5 (Anthropic) for SecretModel, 2026-11-30, from the design approved by
// Edwin West the same day (Task 11, decision D4). AI-generated.
//
// SM-OPS-003: the vault secret used for tokenization must never be deployed to the server. The only
// code that takes the secret, ClientTokenizer, lives in the client-only library SecretModel.Client,
// which the server doesn't reference. These tests read what the server is built from: its dependency
// list (SecretModel.Api.deps.json), and the metadata of every assembly SecretModel.Api.dll reaches
// through its references in the test output folder. They don't run the server or read source code.
// Azure's own libraries sign requests with HMAC (an account key), so the HMAC check covers only
// SecretModel's own assemblies.

using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace SecretModel.Tests.Privacy;

[TestClass]
public sealed class VaultSecretTests
{
    private const string Server = "SecretModel.Api";
    private const string ClientLibrary = "SecretModel.Client";

    [TestMethod]
    [TestCategory("SM-OPS-003")]
    public void TheServer_NeitherReferencesNorShipsTheClientLibrary()
    {
        List<string> reached = ServerAssemblies();
        CollectionAssert.Contains(reached, "SecretModel.Core", "The walk must reach SecretModel.Core, or it proves nothing.");
        CollectionAssert.DoesNotContain(reached, ClientLibrary, "The server's assemblies reach the client library.");

        using JsonDocument deps = JsonDocument.Parse(File.ReadAllBytes(InOutput(Server + ".deps.json")));
        string[] libraries = [.. deps.RootElement.GetProperty("libraries").EnumerateObject().Select(p => p.Name)];
        Assert.IsTrue(libraries.Any(l => l.StartsWith("SecretModel.Core/", StringComparison.Ordinal)), "The dependency list must name SecretModel.Core, or it proves nothing.");
        string[] client = [.. libraries.Where(l => l.StartsWith(ClientLibrary + "/", StringComparison.Ordinal))];
        Assert.IsEmpty(client, "The server's dependency list ships the client library: " + string.Join(", ", client));
    }

    [TestMethod]
    [TestCategory("SM-OPS-003")]
    public void NoSecretModelAssemblyTheServerLoads_UsesAKeyedHash()
    {
        // The scan must find the tokenizer's HMAC in the client library, or it proves nothing.
        Assert.IsNotEmpty(KeyedHashReferences(ClientLibrary), "The scan didn't find the client tokenizer's HMAC.");

        string[] found = [.. ServerAssemblies()
            .Where(name => name.StartsWith("SecretModel.", StringComparison.Ordinal))
            .SelectMany(name => KeyedHashReferences(name).Select(r => $"{name}: {r}"))];
        Assert.IsEmpty(found, "The server's own assemblies use a keyed hash: " + string.Join(", ", found));
    }

    /// <summary>SecretModel.Api and every assembly it reaches through references found in the test output folder.</summary>
    private static List<string> ServerAssemblies()
    {
        var reached = new List<string>();
        var queue = new Queue<string>([Server]);
        while (queue.Count > 0)
        {
            string name = queue.Dequeue();
            string path = InOutput(name + ".dll");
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

    /// <summary>Every type or member the assembly refers to whose name says it is a keyed hash (an HMAC).</summary>
    private static List<string> KeyedHashReferences(string assembly)
    {
        using var pe = new PEReader(File.OpenRead(InOutput(assembly + ".dll")));
        MetadataReader md = pe.GetMetadataReader();
        var found = new List<string>();
        foreach (TypeReferenceHandle handle in md.TypeReferences)
        {
            TypeReference type = md.GetTypeReference(handle);
            string name = md.GetString(type.Name);
            if (md.GetString(type.Namespace) == "System.Security.Cryptography" && (name.StartsWith("HMAC", StringComparison.Ordinal) || name == "KeyedHashAlgorithm"))
            {
                found.Add("System.Security.Cryptography." + name);
            }
        }

        foreach (MemberReferenceHandle handle in md.MemberReferences)
        {
            string name = md.GetString(md.GetMemberReference(handle).Name);
            if (name.Contains("HMAC", StringComparison.Ordinal))
            {
                found.Add(name);
            }
        }

        return found;
    }

    private static string InOutput(string fileName) => Path.Combine(AppContext.BaseDirectory, fileName);
}
