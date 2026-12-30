// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.IViewFor;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ThumbRate</c>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>The largest number of requests made in one sample.</summary>
    internal const int MostRequests = 12;

    /// <summary>Verifies pressing a rating button selects it and pressing it again clears it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThumbRate_TogglesTheRating()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Enum<ThumbRateState>().Array[0, MostRequests].Sample(
                static presses =>
                {
                    var rate = new ProbeThumbRate();
                    var model = ThumbRateState.None;
                    var changes = 0;
                    foreach (var press in presses)
                    {
                        rate.Press(press);
                        var next = model == press ? ThumbRateState.None : press;
                        changes += next == model ? 0 : 1;
                        model = next;
                    }

                    return rate.State == model && rate.Changes == changes;
                },
                iter: 50,
                threads: 1);
            return true;
        }
    }

    /// <summary>A rating control that counts its changes.</summary>
    [DebuggerDisplay("ProbeThumbRate: {State}")]
    private sealed class ProbeThumbRate : ThumbRate
    {
        /// <summary>Gets the number of state changes.</summary>
        internal int Changes { get; private set; }

        /// <summary>Presses a rating button.</summary>
        /// <param name="state">The button.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press(ThumbRateState state) => OnTemplateButtonClick(state);

        /// <inheritdoc/>
        protected override void OnStateChanged(ThumbRateState previousState, ThumbRateState currentState)
        {
            base.OnStateChanged(previousState, currentState);
            Changes++;
        }
    }
}
