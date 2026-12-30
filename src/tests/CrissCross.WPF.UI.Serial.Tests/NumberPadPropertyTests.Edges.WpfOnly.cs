// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the mask, the theme setting and keys pressed when there is no number.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>Long enough for the warning timer to have looked twice.</summary>
    private const int TwoTicks = 2500;

    /// <summary>Verifies the mask is hidden for a debugger or on request, and shows otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaskVisibility_HidesForADebuggerOrOnRequest()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (debugging, hidden) =>
            NumberPad.MaskVisibility(debugging, hidden) == (debugging || hidden ? Visibility.Collapsed : Visibility.Visible));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the keypad starts at a positive lower limit, else a negative upper limit, else zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetInitialValue_PrefersThePositiveMinimumThenTheNegativeMaximum()
    {
        const double above = 2D;
        const double below = -2D;
        double[] actual =
        [
            NumberPad.GetInitialValue(above, below),
            NumberPad.GetInitialValue(below, below),
            NumberPad.GetInitialValue(null, below),
            NumberPad.GetInitialValue(null, above),
            NumberPad.GetInitialValue(null, 0D),
            NumberPad.GetInitialValue(null, null),
        ];
        await Assert.That(actual.AsSpan().SequenceEqual([above, below, below, 0D, 0D, 0D])).IsTrue();
    }

    /// <summary>Verifies keys that extend a number do nothing without one, and the theme setting can be turned off before loading.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keys_WithoutANumber_LeaveItAlone()
    {
        using var pad = new NumberPad(new KeypadButtonOwner()) { UseCrissCrossThemeManager = true };
        var managed = pad.UseCrissCrossThemeManager;
        pad.UseCrissCrossThemeManager = false;
        pad.Show();
        pad.UpdateLayout();
        pad.Value.Value = null;
        SendKey(pad, Key.OemPeriod);
        var empty = pad.Value.Value is null;
        SendKey(pad, Key.OemMinus);
        SendKey(pad, Key.OemMinus);
        await Assert.That(managed == true && empty && pad.UseCrissCrossThemeManager == false).IsTrue();
    }

    /// <summary>Verifies a number outside the limits keeps the limit warning counting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitWarning_WaitsForANumberInsideTheLimits()
    {
        var owner = new KeypadButtonOwner { Maximum = 1D };
        using var pad = new NumberPad(owner);
        SendKey(pad, Key.D9);
        Click(pad.Accept);

        // The warning timer ticks once a second, so this one of the same priority ends after it has looked twice.
        var later = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var timer = new DispatcherTimer(DispatcherPriority.Normal, pad.Dispatcher) { Interval = TimeSpan.FromMilliseconds(TwoTicks) };
        timer.Tick += (_, _) => later.TrySetResult();
        timer.Start();
        pad.Value.Value = null;
        var waited = await UiWait.Within(later.Task);
        pad.Value.Value = 0;
        timer.Stop();

        await Assert.That(waited && owner.Disposals == 0).IsTrue();
    }
}
