// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Binding = System.Windows.Data.Binding;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using StandardBackButtonVisibility = CrissCross.Reactive.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.Reactive.WPF.UI.Converters;
using StandardPickerType = CrissCross.Reactive.WPF.UI.PickerType;
#else
using StandardBackButtonVisibility = CrissCross.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.WPF.UI.Converters;
using StandardPickerType = CrissCross.WPF.UI.PickerType;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BackButtonVisibilityToVisibilityConverter</c>.</summary>
public sealed class BackButtonVisibilityToVisibilityConverterTests
{
    /// <summary>The zero value used by numeric converter tests.</summary>
    private const double Zero = 0D;

    /// <summary>The one value used by numeric converter tests.</summary>
    private const double One = 1D;

    /// <summary>The two value used by numeric converter tests.</summary>
    private const double Two = 2D;

    /// <summary>The three value used by numeric converter tests.</summary>
    private const double Three = 3D;

    /// <summary>The four value used by numeric converter tests.</summary>
    private const double Four = 4D;

    /// <summary>The range upper bound used by numeric converter tests.</summary>
    private const double Ten = 10D;

    /// <summary>The expected mid-range parsed value.</summary>
    private const double FourPointFive = 4.5D;

    /// <summary>The zero integer used by integer converter tests.</summary>
    private const int IntegerZero = 0;

    /// <summary>The one integer used by integer converter tests.</summary>
    private const int IntegerOne = 1;

    /// <summary>The standard invalid converter input.</summary>
    private const string InvalidValue = "invalid";

    /// <summary>The unchanged geometry fallback value.</summary>
    private const string UnchangedValue = "unchanged";

    /// <summary>Verifies range, split-geometry, visibility, and picker converters preserve their contracts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutConverters_ClampAndProjectTypedValues()
    {
        await AssertRangeConvertersAsync();
        await AssertSplitGeometryConvertersAsync();
        await AssertVisibilityConvertersAsync();
        await AssertPickerConvertersAsync();
    }

    /// <summary>Verifies standard and reactive range converters clamp parsed values to their configured bounds.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task AssertRangeConvertersAsync()
    {
        var standardRange = new StandardConverters.RangeConstrainedDoubleToDoubleConverter { Min = Zero, Max = Ten };

        foreach (var converter in new IValueConverter[] { standardRange, })
        {
            await Assert.That(converter.Convert(Four, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(Four);
            await Assert.That(converter.ConvertBack("20", typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(Ten);
            await Assert.That(converter.ConvertBack("-2", typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(Zero);
            await Assert.That(converter.ConvertBack("4,5", typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(FourPointFive);
            await Assert.That(converter.ConvertBack(InvalidValue, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(DependencyProperty.UnsetValue);
            await Assert.That(() => converter.ConvertBack(null!, typeof(double), null!, CultureInfo.InvariantCulture)).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Verifies split converters project thickness and corner geometry for both UI variants.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task AssertSplitGeometryConvertersAsync()
    {
        IValueConverter[] leftThickness =
        [
            new StandardConverters.LeftSplitThicknessConverter(),
        ];
        IValueConverter[] rightThickness =
        [
            new StandardConverters.RightSplitThicknessConverter(),
        ];
        IValueConverter[] leftCorner =
        [
            new StandardConverters.LeftSplitCornerRadiusConverter(),
        ];
        IValueConverter[] rightCorner =
        [
            new StandardConverters.RightSplitCornerRadiusConverter(),
        ];
        var thickness = new Thickness(One, Two, Three, Four);
        var corner = new CornerRadius(One, Two, Three, Four);

        foreach (var converter in leftThickness)
        {
            var convertedThickness = converter.Convert(thickness, typeof(Thickness), null!, CultureInfo.InvariantCulture);
            await Assert.That(convertedThickness).IsEqualTo(new Thickness(One, Two, Zero, Four));
            await Assert.That(converter.Convert(UnchangedValue, typeof(Thickness), null!, CultureInfo.InvariantCulture)).IsEqualTo(UnchangedValue);
            await Assert.That(converter.ConvertBack(thickness, typeof(Thickness), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in rightThickness)
        {
            var convertedThickness = converter.Convert(thickness, typeof(Thickness), null!, CultureInfo.InvariantCulture);
            await Assert.That(convertedThickness).IsEqualTo(new Thickness(Zero, Two, Three, Four));
            await Assert.That(converter.Convert(UnchangedValue, typeof(Thickness), null!, CultureInfo.InvariantCulture)).IsEqualTo(UnchangedValue);
            await Assert.That(converter.ConvertBack(thickness, typeof(Thickness), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in leftCorner)
        {
            var convertedCorner = converter.Convert(corner, typeof(CornerRadius), null!, CultureInfo.InvariantCulture);
            await Assert.That(convertedCorner).IsEqualTo(new CornerRadius(One, Zero, Zero, Four));
            await Assert.That(converter.Convert(UnchangedValue, typeof(CornerRadius), null!, CultureInfo.InvariantCulture)).IsEqualTo(UnchangedValue);
            await Assert.That(converter.ConvertBack(corner, typeof(CornerRadius), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in rightCorner)
        {
            var convertedCorner = converter.Convert(corner, typeof(CornerRadius), null!, CultureInfo.InvariantCulture);
            await Assert.That(convertedCorner).IsEqualTo(new CornerRadius(Zero, Two, Three, Zero));
            await Assert.That(converter.Convert(UnchangedValue, typeof(CornerRadius), null!, CultureInfo.InvariantCulture)).IsEqualTo(UnchangedValue);
            await Assert.That(converter.ConvertBack(corner, typeof(CornerRadius), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }
    }

    /// <summary>Verifies back-button visibility conversion for both UI variants.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task AssertVisibilityConvertersAsync()
    {
        var standardVisibility = new StandardConverters.BackButtonVisibilityToVisibilityConverter();
        var standardCollapsed = standardVisibility.Convert(StandardBackButtonVisibility.Collapsed, typeof(Visibility), null!, CultureInfo.InvariantCulture);
        var standardVisible = standardVisibility.Convert(StandardBackButtonVisibility.Visible, typeof(Visibility), null!, CultureInfo.InvariantCulture);
        await Assert.That(standardCollapsed).IsEqualTo(Visibility.Collapsed);
        await Assert.That(standardVisible).IsEqualTo(Visibility.Visible);
        await Assert.That(standardVisibility.ConvertBack(Visibility.Visible, typeof(object), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
    }

    /// <summary>Verifies picker type conversion for both UI variants.</summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async Task AssertPickerConvertersAsync()
    {
        var standardPicker = new StandardConverters.PickerTypeToIntConverter();
        await Assert.That(standardPicker.Convert(StandardPickerType.HSL, typeof(int), null!, CultureInfo.InvariantCulture)).IsEqualTo(IntegerOne);
        var standardPickerType = standardPicker.ConvertBack(IntegerZero, typeof(StandardPickerType), null!, CultureInfo.InvariantCulture);
        await Assert.That(standardPickerType).IsEqualTo(StandardPickerType.HSV);
    }
}
