// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Globalization;
using CrissCross.Tests;
using CrissCross.WPF.UI.SymbolGenerator;
using CsCheck;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Checks the Fluent symbol generator over generated catalogs.</summary>
public sealed class SymbolEnumGeneratorPropertyTests
{
    /// <summary>A preprocessor symbol that selects nothing.</summary>
    private const string DebugSymbol = "DEBUG";

    /// <summary>The full catalogs to generate from.</summary>
    private const int Catalogs = 25;

    /// <summary>The single entries to compile.</summary>
    private const int Entries = 500;

    /// <summary>The most partitions one catalog is split into.</summary>
    private const int MaximumPartitions = 5;

    /// <summary>The numbers that name the partitions, one for each of the most there can be.</summary>
    private static readonly int[] PartitionNumbers = [0, 1, 2, 3, 4];

    /// <summary>The white space and blank lines a partition may hold around an entry.</summary>
    private static readonly Gen<string> Padding = Gen.OneOf(string.Empty, " ", "\t", "  ");

    /// <summary>A complete catalog split into partitions, listed in any order, with a few members renumbered.</summary>
    private static readonly Gen<PartitionedCatalog> Partitioned =
        Gen.Select(
            Gen.Select(Gen.Int[0, SymbolGeneratorHarness.ExpectedMemberCount - 1], Gen.Int.NonNegative, Drawn.Of).Array[0, 4],
            Gen.Int[0, SymbolGeneratorHarness.ExpectedMemberCount].Array[0, MaximumPartitions - 1],
            Gen.Shuffle(PartitionNumbers),
            Padding,
            Padding,
            static (changes, cuts, order, before, after) =>
            {
                var lines = SymbolGeneratorHarness.CompleteCatalog();
                foreach (var (index, value) in changes)
                {
                    lines[index] = $"Icon{index}=0x{value.ToString("X", CultureInfo.InvariantCulture)}";
                }

                Array.Sort(cuts);
                return new PartitionedCatalog(lines, cuts, order, before, after);
            });

    /// <summary>Checks the enum lists every entry in the order of the partitions' paths, however the files arrive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_ListsEveryEntryInPathOrder()
    {
        var checkedInputs = 0;
        Gen.Select(Partitioned, Gen.Bool, Drawn.Of).Sample(
            (catalog, reactive) =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                var symbols = reactive ? new[] { SymbolGeneratorHarness.ReactiveSymbol } : [];
                var result = SymbolGeneratorHarness.Run(Split(catalog), symbols);
                var members = SymbolGeneratorHarness.Members(result, "SymbolRegular");
                return members is not null && members.AsSpan().SequenceEqual(catalog.Lines)
                    && result.GeneratedSources[0].SourceText.ToString().Contains("CrissCross.Reactive.", StringComparison.Ordinal) == reactive;
            },
            iter: Catalogs,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a catalog that is any number of members short or long emits nothing for that enum.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_WrongMemberCount_EmitsNoEnum()
    {
        var checkedInputs = 0;
        Gen.Int[-SymbolGeneratorHarness.ExpectedMemberCount, 10].Where(static difference => difference != 0).Sample(
            difference =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                var lines = SymbolGeneratorHarness.CompleteCatalog();
                Array.Resize(ref lines, lines.Length + difference);
                for (var index = SymbolGeneratorHarness.ExpectedMemberCount; index < lines.Length; index++)
                {
                    lines[index] = $"Extra{index}={index}";
                }

                var result = SymbolGeneratorHarness.Run([new InMemoryAdditionalText(SymbolGeneratorHarness.RegularCatalogPath, string.Join("\n", lines))]);
                return result.GeneratedSources.IsEmpty && result.Diagnostics[0].Id == "CCSG002";
            },
            iter: Catalogs,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks an unrelated edit never writes an enum again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialize_AfterAnyUnrelatedType_ReusesTheOutput()
    {
        var checkedInputs = 0;
        var catalog = new InMemoryAdditionalText(SymbolGeneratorHarness.RegularCatalogPath, string.Join("\n", SymbolGeneratorHarness.CompleteCatalog()));
        Gen.Int.Positive.Sample(
            number =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                var compilation = SymbolGeneratorHarness.Compile();
                var driver = SymbolGeneratorHarness.CreateDriver([catalog]).RunGenerators(compilation);

                driver = driver.RunGenerators(compilation.AddSyntaxTrees(
                    CSharpSyntaxTree.ParseText($"internal sealed class Elsewhere{number};", (CSharpParseOptions)compilation.SyntaxTrees[0].Options)));

                return AllOutputsReused(driver);
            },
            iter: Catalogs,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every entry the parser accepts declares an enum member the compiler accepts with that name and value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseEntry_AcceptedEntries_Compile()
    {
        var checkedInputs = 0;
        var name = Gen.OneOf(Gen.String[Gen.Char["Aa_1 \u00E9@"], 0, 6], Gen.OneOf("class", "int", "record", "value", "__arglist", "Empty")); // e acute
        var value = Gen.OneOf(
            Gen.String[Gen.Char["019fFxX-_+. u"], 0, 12],
            Gen.UInt.Select(static number => $"0x{number.ToString("X", CultureInfo.InvariantCulture)}"),
            Gen.UInt.Select(static number => number.ToString(CultureInfo.InvariantCulture)));

        Gen.Select(name, value, Drawn.Of).Sample(
            (memberName, memberValue) =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                return !SymbolEnumGenerator.TryParseEntry($"{memberName}={memberValue}", out var member) || Compiles(member!);
            },
            iter: Entries,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every identifier and every value in range is accepted, with any spacing around the separator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryParseEntry_IdentifierAndNumber_IsAccepted()
    {
        var inputs = Gen.Select(Gen.Int.Positive, Gen.Int.NonNegative, Gen.Bool, Padding, Padding, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (number, value, hex, before, after) = input;
            var text = hex ? $"0x{value.ToString("x", CultureInfo.InvariantCulture)}" : value.ToString(CultureInfo.InvariantCulture);
            return SymbolEnumGenerator.TryParseEntry($"Icon{number}{before}={after}{text}", out var member)
                && member!.Name == $"Icon{number}"
                && member.Value == text;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the shim is selected exactly when its symbol is among the preprocessor symbols.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasReactiveShim_HoldsOnlyWithTheSymbol()
    {
        var symbols = Gen.OneOf(SymbolGeneratorHarness.ReactiveSymbol, "REACTIVE_SHIM", "reactivelist_reactive", DebugSymbol).Array[0, 4];

        var checkedInputs = PropertyCheck.Holds(symbols, static values =>
            SymbolEnumGenerator.HasReactiveShim(values) == Array.Exists(values, static value => value == SymbolGeneratorHarness.ReactiveSymbol));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a symbol is found exactly when one of the preprocessor symbols spells it in the same case.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasSymbol_MatchesExactNamesOnly()
    {
        var names = Gen.OneOf(DebugSymbol, "debug", "DEBUG_", "NET", "CRISSCROSS_WINUI", string.Empty);

        var checkedInputs = PropertyCheck.Holds(Gen.Select(names.Array[0, 4], names, Drawn.Of), static input =>
        {
            var (values, name) = input;
            return SymbolEnumGenerator.HasSymbol(values, name) == new HashSet<string>(values, StringComparer.Ordinal).Contains(name);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks each pair of package symbols selects the namespace of that package.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNamespace_FollowsThePackageSymbols()
    {
        var others = Gen.OneOf(DebugSymbol, "NET", "crisscross_winui", "REACTIVE_SHIM").Array[0, 3];

        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, others, Drawn.Of), static input =>
        {
            var (winUi, reactive, rest) = input;
            var symbols = new List<string>(rest);
            if (winUi)
            {
                symbols.Add("CRISSCROSS_WINUI");
            }

            if (reactive)
            {
                symbols.Insert(0, SymbolGeneratorHarness.ReactiveSymbol);
            }

            var framework = winUi ? "WinUI" : "WPF";
            var expected = reactive ? $"CrissCross.Reactive.{framework}.UI.Controls" : $"CrissCross.{framework}.UI.Controls";
            return SymbolEnumGenerator.GetNamespace(symbols) == expected;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Splits a catalog into partitions named in path order but listed in another.</summary>
    /// <param name="catalog">The catalog and how to split it.</param>
    /// <returns>The additional files.</returns>
    private static ImmutableArray<AdditionalText> Split(in PartitionedCatalog catalog)
    {
        var files = ImmutableArray.CreateBuilder<AdditionalText>();
        foreach (var part in catalog.Order)
        {
            if (part > catalog.Cuts.Length)
            {
                continue;
            }

            var start = part == 0 ? 0 : catalog.Cuts[part - 1];
            var end = part == catalog.Cuts.Length ? catalog.Lines.Length : catalog.Cuts[part];
            var content = string.Join($"{catalog.After}\n\n{catalog.Before}", catalog.Lines[start..end]);
            files.Add(new InMemoryAdditionalText($"SymbolRegular.{part}.symbols", $"{catalog.Before}{content}{catalog.After}\r\n"));
        }

        return files.ToImmutable();
    }

    /// <summary>Checks that nothing was written again.</summary>
    /// <param name="driver">The driver that ran.</param>
    /// <returns>Whether every output was reused.</returns>
    private static bool AllOutputsReused(GeneratorDriver driver)
    {
        var reused = false;
        foreach (var pair in driver.GetRunResult().Results[0].TrackedOutputSteps)
        {
            foreach (var step in pair.Value)
            {
                foreach (var (_, reason) in step.Outputs)
                {
                    if (reason is not (IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged))
                    {
                        return false;
                    }

                    reused = true;
                }
            }
        }

        return reused;
    }

    /// <summary>Compiles an enum with one member.</summary>
    /// <param name="member">The member.</param>
    /// <returns>Whether the compiler accepts it under the parsed name and value.</returns>
    private static bool Compiles(SymbolEnumGenerator.SymbolMember member)
    {
        var compilation = CSharpCompilation.Create(
            "Member",
            [CSharpSyntaxTree.ParseText($"public enum E {{ {member.Name} = {member.Value}, }}")],
            [MetadataReference.CreateFromFile(SymbolGeneratorHarness.CoreLibrary)],
            new(OutputKind.DynamicallyLinkedLibrary));
        foreach (var diagnostic in compilation.GetDiagnostics())
        {
            if (diagnostic.Severity == DiagnosticSeverity.Error)
            {
                return false;
            }
        }

        var members = compilation.GetTypeByMetadataName("E")!.GetMembers(member.Name);
        return members.Length == 1 && ((IFieldSymbol)members[0]).HasConstantValue;
    }

    /// <summary>A catalog and how to split it.</summary>
    /// <param name="Lines">The entries.</param>
    /// <param name="Cuts">Where the partitions end.</param>
    /// <param name="Order">The order the partitions are listed in.</param>
    /// <param name="Before">The space in front of an entry.</param>
    /// <param name="After">The space after an entry.</param>
    private readonly record struct PartitionedCatalog(string[] Lines, int[] Cuts, int[] Order, string Before, string After);
}
