// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichDocumentStructure</c>.</summary>
public sealed class RichDocumentStructurePropertyTests
{
    /// <summary>Checks a section is refused just when its size or padding leaves no room for text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SectionGeometry_IsRefusedWhenNoRoomIsLeft()
    {
        var edge = Gen.OneOf(
            Gen.Const(-1.0),
            Gen.Const(0.0),
            Gen.Const(1.0),
            Gen.Const(HalfPage - 1),
            Gen.Const(HalfPage),
            Gen.Const(PageSize),
            Gen.Const(double.NaN),
            Gen.Const(double.PositiveInfinity));

        Gen.Select(edge, edge, edge, edge, Drawn.Of).Sample(
            static (left, top, right, bottom) =>
            {
                var fits = IsRoom(left) && IsRoom(top) && IsRoom(right) && IsRoom(bottom) && left + right < PageSize && top + bottom < PageSize;
                try
                {
                    RichDocumentStructure.ValidateGeometry(new(PageSize, PageSize), new(left, top, right, bottom));
                    return fits;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return !fits;
                }
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => RichDocumentStructure.ValidateGeometry(new(0, PageSize), default)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks only outer sections divide a document, and numbers which are not sizes are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Sections_AreTheOuterOnesWithSoundNumbers()
    {
        string[] unsound = ["data-page-width='wide'", "data-page-width='Infinity'", "data-page-height='-1'", "data-page-height='0'", "data-page-padding='1,2,3'"];

        Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 5], Gen.Int[0, unsound.Length - 1], Drawn.Of).Sample(
            (word, index) =>
            {
                var limits = ControlResourceLimits.Default;
                var nested = $"<section data-section-id='out'><p>{word}</p><section data-section-id='in'><p>{word}</p></section></section>";
                var sections = RichDocumentStructure.ReadSections(nested, new(PageSize, PageSize), default, limits);
                try
                {
                    _ = RichDocumentStructure.ReadSections($"<section data-section-id='a' {unsound[index]}><p>{word}</p></section>", new(PageSize, PageSize), default, limits);
                    return false;
                }
                catch (FormatException)
                {
                    return sections.Count == 1;
                }
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichDocumentStructure.ReadSections(string.Empty, new(PageSize, PageSize), default, ControlResourceLimits.Default).Count).IsEqualTo(1);
    }
}
