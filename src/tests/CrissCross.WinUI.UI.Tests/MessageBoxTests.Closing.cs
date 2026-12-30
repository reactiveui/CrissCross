// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Windowing;
using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a <see cref="MessageBox"/> closes and what it is called.</summary>
public sealed partial class MessageBoxTests
{
    /// <summary>A closing that a derived box cancels leaves the result open for a button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClosing_WhenCanceled_KeepsTheResultOpen()
    {
        var box = OpenedWindows.Track(new KeptBox());
        var shown = box.ShowDialogAsync(false);

        _ = NativeMethods.RequestClose(WindowNative.GetWindowHandle(box));
        var asked = await TestWindow.WaitUntil(() => box.Asked > 0);
        var stillOpen = !shown.IsCompleted;
        ((ICommand)box.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Primary);

        await Assert.That(asked).IsTrue();
        await Assert.That(stillOpen).IsTrue();
        await Assert.That(await shown).IsEqualTo(Controls.MessageBoxResult.Primary);
    }

    /// <summary>A box that the user closes before it was shown cannot be shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_AfterTheUserClosedTheUnshownBox_Throws()
    {
        var box = OpenedWindows.Track(new MessageBox());
        var destroyed = false;
        box.AppWindow.Destroying += (_, _) => destroyed = true;

        _ = NativeMethods.RequestClose(WindowNative.GetWindowHandle(box));
        var closed = await TestWindow.WaitUntil(() => destroyed);

        await Assert.That(closed).IsTrue();
        await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
    }

    /// <summary>A button pressed before the box was shown closes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnButtonClick_BeforeShowing_ClosesTheBox()
    {
        var box = OpenedWindows.Track(new MessageBox());

        ((ICommand)box.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Close);

        await Assert.That(async () => await box.ShowDialogAsync(false)).Throws<InvalidOperationException>();
    }

    /// <summary>A missing title shows as an empty one, and messages find the box by its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_NullAndTheMessageOwner_FollowTheBox()
    {
        var box = OpenedWindows.Track(new MessageBox { Name = "box-owner", Title = "Before" });

        box.Title = null!;

        await Assert.That(((MessageBoxChrome)box.Chrome).Title).IsEqualTo(string.Empty);
        await Assert.That(((ICanShowMessages)box).Owner).IsEqualTo("box-owner");
    }

    /// <summary>A box that refuses every closing.</summary>
    private sealed class KeptBox : MessageBox
    {
        /// <summary>Gets the number of closings that were asked for.</summary>
        internal int Asked { get; private set; }

        /// <inheritdoc />
        protected override void OnClosing(AppWindowClosingEventArgs e)
        {
            e.Cancel = true;
            base.OnClosing(e);
            Asked++;
        }
    }
}
