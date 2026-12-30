// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="SymbolIcon"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>A large font size.</summary>
    private const double Large = 30D;

    /// <summary>Checks <c>Symbol</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Symbol_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SymbolIcon()),
            Gen.OneOf(Enum.GetValues<SymbolRegular>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Symbol = value;
                return EqualityComparer<SymbolRegular>.Default.Equals(
                    target.Symbol,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SymbolIcon.SymbolProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SymbolIcon.SymbolProperty.Name).IsEqualTo(nameof(SymbolIcon.Symbol));
    }

    /// <summary>Checks <c>Filled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SymbolIcon()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Filled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.Filled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SymbolIcon.FilledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SymbolIcon.FilledProperty.Name).IsEqualTo(nameof(SymbolIcon.Filled));
    }

    /// <summary>Checks a symbol icon draws the glyph of its symbol in the chosen style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolIcon_DrawsTheGlyphOfItsSymbol()
    {
        Gen.Select(Gen.OneOf(Enum.GetValues<SymbolRegular>()), Gen.Bool, Drawn.Of).Sample(
            static (symbol, filled) =>
            {
                var icon = new SymbolIcon(symbol, Large, filled);
                var expected = filled ? symbol.Swap().GetString() : symbol.GetString();
                return icon.Glyph == expected && icon.Symbol == symbol && icon.Filled == filled && BitConverter.DoubleToInt64Bits(icon.FontSize) == BitConverter.DoubleToInt64Bits(Large);
            },
            threads: 1);

        await Assert.That(new SymbolIcon(SymbolRegular.Empty).Symbol).IsEqualTo(SymbolRegular.Empty);
        await Assert.That(new SymbolIcon(SymbolRegular.Empty, Large).FontSize).IsEqualTo(Large);
    }
}
