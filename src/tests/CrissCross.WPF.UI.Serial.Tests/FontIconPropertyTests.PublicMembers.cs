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

/// <summary>Public member properties of <c>FontIcon</c>.</summary>
public sealed partial class FontIconPropertyTests
{
    /// <summary>The foreground is kept, and the icon measures and arranges its one child.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundAndLayout_Behave()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 200], PickerContract.Colours, Drawn.Of).Sample(
                static (space, colour) =>
                {
                    Probed icon = new() { Glyph = "a" };
                    SolidColorBrush brush = new(colour);
                    _ = icon.Initialise();
                    icon.SetValue(FontIcon.ForegroundProperty, brush);
                    icon.RaiseForeground(new(FontIcon.ForegroundProperty, null, brush));
                    return ReferenceEquals(icon.Foreground, brush) && IconContract.Behaves(icon.Members(), new(space, space));
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A font icon whose protected members the test can call.</summary>
    private sealed class Probed : FontIcon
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
