// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the generator that lists the colors of a color table.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NamedColorTableGeneratorBenchmark")]
public class NamedColorTableGeneratorBenchmark
{
    /// <summary>The type the generator reads, with the types it looks for.</summary>
    private const string Source = """
        namespace CrissCross.Plot
        {
            public readonly struct Color { }
        }

        namespace CrissCross.Plot.NamedColors
        {
            [System.AttributeUsage(System.AttributeTargets.Class)]
            public sealed class NamedColorTableAttribute : System.Attribute { }
        }

        namespace Sample
        {
            using CrissCross.Plot;
            using CrissCross.Plot.NamedColors;

            [NamedColorTable]
            public partial class Palette
            {
                public static Color Red => default;
                public static Color Green => default;
                public static Color Blue => default;
                public static Color Black => default;
                public static Color White => default;
            }
        }
        """;

    /// <summary>The driver with the generator.</summary>
    private GeneratorDriver _driver = null!;

    /// <summary>The input.</summary>
    private CSharpCompilation _compilation = null!;

    /// <summary>Builds the input.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var references = Array.ConvertAll(
            ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator),
            static path => (MetadataReference)MetadataReference.CreateFromFile(path));
        _compilation = CSharpCompilation.Create(
            "Input",
            [CSharpSyntaxTree.ParseText(Source)],
            references,
            new(OutputKind.DynamicallyLinkedLibrary));
        _driver = CSharpGeneratorDriver.Create(new NamedColorTableGenerator().AsSourceGenerator());
    }

    /// <summary>Runs the generator from nothing.</summary>
    /// <returns>The number of files written.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int Generate() => _driver.RunGenerators(_compilation).GetRunResult().GeneratedTrees.Length;
}
