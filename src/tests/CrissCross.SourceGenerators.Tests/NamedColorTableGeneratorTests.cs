// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks which classes the color table generator writes, and that it does no work after an unrelated edit.</summary>
public sealed class NamedColorTableGeneratorTests
{
    /// <summary>The file generated for the plain table.</summary>
    private const string ShadesFile = "CrissCross.Plot.NamedColors.Shades.g.cs";

    /// <summary>The file generated for the table that shows another table's colors.</summary>
    private const string NestedFile = "CrissCross.Plot.NamedColors.Outer.Nested.g.cs";

    /// <summary>The file generated for the static table.</summary>
    private const string LooseFile = "CrissCross.Plot.NamedColors.Loose.g.cs";

    /// <summary>The types the generator looks for, with one table and one nested table that forwards it.</summary>
    private const string Source =
        """
        namespace CrissCross.Plot { public struct Color { } public record struct NamedColor(string Name, Color Value); }
        namespace CrissCross.Plot.NamedColors
        {
            internal sealed class NamedColorTableAttribute : System.Attribute { public NamedColorTableAttribute() { } public NamedColorTableAttribute(System.Type source) { } }
            public interface INamedColors { Color[] GetAllColors(); }
            public static class NamedColorReflection { public static Color[] Read(System.Type type) => new Color[0]; }
            [NamedColorTable]
            public partial class Shades : INamedColors
            {
                public static Color Dark => default;
                public static int Count => 1;
                public Color Instance => default;
                internal static Color Hidden => default;
            }
            public static partial class Outer
            {
                [NamedColorTable(typeof(Shades))]
                public sealed partial class Nested : INamedColors { }
            }
            [NamedColorTable]
            public static partial class Loose { public static Color Light => default; }
            public partial class Unmarked { public static Color Missed => default; }
        }
        """;

    /// <summary>Checks only marked classes are written, with their public static colors, and that the result compiles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generator_WritesMarkedClasses()
    {
        var (result, output) = GeneratorHarness.Run(new NamedColorTableGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, Source));
        var files = result.GeneratedSources.ToDictionary(static file => file.HintName, static file => file.SourceText.ToString(), StringComparer.Ordinal);

        await Assert.That(files.Keys).IsEquivalentTo([ShadesFile, NestedFile, LooseFile]);
        await Assert.That(files[ShadesFile]).Contains("\"Dark\"");
        await Assert.That(files[ShadesFile]).Contains("virtual");
        await Assert.That(files[ShadesFile]).DoesNotContain("Hidden");
        await Assert.That(files[ShadesFile]).DoesNotContain("Instance");
        await Assert.That(files[NestedFile]).Contains("public static global::CrissCross.Plot.Color @Dark => ");
        await Assert.That(files[NestedFile]).DoesNotContain("virtual");
        await Assert.That(files[LooseFile]).DoesNotContain("GetAllColors");
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks tools can tell the generated methods from written code, and that the class, which is partly written by hand, is not marked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedMethods_AreMarkedAndTheirClassIsNot()
    {
        const string Marks = "System.CodeDom.Compiler.GeneratedCodeAttribute, System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute";

        var (result, output) = GeneratorHarness.Run(new NamedColorTableGenerator(), GeneratorHarness.Compile(LanguageVersion.Latest, Source));
        var shades = output.GetTypeByMetadataName("CrissCross.Plot.NamedColors.Shades")!;

        await Assert.That(GeneratorHarness.MethodAttributes(result, output)).IsEquivalentTo(
        [
            $"GetAllColors: {Marks}",
            $"AddNamedColors: {Marks}",
            $"GetAllColors: {Marks}",
            $"AddNamedColors: {Marks}",
            $"AddNamedColors: {Marks}",
        ]);
        await Assert.That(shades.GetAttributes().Select(static attribute => attribute.AttributeClass!.Name)).IsEquivalentTo(["NamedColorTableAttribute"]);
    }

    /// <summary>Checks a file-local class is skipped, since no other file can reopen it.</summary>
    /// <param name="declaration">The marked class.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[NamedColorTable] file partial class Local { }")]
    [Arguments("file partial class Around { [NamedColorTable] public partial class Local { } }")]
    public async Task FileLocalClass_IsSkipped(string declaration)
    {
        var compilation = GeneratorHarness.Compile(
            LanguageVersion.Latest,
            $"namespace CrissCross.Plot.NamedColors {{ internal sealed class NamedColorTableAttribute : System.Attribute {{ }} {declaration} }}");

        var (result, output) = GeneratorHarness.Run(new NamedColorTableGenerator(), compilation);

        await Assert.That(result.GeneratedSources).IsEmpty();
        await Assert.That(result.Exception).IsNull();
        await Assert.That(GeneratorHarness.Problems(output)).IsEmpty();
    }

    /// <summary>Checks reading a table stops when it is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadTable_Cancelled_Throws()
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, Source);
        var type = compilation.GetTypeByMetadataName("CrissCross.Plot.NamedColors.Shades")!;
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.That(() => NamedColorTableGenerator.ReadTable(type, compilation, cancellation.Token)).Throws<OperationCanceledException>();
    }

    /// <summary>Checks an edit elsewhere reuses the earlier tables and writes no file again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generator_ReusesTablesAfterAnUnrelatedEdit()
    {
        var compilation = GeneratorHarness.Compile(LanguageVersion.Latest, Source);
        var driver = GeneratorHarness.CreateDriver(new NamedColorTableGenerator()).RunGenerators(compilation);

        driver = driver.RunGenerators(compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText("internal sealed class Elsewhere;")));

        var models = GeneratorHarness.Reasons(driver, NamedColorTableGenerator.ModelStep);
        var outputs = GeneratorHarness.OutputReasons(driver);
        await Assert.That(models).IsNotEmpty();
        await Assert.That(GeneratorHarness.AllReused(models)).IsTrue();
        await Assert.That(GeneratorHarness.AllReused(outputs)).IsTrue();
    }
}
