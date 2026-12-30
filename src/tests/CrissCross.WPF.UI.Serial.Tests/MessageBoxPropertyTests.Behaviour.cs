// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CsCheck;
using MessageBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.MessageBox;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using MessageBoxButton = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.MessageBoxButton;
using MessageBoxResult = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks showing, sizing and closing <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Verifies each button completes the shown box with its result.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_CompleteWithTheirResult()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            foreach (var button in Enum.GetValues<MessageBoxButton>())
            {
                var box = new ProbeMessageBox { Content = "text" };
                var showing = box.ShowDialogAsync(false);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                ((ICommand)box.TemplateButtonCommand).Execute(button);
                var expected = button switch
                {
                    MessageBoxButton.Primary => MessageBoxResult.Primary,
                    MessageBoxButton.Secondary => MessageBoxResult.Secondary,
                    _ => MessageBoxResult.None,
                };
                if (await showing != expected)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Verifies closing without a button gives no result, unless the close is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Closing_WithoutAButton_GivesNone()
    {
        var box = new ProbeMessageBox();
        var showing = box.ShowDialogAsync(false);
        box.AskToClose(new() { Cancel = true });
        var waiting = !showing.IsCompleted;
        box.AskToClose(new());
        var result = await showing;
        box.ForceClose();
        await Assert.That(waiting && result == MessageBoxResult.None).IsTrue();
    }

    /// <summary>Verifies the calls that would bypass the result are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BypassingCalls_Throw()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new MessageBox();
            Action[] calls = [box.Show, () => _ = box.ShowDialog(), box.Close];
            foreach (var call in calls)
            {
                try
                {
                    call();
                    return false;
                }
                catch (InvalidOperationException)
                {
                    // Expected.
                }
            }

            return true;
        }
    }

    /// <summary>Verifies the window takes the size of its content, within its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeToContentSize_FollowsTheContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Margin = 24;
            const int Limit = 500;
            Gen.Select(Gen.Int[1, Limit - Margin], Gen.Int[1, Limit], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var box = new ProbeMessageBox { MaxWidth = Limit, MaxHeight = Limit };
                    var content = new System.Windows.Controls.Border { Width = width, Height = height };
                    content.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
                    box.Resize(null!);
                    box.Resize(content);
                    var sized = DoubleComparison.AreClose(box.Width, width + Margin)
                        && DoubleComparison.AreClose(box.Height, height);
                    box.Center();
                    const double Half = 2D;
                    return sized
                        && DoubleComparison.AreClose(box.Left, (SystemParameters.PrimaryScreenWidth - box.Width) / Half)
                        && DoubleComparison.AreClose(box.Top, (SystemParameters.PrimaryScreenHeight - box.Height) / Half);
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>A message box that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeMessageBox: {Title}")]
    private sealed class ProbeMessageBox : MessageBox
    {
        /// <summary>Gets or sets the completion source of the result.</summary>
        internal TaskCompletionSource<MessageBoxResult>? Completion
        {
            get => Tcs;
            set => Tcs = value;
        }

        /// <summary>Runs the closing handler.</summary>
        /// <param name="args">The data.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void AskToClose(CancelEventArgs args) => OnClosing(args);

        /// <summary>Resizes to content.</summary>
        /// <param name="content">The content.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Resize(UIElement content) => ResizeToContentSize(content);

        /// <summary>Centers the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Center() => CenterWindowOnScreen();

        /// <summary>Closes the window through a button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ForceClose() => OnButtonClick(MessageBoxButton.Close);
    }
}
