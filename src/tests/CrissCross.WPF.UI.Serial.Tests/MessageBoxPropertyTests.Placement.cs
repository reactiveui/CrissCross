// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CsCheck;
using Control = System.Windows.Controls.Control;
using MessageBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.MessageBox;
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

/// <summary>Checks where <c>MessageBox</c> opens, how it grows and how waiting for it ends.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>The largest side a sized box may have.</summary>
    private const int SizeLimit = 500;

    /// <summary>The largest content drawn, past the limit.</summary>
    private const int LargestContent = 1_000;

    /// <summary>The room a box leaves beside its content.</summary>
    private const int SideRoom = 24;

    /// <summary>The position of the owner window on each axis.</summary>
    private const double OwnerPosition = 20;

    /// <summary>The side of the owner window.</summary>
    private const double OwnerSide = 400;

    /// <summary>Verifies content past the limits is held to them, and a tall box may stay as tall as its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeToContentSize_HoldsLargeContentToTheLimits()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, LargestContent], Gen.Int[1, LargestContent], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var box = new ProbeMessageBox { MaxWidth = SizeLimit, MaxHeight = SizeLimit };
                    var content = new System.Windows.Controls.Border { Width = width, Height = height };
                    content.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
                    box.Resize(content);
                    var wide = width + SideRoom > SizeLimit;
                    var expectedHeight = wide ? height : Math.Min(height, SizeLimit);
                    var expectedLimit = wide && height > SizeLimit ? height : SizeLimit;

                    // The margin stays beside the content when the height is what gets held.
                    return DoubleComparison.AreClose(box.Width, wide ? SizeLimit : width + SideRoom)
                        && DoubleComparison.AreClose(box.Height, expectedHeight)
                        && DoubleComparison.AreClose(box.MaxHeight, expectedLimit);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a box centres on a normal owner when asked to, and on the screen otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loading_PlacesTheBoxByItsStartupLocation()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var owner = new Window { Left = OwnerPosition, Top = OwnerPosition, Width = OwnerSide, Height = OwnerSide };
            try
            {
                owner.Show();
                foreach (var state in Enum.GetValues<WindowState>())
                {
                    foreach (var location in Enum.GetValues<WindowStartupLocation>())
                    {
                        owner.WindowState = state;
                        if (!await PlacedAsync(new() { Content = "text", WindowStartupLocation = location, Owner = owner }))
                        {
                            return false;
                        }
                    }
                }

                return await PlacedAsync(new() { Content = "text", WindowStartupLocation = WindowStartupLocation.CenterOwner });
            }
            finally
            {
                owner.Close();
            }
        }
    }

    /// <summary>Verifies cancelling ends the wait, a token already cancelled shows nothing, and the source can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_EndsWhenTheCallerGivesUp()
    {
        using var source = new CancellationTokenSource();
        var box = new ProbeMessageBox();
        var showing = box.ShowDialogAsync(false, source.Token);
        var waited = box.Completion is { Task.IsCompleted: false };
        await source.CancelAsync();
        var cancelled = await CancelsAsync(showing);
        var refused = await CancelsAsync(new ProbeMessageBox().ShowDialogAsync(false, source.Token));
        var replacement = new TaskCompletionSource<MessageBoxResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        box.Completion = replacement;
        box.ForceClose();
        await Assert.That(waited && cancelled && refused && ReferenceEquals(box.Completion, replacement) && replacement.Task.IsCompleted).IsTrue();
    }

    /// <summary>Verifies a double click stops at the box, so its title bar cannot be maximized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DoubleClick_IsHandled()
    {
        var box = new MessageBox();
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Control.PreviewMouseDoubleClickEvent };
        box.RaiseEvent(args);
        await Assert.That(args.Handled).IsTrue();
    }

    /// <summary>Shows a box, checks where it opened and closes it.</summary>
    /// <param name="box">The box.</param>
    /// <returns>Whether it opened where its settings put it.</returns>
    private static async Task<bool> PlacedAsync(ProbeMessageBox box)
    {
        var showing = box.ShowDialogAsync(false);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        const double Half = 2D;
        var onOwner = box is { WindowStartupLocation: WindowStartupLocation.CenterOwner, Owner.WindowState: WindowState.Normal };
        var left = onOwner ? box.Owner.Left + ((box.Owner.Width - box.Width) / Half) : (SystemParameters.PrimaryScreenWidth - box.Width) / Half;
        var top = onOwner ? box.Owner.Top + ((box.Owner.Height - box.Height) / Half) : (SystemParameters.PrimaryScreenHeight - box.Height) / Half;

        // A window sits on whole pixels.
        var placed = Math.Abs(box.Left - left) <= 1 && Math.Abs(box.Top - top) <= 1;
        box.ForceClose();
        return await showing == MessageBoxResult.None && placed;
    }

    /// <summary>Checks that a wait ends by being cancelled.</summary>
    /// <param name="waiting">The wait.</param>
    /// <returns>Whether it was cancelled.</returns>
    private static async Task<bool> CancelsAsync(Task<MessageBoxResult> waiting)
    {
        try
        {
            _ = await waiting;
            return false;
        }
        catch (OperationCanceledException)
        {
            return true;
        }
    }
}
