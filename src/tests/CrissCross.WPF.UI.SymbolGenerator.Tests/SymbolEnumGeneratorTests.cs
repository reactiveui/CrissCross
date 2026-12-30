// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using CrissCross.WPF.UI.SymbolGenerator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Exercises the Fluent symbol incremental generator.</summary>
public sealed class SymbolEnumGeneratorTests
{
    /// <summary>The regular enum's name.</summary>
    private const string Regular = "SymbolRegular";

    /// <summary>The malformed-catalog diagnostic identifier.</summary>
    private const string MalformedEntry = "CCSG001";

    /// <summary>The member-count diagnostic identifier.</summary>
    private const string WrongCount = "CCSG002";

    /// <summary>The duplicate-entry diagnostic identifier.</summary>
    private const string DuplicateEntry = "CCSG003";

    /// <summary>Verifies complete catalogs generate both namespace variants, and that the generated enums compile.</summary>
    /// <param name="reactive">Whether the reactive preprocessor symbol is defined.</param>
    /// <param name="expectedNamespace">The namespace the enums belong to.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, "namespace CrissCross.WPF.UI.Controls;")]
    [Arguments(true, "namespace CrissCross.Reactive.WPF.UI.Controls;")]
    public async Task CompleteCatalogs_EmitBothSymbolEnums(bool reactive, string expectedNamespace)
    {
        string[] symbols = reactive ? [SymbolGeneratorHarness.ReactiveSymbol] : [];
        var members = string.Join("\n", SymbolGeneratorHarness.CompleteCatalog());
        ImmutableArray<AdditionalText> catalogs =
        [
            new InMemoryAdditionalText(SymbolGeneratorHarness.RegularCatalogPath, members),
            new InMemoryAdditionalText(SymbolGeneratorHarness.FilledCatalogPath, members),
        ];

        var result = SymbolGeneratorHarness.Run(catalogs, symbols);
        var sources = Array.ConvertAll([.. result.GeneratedSources], static source => source.SourceText.ToString());
        var compilation = CSharpCompilation.Create(
            "Symbols",
            result.GeneratedSources.Select(static source => source.SyntaxTree),
            [MetadataReference.CreateFromFile(SymbolGeneratorHarness.CoreLibrary)],
            new(OutputKind.DynamicallyLinkedLibrary));

        await Assert.That(result.Diagnostics).IsEmpty();
        await Assert.That(sources.Length).IsEqualTo(catalogs.Length);
        await Assert.That(sources[0]).Contains(expectedNamespace);
        await Assert.That(sources[0]).Contains("Represents a list of regular");
        await Assert.That(sources[1]).Contains("Represents a list of filled");
        await Assert.That(compilation.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)).IsEmpty();
    }

    /// <summary>Verifies the member named Empty has its own summary.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteEnum_EmptyMember_HasItsOwnSummary()
    {
        var source = SymbolEnumGenerator.WriteEnum(Regular, "regular", "N", [new("Empty", "0x0"), new("Full", "1")]);

        await Assert.That(source).Contains("not empty, but makes it easier to navigate");
        await Assert.That(source).Contains("Represents the Full icon.");
    }

    /// <summary>Verifies the enum names the generator that wrote it, so that tools can tell it from written code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteEnum_NamesItsGenerator()
    {
        var source = SymbolEnumGenerator.WriteEnum(Regular, "regular", "N", [new("Full", "1")]);

        await Assert.That(source).Contains("[global::System.CodeDom.Compiler.GeneratedCode(\"CrissCross.WPF.UI.SymbolGenerator.SymbolEnumGenerator\", \"");
    }

    /// <summary>Verifies each kind of bad catalog reports its own diagnostic and emits no enum for it.</summary>
    /// <param name="content">The catalog content.</param>
    /// <param name="expected">The diagnostic identifier.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("MissingSeparator", MalformedEntry)]
    [Arguments("=1", MalformedEntry)]
    [Arguments("Name=", MalformedEntry)]
    [Arguments("Two words=1", MalformedEntry)]
    [Arguments("class=1", MalformedEntry)]
    [Arguments("Name=one", MalformedEntry)]
    [Arguments("Name=-1", MalformedEntry)]
    [Arguments("Name=0x", MalformedEntry)]
    [Arguments("Name=0x80000000", MalformedEntry)]
    [Arguments("Name=2147483648", MalformedEntry)]
    [Arguments("Same=1\nSame=2", DuplicateEntry)]
    [Arguments("Only=1", WrongCount)]
    [Arguments(null, WrongCount)]
    public async Task InvalidCatalog_ReportsItsDiagnostic(string? content, string expected)
    {
        var result = SymbolGeneratorHarness.Run([new InMemoryAdditionalText(SymbolGeneratorHarness.RegularCatalogPath, content)]);
        var identifiers = Array.ConvertAll([.. result.Diagnostics], static diagnostic => diagnostic.Id);

        // The filled catalog is absent, so it always reports its count too.
        await Assert.That(identifiers[0]).IsEqualTo(expected);
        await Assert.That(identifiers[1]).IsEqualTo(WrongCount);
        await Assert.That(result.GeneratedSources).IsEmpty();
        await Assert.That(result.Exception).IsNull();
    }

    /// <summary>Verifies only files named after the enum, with the symbols extension in any case, are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherFiles_AreIgnored()
    {
        var members = string.Join("\n", SymbolGeneratorHarness.CompleteCatalog());

        var result = SymbolGeneratorHarness.Run(
        [
            new InMemoryAdditionalText("folder/SymbolRegular.0.SYMBOLS", members),
            new InMemoryAdditionalText("SymbolRegular.txt", "not a catalog"),
            new InMemoryAdditionalText("SymbolRegularly.symbols", "not this enum's"),
        ]);

        await Assert.That(SymbolGeneratorHarness.Members(result, Regular)!.Length).IsEqualTo(SymbolGeneratorHarness.ExpectedMemberCount);
    }

    /// <summary>Verifies reading a partition stops when it is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadEntries_Cancelled_Throws()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.That(() => SymbolEnumGenerator.ReadEntries(SourceText.From("A=1"), "path", Regular, [], [], cancellation.Token))
            .Throws<OperationCanceledException>();
    }
}
