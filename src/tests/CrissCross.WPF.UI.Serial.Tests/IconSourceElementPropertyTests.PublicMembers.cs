// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>IconSourceElement</c>.</summary>
public sealed partial class IconSourceElementPropertyTests
{
    /// <summary>The element lays out its one child, and creates an icon only when it has a source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutAndCreation_Behave()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 200], PickerContract.Colours, Gen.Enum<SymbolRegular>(), Drawn.Of).Sample(
                static (space, colour, symbol) =>
                {
                    Probed icon = new();
                    var none = icon.CreateIconElement() is null;
                    icon.IconSource = new SymbolIconSource { Symbol = symbol };
                    var made = icon.CreateIconElement() is SymbolIcon created && created.Symbol == symbol;
                    icon.RaiseForeground(new(IconSourceElement.ForegroundProperty, null, new SolidColorBrush(colour)));
                    return none && made && icon.RefusesLayout(new(space, space));
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>An element whose protected members the test can call.</summary>
    private sealed class Probed : IconSourceElement
    {
        /// <summary>Checks that the element is a source holder which cannot itself be laid out.</summary>
        /// <param name="available">The space offered.</param>
        /// <returns>Whether every part of layout points the caller at creating an icon element.</returns>
        internal bool RefusesLayout(System.Windows.Size available) =>
            VisualChildrenCount == 1
            && Refused(() => MeasureOverride(available))
            && Refused(() => ArrangeOverride(available))
            && Refused(() => GetVisualChild(0));

        /// <summary>Raises the handling of a foreground change.</summary>
        /// <param name="args">The change.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseForeground(DependencyPropertyChangedEventArgs args) => OnForegroundChanged(args);

        /// <summary>Checks that a layout step is refused.</summary>
        /// <param name="step">The step.</param>
        /// <returns>Whether it threw.</returns>
        private static bool Refused(Func<object> step)
        {
            try
            {
                _ = step();
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }
    }
}
