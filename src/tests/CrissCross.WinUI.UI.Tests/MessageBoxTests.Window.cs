// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;
using MessageBoxResult = CrissCross.Reactive.WinUI.UI.Controls.MessageBoxResult;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;
using MessageBoxResult = CrissCross.WinUI.UI.Controls.MessageBoxResult;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="MessageBox"/> while it is shown.</summary>
public sealed partial class MessageBoxTests
{
    /// <summary>Each button closes the box with its result.</summary>
    /// <param name="part">The part of the button.</param>
    /// <param name="expected">The result.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("PART_PrimaryButton", "Primary")]
    [Arguments("PART_SecondaryButton", "Secondary")]
    [Arguments("PART_CloseButton", "None")]
    public async Task Buttons_CloseTheBox(string part, string expected)
    {
        var seen = string.Empty;
        var chrome = new MessageBoxChrome();
        var box = Make(chrome);
        var shown = box.ShowDialogAsync();
        _ = await TestWindow.WaitUntil(() => TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(chrome, part) is not null);
        Click.Part(chrome, part);
        seen = (await shown).ToString();

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>A box over an owner is shown once, and closing it or cancelling it ends the wait.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowDialogAsync_EndsWhenClosedOrCancelled()
    {
        var seen = string.Empty;
        var owner = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        owner.Activate();
        var chrome = new MessageBoxChrome();
        var box = Make(chrome);
        box.Owner = owner;
        box.Message = "Message";
        box.ShowTitle = false;
        var shown = box.ShowDialogAsync(false);
        var twice = await Refused(box);
        _ = await TestWindow.WaitUntil(() => chrome.IsLoaded);

        // Like the WPF box, code cannot close it, so that a waiting caller is never left without an answer.
        var codeRefused = false;
        try
        {
            box.Close();
        }
        catch (InvalidOperationException)
        {
            codeRefused = true;
        }

        // The user can, with Alt+F4, which asks the window to close.
        _ = NativeMethods.RequestClose(WinRT.Interop.WindowNative.GetWindowHandle(box));
        var closed = await shown;

        using var source = new CancellationTokenSource();
        var other = new Loose(new MessageBoxChrome());
        var waiting = other.ShowDialogAsync(true, source.Token);
        await source.CancelAsync();
        var cancelled = false;
        try
        {
            _ = await waiting;
        }
        catch (OperationCanceledException)
        {
            cancelled = true;
        }

        other.Resize();
        var after = await Refused(other);
        var already = false;
        try
        {
            _ = await new Loose(new MessageBoxChrome()).ShowDialogAsync(true, source.Token);
        }
        catch (OperationCanceledException)
        {
            already = true;
        }

        owner.Close();
        seen = $"{twice} {codeRefused} {closed} {cancelled} {after} {already}";

        await Assert.That(seen).IsEqualTo("True True None True True True");
    }

    /// <summary>A shown box whose window is destroyed answers with no selection, and its owner stays open.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowDialogAsync_WindowDestroyed_AnswersNoneAndKeepsTheOwner()
    {
        var owner = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        owner.Activate();
        var chrome = new MessageBoxChrome();
        var box = Make(chrome);
        box.Owner = owner;
        var shown = box.ShowDialogAsync();
        _ = await TestWindow.WaitUntil(() => chrome.IsLoaded);

        box.AppWindow.Destroy();
        var answer = await shown;

        await Assert.That($"{answer}").IsEqualTo("None");
        await Assert.That(owner.AppWindow.IsVisible).IsTrue();
    }

    /// <summary>The look and the availability of the buttons are those of the chrome.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ButtonSettings_ReachTheChrome()
    {
        var chrome = new MessageBoxChrome();
        var box = OpenedWindows.Track(Make(chrome));

        box.PrimaryButtonAppearance = ControlAppearance.Danger;
        box.SecondaryButtonAppearance = ControlAppearance.Success;
        box.CloseButtonAppearance = ControlAppearance.Caution;
        box.IsPrimaryButtonEnabled = false;
        box.IsSecondaryButtonEnabled = false;

        await Assert.That(chrome.PrimaryButtonAppearance).IsEqualTo(ControlAppearance.Danger);
        await Assert.That(chrome.SecondaryButtonAppearance).IsEqualTo(ControlAppearance.Success);
        await Assert.That(chrome.CloseButtonAppearance).IsEqualTo(ControlAppearance.Caution);
        await Assert.That(chrome.IsPrimaryButtonEnabled).IsFalse();
        await Assert.That(chrome.IsSecondaryButtonEnabled).IsFalse();
    }

    /// <summary>Makes a box with all three buttons.</summary>
    /// <param name="chrome">The content of the box.</param>
    /// <returns>The box.</returns>
    private static Loose Make(MessageBoxChrome chrome) => new(chrome) { PrimaryButtonText = "Yes", SecondaryButtonText = "No", CloseButtonText = "Cancel" };

    /// <summary>Gets whether a box refuses to be shown.</summary>
    /// <param name="box">The box.</param>
    /// <returns>True if it refused.</returns>
    private static async Task<bool> Refused(MessageBox box)
    {
        try
        {
            _ = await box.ShowDialogAsync();
        }
        catch (InvalidOperationException)
        {
            return true;
        }

        return false;
    }

    /// <summary>A box that the test can give its content.</summary>
    /// <param name="chrome">The content.</param>
    private sealed class Loose(MessageBoxChrome chrome) : MessageBox(chrome)
    {
        /// <summary>Asks to size no content.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Resize() => ResizeToContentSize(null!);
    }
}
