// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>WindowsTextUnits</c>.</summary>
[SupportedOSPlatform("windows")]
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class WindowsTextUnitsPropertyTests
{
    /// <summary>The largest number of units moved by.</summary>
    private const int Far = 100;

    /// <summary>Checks the boundaries of every unit are in order and cover the whole text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Boundaries_AreInOrderAndCoverTheText()
    {
        var pieces = Gen.OneOf("a", "Word", " ", "\u00E9", "e\u0301", "!", "7", "_", "<b>bold</b>", "<p>para</p>", "<br>", "<table><tr><td>cell</td></tr></table>"); // e acute
        pieces.Array[0, 8].Select(string.Concat).Sample(
            static html =>
            {
                var editor = new Editor { Text = html };
                foreach (var unit in Enum.GetValues<WindowsTextUnit>())
                {
                    var boundaries = WindowsTextUnits.GetBoundaries(editor, unit);
                    if (boundaries[0] != 0 || boundaries[^1] != editor.Document.Length)
                    {
                        return false;
                    }

                    for (var index = 1; index < boundaries.Count; index++)
                    {
                        if (boundaries[index] <= boundaries[index - 1])
                        {
                            return false;
                        }
                    }
                }

                return true;
            },
            threads: 1);

        await Assert.That(static () => WindowsTextUnits.GetBoundaries(new(), (WindowsTextUnit)Far)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks sorting gives each position once and in order, as a sorted set does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortDistinct_MatchesASortedSet() =>
        await Assert.That(static () => Gen.Int[0, 8].List[0, 12].Sample(
            static positions =>
            {
                var expected = new SortedSet<int>(positions);
                WindowsTextUnits.SortDistinct(positions);
                return positions.SequenceEqual(expected);
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the kept boundaries are used until the text or unit changes, and are always those of the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Refresh_KeepsBoundariesUntilTheTextChanges() =>
        await Assert.That(static () => Gen.Select(Gen.String["ab \u00E9!7_"], Gen.String["ab \u00E9!7_"], Gen.Bool, Drawn.Of).Sample(
            static (text, next, isWord) =>
            {
                var unit = isWord ? WindowsTextUnit.Word : WindowsTextUnit.Character;
                var other = isWord ? WindowsTextUnit.Character : WindowsTextUnit.Word;
                var known = WindowsTextUnits.Refresh(null, text, unit);
                var changed = WindowsTextUnits.Refresh(known, next, unit);
                return ReferenceEquals(WindowsTextUnits.Refresh(known, text, unit), known)
                    && changed.Offsets.SequenceEqual(WindowsTextUnits.Refresh(null, next, unit).Offsets)
                    && !ReferenceEquals(WindowsTextUnits.Refresh(known, text, other), known)
                    && known.Offsets[^1] == text.Length;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks moving an end point against stepping one boundary at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveEndpoint_MatchesSteppingOneBoundaryAtATime()
    {
        var boundaries = Gen.Int[1, Far].HashSet[0, 6].Select(static set =>
        {
            List<int> list = [0, .. set];
            list.Sort();
            return list;
        });
        Gen.Select(boundaries, Gen.Int[0, Far], Gen.Int[-8, 8], Drawn.Of).Sample(
            static (list, offset, count) =>
            {
                offset = Math.Min(offset, list[^1]);
                var expected = offset;
                var moved = 0;
                while (moved != count)
                {
                    var step = Math.Sign(count);
                    var next = step > 0 ? list.FindIndex(value => value > expected) : list.FindLastIndex(value => value < expected);
                    if (next < 0)
                    {
                        break;
                    }

                    expected = list[next];
                    moved += step;
                }

                var unit = WindowsTextUnits.GetUnitIndex(list, offset);
                var actual = WindowsTextUnits.MoveEndpoint(list, offset, count);
                var enclosing = list.Count == 1 || (list[unit] <= offset && (offset < list[unit + 1] || offset == list[^1]));
                return actual == new EndpointMove(expected, moved) && enclosing;
            },
            threads: 1);

        await Assert.That(WindowsTextUnits.MoveEndpoint([0], 0, 0)).IsEqualTo(new(0, 0));
    }
}
