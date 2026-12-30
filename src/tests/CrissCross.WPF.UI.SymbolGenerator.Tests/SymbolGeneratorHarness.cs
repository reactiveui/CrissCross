// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using CrissCross.WPF.UI.SymbolGenerator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Runs the symbol generator over catalogs held in memory.</summary>
internal static class SymbolGeneratorHarness
{
    /// <summary>The required number of members per symbol style.</summary>
    internal const int ExpectedMemberCount = 7_808;

    /// <summary>The virtual regular-symbol catalog path.</summary>
    internal const string RegularCatalogPath = "SymbolRegular.0.symbols";

    /// <summary>The virtual filled-symbol catalog path.</summary>
    internal const string FilledCatalogPath = "SymbolFilled.0.symbols";

    /// <summary>The preprocessor symbol of the reactive packages.</summary>
    internal const string ReactiveSymbol = "REACTIVELIST_REACTIVE";

    /// <summary>The path of the core library, for the compilations the tests build.</summary>
    internal static readonly string CoreLibrary = Array.Find(
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator),
        static path => path.EndsWith("System.Private.CoreLib.dll", StringComparison.Ordinal))!;

    /// <summary>Creates a compilation for the generator to run beside.</summary>
    /// <param name="symbols">The preprocessor symbols.</param>
    /// <returns>The compilation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static CSharpCompilation Compile(params string[] symbols) =>
        CSharpCompilation.Create(
            "GeneratorTests",
            [CSharpSyntaxTree.ParseText("internal sealed class Marker;", Options(symbols))]);

    /// <summary>Creates a driver that records its steps.</summary>
    /// <param name="catalogs">The additional files.</param>
    /// <param name="symbols">The preprocessor symbols.</param>
    /// <returns>The driver.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static GeneratorDriver CreateDriver(ImmutableArray<AdditionalText> catalogs, params string[] symbols) =>
        CSharpGeneratorDriver.Create(
            [new SymbolEnumGenerator().AsSourceGenerator()],
            catalogs,
            Options(symbols),
            driverOptions: new(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

    /// <summary>Runs the generator once.</summary>
    /// <param name="catalogs">The additional files.</param>
    /// <param name="symbols">The preprocessor symbols.</param>
    /// <returns>The result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static GeneratorRunResult Run(ImmutableArray<AdditionalText> catalogs, params string[] symbols) =>
        CreateDriver(catalogs, symbols).RunGenerators(Compile(symbols)).GetRunResult().Results[0];

    /// <summary>Writes the catalog lines of a complete catalog.</summary>
    /// <returns>One line for each member.</returns>
    internal static string[] CompleteCatalog()
    {
        var lines = new string[ExpectedMemberCount];
        for (var index = 0; index < lines.Length; index++)
        {
            lines[index] = $"Icon{index}={index}";
        }

        return lines;
    }

    /// <summary>Finds a generated enum's members.</summary>
    /// <param name="result">The generator result.</param>
    /// <param name="enumName">The enum name.</param>
    /// <returns>Each member as <c>Name=Value</c>, or null when the enum was not generated.</returns>
    internal static string[]? Members(in GeneratorRunResult result, string enumName)
    {
        foreach (var source in result.GeneratedSources)
        {
            if (source.HintName != $"{enumName}.g.cs")
            {
                continue;
            }

            List<string> members = [];
            foreach (var node in source.SyntaxTree.GetRoot().DescendantNodes())
            {
                if (node is EnumMemberDeclarationSyntax member)
                {
                    members.Add($"{member.Identifier.Text}={member.EqualsValue!.Value}");
                }
            }

            return [.. members];
        }

        return null;
    }

    /// <summary>Creates parse options.</summary>
    /// <param name="symbols">The preprocessor symbols.</param>
    /// <returns>The options.</returns>
    private static CSharpParseOptions Options(string[] symbols) => new(LanguageVersion.Latest, preprocessorSymbols: symbols);
}
