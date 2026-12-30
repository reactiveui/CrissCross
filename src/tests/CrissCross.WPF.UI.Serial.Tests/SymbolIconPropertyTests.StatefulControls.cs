// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>SymbolIcon</c>.</summary>
public sealed class SymbolIconPropertyTests
{
    /// <summary>Verifies each symbol icon constructor keeps its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolIcon_Constructors_KeepTheirArguments()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Double[1, 100], Gen.Bool, Drawn.Of).Sample(
                static (symbol, size, filled) =>
                {
                    var plain = new SymbolIcon(symbol);
                    var sized = new SymbolIcon(symbol, size);
                    var full = new ProbeSymbolIcon(symbol, size, filled);
                    full.Initialize();
                    return plain.Symbol == symbol && !plain.Filled && sized.Symbol == symbol
                        && DoubleComparison.AreClose(sized.FontSize, size) && full.Filled == filled
                        && DoubleComparison.AreClose(full.FontSize, size);
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>A symbol icon that can be initialized again.</summary>
    /// <param name="symbol">The symbol.</param>
    /// <param name="fontSize">The size.</param>
    /// <param name="filled">True for the filled style.</param>
    [DebuggerDisplay("ProbeSymbolIcon: {Symbol}")]
    private sealed class ProbeSymbolIcon(SymbolRegular symbol, double fontSize, bool filled) : SymbolIcon(symbol, fontSize, filled)
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);
    }
}
