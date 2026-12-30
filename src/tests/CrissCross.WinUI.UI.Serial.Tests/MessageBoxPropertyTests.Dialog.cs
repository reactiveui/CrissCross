// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using DialogResult = CrissCross.Reactive.WinUI.UI.Controls.MessageBoxResult;
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DialogResult = CrissCross.WinUI.UI.Controls.MessageBoxResult;
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a <c>MessageBox</c> is shown.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>The show method without arguments.</summary>
    private const int ShowDefault = 0;

    /// <summary>The show method that takes the dialog flag.</summary>
    private const int ShowWindowed = 1;

    /// <summary>The show method that takes a token.</summary>
    private const int ShowCancellable = 2;

    /// <summary>How a cancelled show ends.</summary>
    private const string Cancelled = "cancelled";

    /// <summary>The longest wait for a shown box to end.</summary>
    private static readonly TimeSpan EndingTimeout = TimeSpan.FromMinutes(2);

    /// <summary>The message box is shown only as a dialog, so the window members that would show or close it are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActivateAndClose_AreRefused() =>
        await Assert.That(await UiProperty.Sample(
            static () => new MessageBox(),
            Gen.Bool.Array[1, 6],
            static (box, calls) =>
            {
                var refused = 0;
                foreach (var activate in calls)
                {
                    try
                    {
                        if (activate)
                        {
                            box.Activate();
                        }
                        else
                        {
                            box.Close();
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        refused++;
                    }
                }

                return refused == calls.Length;
            })).IsTrue();

    /// <summary>A shown box ends when its window goes or its token is cancelled, and cannot be shown again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_EndsOnceAndIsShownOnce()
    {
        var shows = Gen.Select(Gen.Int[ShowDefault, ShowCancellable], Gen.Bool, static (overload, cancels) => new ShowAndEnding(overload, cancels));
        List<ShowAndEnding> cases =
        [
            new(ShowDefault, false),
            new(ShowWindowed, false),
            new(ShowCancellable, false),
            new(ShowCancellable, true),
            shows.Single(),
            shows.Single(),
        ];
        var failed = string.Empty;
        var check = async () =>
        {
            foreach (var show in cases)
            {
                failed = await ShowAndEnd(show);
                if (failed.Length > 0)
                {
                    return;
                }
            }
        };
        await check();

        await Assert.That(failed).IsEqualTo(string.Empty);
    }

    /// <summary>A box that is cancelled before it is shown does not show, and can be shown later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_WithACancelledToken_DoesNotShow()
    {
        List<string> ended = [];
        var asDialog = Gen.Bool.Array[4].Single();
        var box = OpenedWindows.Track(new MessageBox());
        foreach (var dialog in asDialog)
        {
            ended.Add(await Ending(box.ShowDialogAsync(dialog, new(true))));
        }

        ((Microsoft.UI.Xaml.Window)box).Close();

        await Assert.That(ended).IsEquivalentTo(Enumerable.Repeat(Cancelled, asDialog.Length));
    }

    /// <summary>The close notice needs its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClosing_WithoutArguments_IsRefused() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ClosingProbe(),
            Gen.Int[1, 3],
            static (box, times) =>
            {
                var refused = 0;
                for (var index = 0; index < times; index++)
                {
                    try
                    {
                        box.Report();
                    }
                    catch (ArgumentNullException)
                    {
                        refused++;
                    }
                }

                return refused == times;
            })).IsTrue();

    /// <summary>Shows one box, ends it, and shows it again.</summary>
    /// <param name="show">The show method and the way the box ends.</param>
    /// <returns>Empty when both calls end as expected, or how they ended.</returns>
    private static async Task<string> ShowAndEnd(ShowAndEnding show)
    {
        using var cancellation = new CancellationTokenSource();
        var box = OpenedWindows.Track(new MessageBox { Message = "message", CloseButtonText = "close" });
        var result = show.Overload switch
        {
            ShowDefault => box.ShowDialogAsync(),
            ShowWindowed => box.ShowDialogAsync(false),
            _ => box.ShowDialogAsync(true, cancellation.Token),
        };
        var cancels = show.Overload == ShowCancellable && show.Cancels;
        if (cancels)
        {
            await cancellation.CancelAsync();
        }
        else
        {
            box.AppWindow.Destroy();
        }

        var ended = await Ending(result);
        var again = await Ending(box.ShowDialogAsync());
        var expected = cancels ? Cancelled : nameof(DialogResult.None);
        return ended == expected && again == "refused" ? string.Empty : $"{show}: ended {ended}, again {again}";
    }

    /// <summary>Waits for a shown box and names how it ended.</summary>
    /// <param name="result">The result of showing the box.</param>
    /// <returns>The result, or why there is none.</returns>
    private static async Task<string> Ending(Task<DialogResult> result)
    {
        try
        {
            return (await result.WaitAsync(EndingTimeout)).ToString();
        }
        catch (OperationCanceledException)
        {
            return Cancelled;
        }
        catch (InvalidOperationException)
        {
            return "refused";
        }
    }

    /// <summary>Reaches the protected close notice.</summary>
    private sealed class ClosingProbe : MessageBox
    {
        /// <summary>Reports a close without arguments.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Report() => OnClosing(null!);
    }
}
