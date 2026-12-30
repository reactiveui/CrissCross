// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.SourceGenerators;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the generator that reads types with settings attributes.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("TrackedTypeGeneratorBenchmark")]
public class TrackedTypeGeneratorBenchmark
{
    /// <summary>The type the generator reads, with the attributes it looks for.</summary>
    private const string Source = """
        namespace CrissCross.WPF.UI.Configuration.Attributes
        {
            public sealed class TrackingIdAttribute : System.Attribute { }
            public sealed class TrackableAttribute : System.Attribute { }
            public sealed class PersistOnAttribute : System.Attribute { }
        }

        namespace Sample
        {
            using CrissCross.WPF.UI.Configuration.Attributes;

            public class Settings
            {
                [TrackingId] public string Id { get; set; }
                [Trackable] public int Width { get; set; }
                [Trackable] public int Height { get; set; }
                [Trackable] public string Title { get; set; }
                [PersistOn] public event System.Action Changed;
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
        _driver = CSharpGeneratorDriver.Create(new TrackedTypeGenerator().AsSourceGenerator());
    }

    /// <summary>Runs the generator from nothing.</summary>
    /// <returns>The number of files written.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public int Generate() => _driver.RunGenerators(_compilation).GetRunResult().GeneratedTrees.Length;
}
