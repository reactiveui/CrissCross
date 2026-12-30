// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="LayeredButtonProperties"/>.</summary>
public sealed class LayeredButtonPropertiesPropertyTests
{
    /// <summary>The largest thickness or radius drawn.</summary>
    private const int Largest = 40;

    /// <summary>Each attached property holds its own value on an element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AttachedProperties_KeepTheirOwnValues()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Largest], Gen.Int[0, Largest], Gen.Byte, Drawn.Of).Sample(
                static (first, second, channel) =>
                {
                    System.Windows.Controls.Button button = new();
                    SolidColorBrush glare = new(Color.FromRgb(channel, 0, 0));
                    SolidColorBrush focus = new(Color.FromRgb(0, channel, 0));
                    SolidColorBrush minor = new(Color.FromRgb(0, 0, channel));
                    button.SetValue(LayeredButtonProperties.CornerRadius1Property, new CornerRadius(first));
                    button.SetValue(LayeredButtonProperties.CornerRadius2Property, new CornerRadius(second));
                    button.SetValue(LayeredButtonProperties.FocusBorderThicknessProperty, new Thickness(first));
                    button.SetValue(LayeredButtonProperties.MinorBorderThickness1Property, new Thickness(second));
                    button.SetValue(LayeredButtonProperties.GlareBrushProperty, glare);
                    button.SetValue(LayeredButtonProperties.FocusBrushProperty, focus);
                    button.SetValue(LayeredButtonProperties.MinorBorderBrush1Property, minor);
                    return (CornerRadius)button.GetValue(LayeredButtonProperties.CornerRadius1Property) == new CornerRadius(first)
                        && (CornerRadius)button.GetValue(LayeredButtonProperties.CornerRadius2Property) == new CornerRadius(second)
                        && (Thickness)button.GetValue(LayeredButtonProperties.FocusBorderThicknessProperty) == new Thickness(first)
                        && (Thickness)button.GetValue(LayeredButtonProperties.MinorBorderThickness1Property) == new Thickness(second)
                        && ReferenceEquals((Brush)button.GetValue(LayeredButtonProperties.GlareBrushProperty), glare)
                        && ReferenceEquals((Brush)button.GetValue(LayeredButtonProperties.FocusBrushProperty), focus)
                        && ReferenceEquals((Brush)button.GetValue(LayeredButtonProperties.MinorBorderBrush1Property), minor);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}
