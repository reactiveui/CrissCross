// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxFocusFixtures;
using Button = Avalonia.Controls.Button;
using StackPanel = Avalonia.Controls.StackPanel;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Checks a selection stays, and typing replaces it.</summary>
    /// <param name="way">How focus comes back.</param>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(Way.Code, false)]
    [Arguments(Way.Code, true)]
    [Arguments(Way.Tab, false)]
    [Arguments(Way.Tab, true)]
    [Arguments(Way.Window, false)]
    [Arguments(Way.Window, true)]
    public async Task Selection_IsKeptAndReplacedByTyping(Way way, bool pages)
    {
        using var scene = new Scene(Words, pages);
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, Length);

        scene.LeaveAndReturn(way);

        await Assert.That(scene.Describe()).IsEqualTo(Describe(Start, Start + Length, Start + Length));
        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo(Replaced);
    }

    /// <summary>Checks a caret in the middle stays, and typing goes there.</summary>
    /// <param name="way">How focus comes back.</param>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(Way.Code, false)]
    [Arguments(Way.Code, true)]
    [Arguments(Way.Tab, false)]
    [Arguments(Way.Tab, true)]
    [Arguments(Way.Window, false)]
    [Arguments(Way.Window, true)]
    public async Task Caret_IsKeptAndTypingGoesThere(Way way, bool pages)
    {
        using var scene = new Scene(Words, pages);
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, 0);

        scene.LeaveAndReturn(way);

        await Assert.That(scene.Describe()).IsEqualTo(Describe(Start, Start, Start));
        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo("alpha Zbravo charlie");
    }

    /// <summary>Checks a selection made before a new editor was ever focused stays when it is focused.</summary>
    /// <param name="way">How focus arrives.</param>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(Way.Code, false)]
    [Arguments(Way.Code, true)]
    [Arguments(Way.Tab, false)]
    [Arguments(Way.Tab, true)]
    public async Task FirstFocus_KeepsTheSelection(Way way, bool pages)
    {
        using var scene = new Scene(Words, pages);
        scene.Editor.Select(Start, Length);

        scene.LeaveAndReturn(way);

        await Assert.That(scene.Describe()).IsEqualTo(Describe(Start, Start + Length, Start + Length));
        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo(Replaced);
    }

    /// <summary>Checks a new editor that is focused without a selection types at its start.</summary>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task FirstFocus_WithoutASelection_TypesAtTheStart(bool pages)
    {
        using var scene = new Scene(Words, pages);

        scene.LeaveAndReturn(Way.Code);

        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo($"{Typed}{Words}");
    }

    /// <summary>Checks a mouse press puts the caret where it is pressed, after focus was elsewhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MousePress_DecidesTheCaret()
    {
        using var scene = new Scene(Words, pages: false);
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, Length);
        _ = scene.Before.Focus();

        // The left edge of the first line, well away from the selection and the end.
        var position = scene.Box.TranslatePoint(new(1, scene.Editor.Padding.Top + 1), scene.Window)!.Value;
        scene.Window.MouseDown(position, MouseButton.Left);
        scene.Window.MouseUp(position, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        await Assert.That(scene.Describe()).IsEqualTo(Describe(0, 0, 0));
        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo($"{Typed}{Words}");
    }

    /// <summary>Checks a ribbon button formats the selection, which stays.</summary>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task RibbonButton_KeepsTheSelection(bool pages)
    {
        using var scene = new Scene(Words, pages);
        var ribbon = new RichTextEditorRibbon { Editor = scene.Editor };
        scene.Panel.Children.Add(ribbon);
        Dispatcher.UIThread.RunJobs();
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, Length);

        ControlHost.Click(scene.Window, FindButton(ribbon, "Bold"), MouseButton.Left);
        Dispatcher.UIThread.RunJobs();

        await Assert.That(scene.Describe()).IsEqualTo(Describe(Start, Start + Length, Start + Length));
        scene.Type(Typed);
        await Assert.That(scene.Editor.PlainText).IsEqualTo(Replaced);
    }

    /// <summary>Checks a caret set on the editor while focus is elsewhere is where typing goes.</summary>
    /// <param name="pages">Whether page layout is on.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task CaretSetWhileAway_IsWhereTypingGoes(bool pages)
    {
        using var scene = new Scene(Words, pages);
        _ = scene.Editor.Focus();
        _ = scene.Before.Focus();
        scene.Editor.CaretIndex = Start;
        Dispatcher.UIThread.RunJobs();

        _ = scene.Editor.Focus();
        scene.Type(Typed);

        await Assert.That(scene.Editor.PlainText).IsEqualTo("alpha Zbravo charlie");
    }

    /// <summary>Checks focusing an editor again, which changes nothing, keeps the layout of its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FocusAgain_DoesNotLayTheTextOutAgain()
    {
        using var scene = new Scene(Words, pages: false);
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, 0);
        Dispatcher.UIThread.RunJobs();
        var layout = scene.Presenter.TextLayout;

        _ = scene.Editor.Focus();
        Dispatcher.UIThread.RunJobs();

        await Assert.That(scene.Presenter.TextLayout).IsSameReferenceAs(layout);
    }

    /// <summary>Checks tabbing into an editor that takes one line does not select all of it.</summary>
    /// <param name="way">The keys that bring focus back.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(Way.Tab)]
    [Arguments(Way.ShiftTab)]
    public async Task Tab_IntoASingleLineEditor_KeepsTheSelection(Way way)
    {
        using var scene = new Scene(Words, pages: false);
        scene.Editor.AcceptsReturn = false;
        _ = scene.Editor.Focus();
        scene.Editor.Select(Start, Length);

        scene.LeaveAndReturn(way);

        await Assert.That(scene.Describe()).IsEqualTo(Describe(Start, Start + Length, Start + Length));
    }

    /// <summary>Checks any selection of any document is the same after focus leaves and returns without a pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FocusWithoutAPointer_KeepsAnySelection()
    {
        const int mostPieces = 6;
        const int furthestStart = 30;
        const int longestSelection = 10;
        const int samples = 100;
        var sources = Gen.OneOf(
            "ab",
            " cd ",
            "<p>ef</p>",
            "<b>gh</b>",
            "<br>",
            "&amp;",
            "<img src=\"picture.png\" width=\"3\">",
            "<table><tr><td>mn</td></tr></table>",
            "<ul><li>qr</li></ul>").Array[0, mostPieces].Select(string.Concat);

        Gen.Select(
                sources,
                Gen.Int[0, furthestStart],
                Gen.Int[0, longestSelection],
                Gen.OneOf(Gen.Const(Way.Code), Gen.Const(Way.Tab), Gen.Const(Way.Window), Gen.Const(Way.ShiftTab)),
                Gen.Bool,
                Gen.Bool,
                Gen.Bool,
                Drawn.Of)
            .Sample(
                static (source, start, length, way, focusedBefore, pages, lines) =>
                {
                    using var scene = new Scene(source, pages);
                    scene.Editor.AcceptsReturn = lines;
                    if (focusedBefore)
                    {
                        _ = scene.Editor.Focus();
                    }

                    scene.Editor.Select(start, length);
                    var before = scene.Describe();

                    scene.LeaveAndReturn(way);

                    return scene.Describe() == before;
                },
                iter: samples,
                threads: 1);

        await Assert.That(sources).IsNotNull();
    }
}
