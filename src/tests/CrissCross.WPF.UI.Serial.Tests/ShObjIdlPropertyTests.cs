// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Interop;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the taskbar list COM calls against real Windows.</summary>
public sealed partial class ShObjIdlPropertyTests
{
    /// <summary>Verifies each progress state and amount reaches a real window, creating and releasing every time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProgressCalls_ForAWindow_Succeed()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                Gen.Select(Gen.Enum<ShObjIdl.ProgressFlag>(), Gen.Int, Gen.Int, Drawn.Of).Sample(
                    (flag, completed, total) =>
                        ShObjIdl.ShowProgressState(handle, flag) && ShObjIdl.ShowProgressValue(handle, flag, completed, total),
                    threads: 1);
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>
    /// Verifies the amounts sent to the taskbar lie between zero and the total, and that a total of zero or less shows
    /// no progress.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoundProgress_KeepsTheAmountsBetweenZeroAndTheTotal() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ShObjIdl.ProgressFlag>(), Gen.Int, Gen.Int, Drawn.Of).Sample(
            static (flag, completed, total) =>
            {
                var sent = ShObjIdl.BoundProgress(flag, completed, total);
                if (flag is ShObjIdl.ProgressFlag.TBPF_INDETERMINATE or ShObjIdl.ProgressFlag.TBPF_NOPROGRESS)
                {
                    return sent == new BoundedProgress(flag, 0, 0);
                }

                return total <= 0
                    ? sent == new BoundedProgress(ShObjIdl.ProgressFlag.TBPF_NOPROGRESS, 0, 0)
                    : sent == new BoundedProgress(flag, Math.Clamp(completed, 0, total), total);
            })).ThrowsNothing();

    /// <summary>Verifies the answer of Windows says whether it has a taskbar interface, or raises the failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasTaskbarInterface_ReadsTheResult() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const(HRESULT.E_NOINTERFACE), Gen.Int).Sample(static result =>
        {
            try
            {
                var has = ShObjIdl.HasTaskbarInterface(result);
                return result == HRESULT.E_NOINTERFACE ? !has : has && result >= 0;
            }
            catch (Exception)
            {
                return result < 0 && result != HRESULT.E_NOINTERFACE;
            }
        })).ThrowsNothing();

    /// <summary>A shell without a task bar list reports that nothing was shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Use_WithoutATaskbarList_DoesNothing()
    {
        await Assert.That(ShObjIdl.Use(null, 0, static (_, _) => { })).IsFalse();
        await Assert.That(ShObjIdl.Wrap(HRESULT.E_NOINTERFACE, IntPtr.Zero)).IsNull();
    }
}
