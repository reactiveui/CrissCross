// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using PassiveScrollViewer = CrissCross.Reactive.WinUI.UI.Controls.PassiveScrollViewer;
using ScrollChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ScrollChangedEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PassiveScrollViewer = CrissCross.WinUI.UI.Controls.PassiveScrollViewer;
using ScrollChangedEventArgs = CrissCross.WinUI.UI.Controls.ScrollChangedEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PassiveScrollViewer</c>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>The protected method raises the event once with its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnScrollChanged_RaisesTheEventOnce() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 4],
            static (_, times) =>
            {
                var viewer = new ScrollProbe();
                var raised = 0;
                viewer.ScrollChanged += (_, _) => raised++;
                for (var index = 0; index < times; index++)
                {
                    viewer.Report();
                }

                return raised == times;
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class ScrollProbe : PassiveScrollViewer
    {
        /// <summary>Reports a scroll.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Report() => OnScrollChanged(null!);
    }
}
