// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Snackbar = CrissCross.Reactive.WinUI.UI.Controls.Snackbar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Snackbar = CrissCross.WinUI.UI.Controls.Snackbar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Each report of opening or closing raises that event once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnOpenedAndOnClosed_RaiseOneEventEach() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool.Array[1, 6],
            static (_, reports) =>
            {
                var snackbar = new ProbeBar();
                List<bool> raised = [];
                snackbar.Opened += (_, _) => raised.Add(true);
                snackbar.Closed += (_, _) => raised.Add(false);
                foreach (var opened in reports)
                {
                    snackbar.Report(opened);
                }

                return raised.ToArray().AsSpan().SequenceEqual(reports);
            })).IsTrue();

    /// <summary>Exposes the protected notifications.</summary>
    private sealed class ProbeBar : Snackbar
    {
        /// <summary>Initializes a new instance of the <see cref="ProbeBar"/> class.</summary>
        internal ProbeBar()
            : base(new())
        {
        }

        /// <summary>Reports that the bar opened or closed.</summary>
        /// <param name="opened">Whether it opened.</param>
        internal void Report(bool opened)
        {
            if (opened)
            {
                OnOpened();
            }
            else
            {
                OnClosed();
            }
        }
    }
}
