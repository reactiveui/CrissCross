// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>MessageBox</c>.</summary>
public sealed class MessageBoxPropertyTests
{
    /// <summary>Verifies a message box loads and reports the button that closed it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBox_ShowsAndCompletes()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var box = new ProbeMessageBoxForLastMembers();
            var shown = box.ShowDialogAsync(false, CancellationToken.None);
            box.Load();
            var waiting = box.Pending && !shown.IsCompleted;

            // MessageBox hides Close with a member that throws, so the windows are closed as plain windows.
            ((System.Windows.Window)box).Close();
            var first = await shown;
            var other = new ProbeMessageBoxForLastMembers();
            var modeless = other.ShowDialogAsync(false, CancellationToken.None);
            ((System.Windows.Window)other).Close();

            // A token that is already cancelled stops the box from being shown at all.
            using var cancelled = new CancellationTokenSource();
            await cancelled.CancelAsync();
            var dialog = new ProbeMessageBoxForLastMembers();
            try
            {
                _ = await dialog.ShowDialogAsync(true, cancelled.Token);
                return false;
            }
            catch (OperationCanceledException)
            {
                if (dialog.IsVisible)
                {
                    return false;
                }
            }

            var simple = new ProbeMessageBoxForLastMembers();

            // Closing is queued once the window has loaded. A close queued earlier can run before the window is shown.
            simple.Loaded += (_, _) => simple.Dispatcher.BeginInvoke(((System.Windows.Window)simple).Close);
            return waiting && first == Controls.MessageBoxResult.None
                && await modeless == Controls.MessageBoxResult.None
                && await simple.ShowDialogAsync() == Controls.MessageBoxResult.None;
        }
    }

    /// <summary>A message box whose load can be reported.</summary>
    [DebuggerDisplay("ProbeMessageBox")]
    private sealed class ProbeMessageBoxForLastMembers : Controls.MessageBox
    {
        /// <summary>Gets a value indicating whether a result is awaited.</summary>
        internal bool Pending => Tcs is { Task.IsCompleted: false };

        /// <summary>Reports the window loaded.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Load() => OnLoaded();
    }
}
