// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using Control = Microsoft.UI.Xaml.Controls.Control;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using Control = Microsoft.UI.Xaml.Controls.Control;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a number pad whose template changes, or that is typed into.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>A new template takes the input and the unit from the old one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NewTemplate_MovesTheInputAndTheUnit()
    {
        var button = new NumericPushButton();
        var seen = string.Empty;

        await TestWindow.Show(button, async () =>
        {
            using var pad = new NumberPad(button);
            _ = await TestWindow.WaitUntil(() => pad.IsLoaded);
            var oldValue = TestWindow.Find<ContentPresenter>(pad, "PART_ValueHost")!;
            var oldUnit = TestWindow.Find<ContentPresenter>(pad, "PART_UnitHost")!;
            pad.Template = InlineTemplate.Of("<ContentPresenter x:Name=\"PART_ValueHost\"/><ContentPresenter x:Name=\"PART_UnitHost\"/>");
            _ = pad.ApplyTemplate();
            pad.UpdateLayout();
            var value = TestWindow.Find<ContentPresenter>(pad, "PART_ValueHost")!;
            var unit = TestWindow.Find<ContentPresenter>(pad, "PART_UnitHost")!;
            seen = $"{oldValue.Content is null} {oldUnit.Content is null} {ReferenceEquals(value.Content, pad.Value)} {ReferenceEquals(unit.Content, pad.Unit)}";
        });

        await Assert.That(seen).IsEqualTo("True True True True");
    }

    /// <summary>A digit replaces text typed while the input had no focus, and follows text typed with the focus.</summary>
    /// <param name="focused">Whether the input has the focus while the text is typed.</param>
    /// <param name="expected">The text after the digit.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, "2")]
    [Arguments(true, "72")]
    public async Task Value_TypedText_StaysOnlyWithTheFocus(bool focused, string expected)
    {
        const double Highest = 5D;
        var button = new NumericPushButton { Maximum = Highest };
        var seen = string.Empty;

        await TestWindow.Show(button, async () =>
        {
            using var pad = new NumberPad(button);
            _ = await TestWindow.WaitUntil(() => TestWindow.Find<Control>(pad, "PART_AcceptButton") is not null);
            var accept = TestWindow.Find<Control>(pad, "PART_AcceptButton")!;
            _ = await TestWindow.WaitUntil(() => pad.FocusState != FocusState.Unfocused);
            if (focused)
            {
                _ = pad.Value.Focus(FocusState.Programmatic);
                _ = await TestWindow.WaitUntil(() => pad.Value.FocusState != FocusState.Unfocused);
            }

            pad.Value.Text = "7";
            _ = await TestWindow.WaitUntil(() => !accept.IsEnabled);
            ((ICommand)pad.TemplateButtonCommand).Execute("2");
            seen = pad.Value.Text;
        });

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>The theme setting reaches the window that shows the pad, past other registered windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseCrissCrossThemeManager_PastAnEmptyWindow_ReachesTheOwnersWindow()
    {
        var button = new NumericPushButton();
        var empty = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = button });
        var seen = string.Empty;
        try
        {
            UiApplication.Current.RegisterWindow(empty);
            UiApplication.Current.RegisterWindow(window);
            window.Activate();
            _ = await TestWindow.WaitUntil(() => button.IsLoaded);
            using var pad = new NumberPad(button);
            pad.UseCrissCrossThemeManager = true;
            var watched = pad.UseCrissCrossThemeManager;
            pad.UseCrissCrossThemeManager = false;
            seen = $"{watched} {pad.UseCrissCrossThemeManager}";
        }
        finally
        {
            window.Close();
            empty.Close();
        }

        await Assert.That(seen).IsEqualTo("True False");
    }
}
