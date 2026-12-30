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
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>The text properties are kept, and the icon measures and arranges its one child.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertiesAndLayout_Behave()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 72], Gen.Bool, Gen.Int[1, 200], PickerContract.Colours, Drawn.Of).Sample(
                static (size, bold, space, colour) =>
                {
                    Probed icon = new();
                    SolidColorBrush brush = new(colour);
                    var weight = bold ? FontWeights.Bold : FontWeights.Normal;
                    var style = bold ? FontStyles.Italic : FontStyles.Normal;
                    const string Text = "a";
                    _ = icon.Initialise();
                    icon.SetValue(SymbolIcon.FontSizeProperty, (double)size);
                    icon.SetValue(SymbolIcon.FontWeightProperty, weight);
                    icon.SetValue(SymbolIcon.FontStyleProperty, style);
                    icon.SetValue(SymbolIcon.GlyphProperty, Text);
                    icon.SetValue(SymbolIcon.ForegroundProperty, brush);
                    icon.RaiseForeground(new(SymbolIcon.ForegroundProperty, null, brush));
                    return icon.FontSize.CompareTo(size) == 0
                        && icon.FontWeight == weight
                        && icon.FontStyle == style
                        && icon.Glyph == Text
                        && ReferenceEquals(icon.Foreground, brush)
                        && IconContract.Behaves(icon.Members(), new(space, space));
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A symbol icon whose protected members the test can call.</summary>
    private sealed class Probed : SymbolIcon
    {
        /// <summary>Gets the protected members.</summary>
        /// <returns>The members.</returns>
        internal IconContract.IconMembers Members() => new(() => VisualChildrenCount, GetVisualChild, MeasureOverride, ArrangeOverride);

        /// <summary>Builds the child.</summary>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal UIElement Initialise() => InitializeChildren();

        /// <summary>Raises the handling of a foreground change.</summary>
        /// <param name="args">The change.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseForeground(DependencyPropertyChangedEventArgs args) => OnForegroundChanged(args);
    }
}
