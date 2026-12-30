// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.UI.SymbolGenerator;
using CrissCross.WPF.UI.SymbolGenerator.Tests;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the generator that writes the symbol enums from the icon catalogs.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SymbolEnumGeneratorBenchmark")]
public class SymbolEnumGeneratorBenchmark
{
    /// <summary>The number of symbols the generator requires of a catalog.</summary>
    private const int MemberCount = 7_808;

    /// <summary>The driver with the generator and both catalogs.</summary>
    private GeneratorDriver _driver = null!;

    /// <summary>The input.</summary>
    private CSharpCompilation _compilation = null!;

    /// <summary>Builds the input.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var catalog = new StringBuilder();
        for (var index = 0; index < MemberCount; index++)
        {
            _ = catalog.Append("Icon").Append(index).Append('=').Append(index).Append('\n');
        }

        var content = catalog.ToString();
        _compilation = CSharpCompilation.Create("Input", [CSharpSyntaxTree.ParseText("internal sealed class Marker;")]);
        _driver = CSharpGeneratorDriver.Create(
            [new SymbolEnumGenerator().AsSourceGenerator()],
            [
                new InMemoryAdditionalText("SymbolRegular.0.symbols", content),
                new InMemoryAdditionalText("SymbolFilled.0.symbols", content),
            ]);
    }

    /// <summary>Runs the generator from nothing.</summary>
    /// <returns>The number of files written.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int Generate() => _driver.RunGenerators(_compilation).GetRunResult().GeneratedTrees.Length;
}
