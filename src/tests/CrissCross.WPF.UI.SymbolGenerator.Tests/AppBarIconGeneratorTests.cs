// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Checks the generator of the app bar icon table.</summary>
public sealed class AppBarIconGeneratorTests
{
    /// <summary>The identifier of the diagnostic for an icon without a shape.</summary>
    private const string NoShape = "CCSG004";

    /// <summary>All supported shapes are joined in one path with one fill rule at its start.</summary>
    /// <param name="shapes">The shapes in the document.</param>
    /// <param name="expected">The expected path data.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("<Path Data=\"F1 M 0,0 L 5,5 Z\" />", "F1 M 0,0 L 5,5 Z")]
    [Arguments("<path d=\"M1 1h2v2z\" />", "F1 M1 1h2v2z")]
    [Arguments("<Path Data=\" F0 M 0,0 Z \" /><Path Data=\"f1M 1,1 Z\" />", "F1 M 0,0 Z M 1,1 Z")]
    [Arguments("<g><path d=\"M1 1z\" /></g><path d=\" \" /><path /><Line X1=\"3\" />", "F1 M1 1z")]
    [Arguments("<Rectangle Canvas.Left=\"1.5\" Canvas.Top=\"2\" Width=\"3\" Height=\"4\" />", "F1 M 1.5,2 H 4.5 V 6 H 1.5 Z")]
    [Arguments("<Rectangle Width=\"3\" Height=\"4\" />", "F1 M 0,0 H 3 V 4 H 0 Z")]
    [Arguments(
        "<Ellipse Canvas.Left=\"10\" Canvas.Top=\"20\" Width=\"8\" Height=\"4\" />",
        "F1 M 10,22 A 4,2 0 1 1 18,22 A 4,2 0 1 1 10,22 Z")]
    [Arguments("", "")]
    public async Task ReadPathData_JoinsTheShapes(string shapes, string expected) =>
        await Assert.That(AppBarIconGenerator.ReadPathData(XDocument.Parse($"<Canvas>{shapes}</Canvas>"))).IsEqualTo(expected);

    /// <summary>A file name gives the member it holds, and another file gives none.</summary>
    /// <param name="path">The path of the file.</param>
    /// <param name="expected">The member.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("a/appbar.adobe.acrobat.xaml", "Ab_adobe_acrobat")]
    [Arguments("a/access-point-check.svg", "Md_access_point_check")]
    [Arguments("a/Page.xaml", null)]
    [Arguments("a/SymbolRegular.0.symbols", null)]
    public async Task GetMemberName_FollowsTheFileName(string path, string? expected) =>
        await Assert.That(AppBarIconGenerator.GetMemberName(path)).IsEqualTo(expected);

    /// <summary>The table holds each icon and compiles, in the namespace of the library being built.</summary>
    /// <param name="symbol">A preprocessor symbol.</param>
    /// <param name="expectedNamespace">The namespace of the table.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("CRISSCROSS_WINUI", "namespace CrissCross.WinUI.UI.Controls;")]
    [Arguments("REACTIVELIST_REACTIVE", "namespace CrissCross.Reactive.WPF.UI.Controls;")]
    public async Task CompleteIcons_EmitTheTable(string symbol, string expectedNamespace)
    {
        var result = Run(
            [
                new InMemoryAdditionalText("x/appbar.add.xaml", "<Canvas><Path Data=\"M 0,0 Z\" /></Canvas>"),
                new InMemoryAdditionalText("x/abacus.svg", "<svg><path d=\"M1 1z\" /></svg>"),
            ],
            symbol);

        var text = result.GeneratedSources[0].SourceText.ToString();

        await Assert.That(result.Diagnostics).IsEmpty();
        await Assert.That(text).Contains(expectedNamespace);
        await Assert.That(text).Contains("AppBarIcons.Ab_add => \"F1 M 0,0 Z\"u8,");
        await Assert.That(text).Contains("AppBarIcons.Md_abacus => \"F1 M1 1z\"u8,");
    }

    /// <summary>A file without a shape, unreadable markup and a file without text are each reported.</summary>
    /// <param name="content">The text of the file, or null for none.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("<svg />")]
    [Arguments("<svg>")]
    [Arguments(null)]
    public async Task IconWithoutAShape_IsReported(string? content)
    {
        var result = Run([new InMemoryAdditionalText("x/abacus.svg", content)]);

        await Assert.That(result.Diagnostics.Single().Id).IsEqualTo(NoShape);
    }

    /// <summary>A compilation without icons gets no table.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NoIcons_EmitNothing() => await Assert.That(Run([]).GeneratedSources).IsEmpty();

    /// <summary>Runs the generator over some files.</summary>
    /// <param name="files">The files.</param>
    /// <param name="symbols">The preprocessor symbols.</param>
    /// <returns>The result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static GeneratorRunResult Run(ImmutableArray<AdditionalText> files, params string[] symbols) =>
        CSharpGeneratorDriver.Create(
            [new AppBarIconGenerator().AsSourceGenerator()],
            files,
            new(LanguageVersion.Latest, preprocessorSymbols: symbols))
            .RunGenerators(SymbolGeneratorHarness.Compile(symbols))
            .GetRunResult()
            .Results[0];
}
