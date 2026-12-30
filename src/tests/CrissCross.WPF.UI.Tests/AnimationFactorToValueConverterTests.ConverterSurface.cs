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

/// <summary>Checks <c>AnimationFactorToValueConverter</c>.</summary>
public sealed class AnimationFactorToValueConverterTests
{
    /// <summary>The zero value used by numeric converter tests.</summary>
    private const double Zero = 0D;

    /// <summary>The half value used by numeric converter tests.</summary>
    private const double Half = 0.5D;

    /// <summary>The expected negative animation output.</summary>
    private const double NegativeFive = -5D;

    /// <summary>The expected animation output.</summary>
    private const double Five = 5D;

    /// <summary>The first proportional input.</summary>
    private const double ProportionalInput = 10D;

    /// <summary>The second proportional input.</summary>
    private const double ProportionalMultiplier = 8D;

    /// <summary>The third proportional input.</summary>
    private const double ProportionalDivisor = 2D;

    /// <summary>The zero integer used by integer converter tests.</summary>
    private const int IntegerZero = 0;

    /// <summary>The one integer used by integer converter tests.</summary>
    private const int IntegerOne = 1;

    /// <summary>The two integer used by integer converter tests.</summary>
    private const int IntegerTwo = 2;

    /// <summary>The three integer used by integer converter tests.</summary>
    private const int IntegerThree = 3;

    /// <summary>The standard invalid converter input.</summary>
    private const string InvalidValue = "invalid";

    /// <summary>Provides the expected proportional conversion result.</summary>
    private const double ExpectedProportionalValue = 40D;

    /// <summary>Verifies multi-value converters cover valid, fallback, negative, and invalid-input branches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MultiValueConverters_HandleValidAndFallbackInputs()
    {
        IMultiValueConverter[] animation =
        [
            new StandardConverters.AnimationFactorToValueConverter(),
        ];
        IMultiValueConverter[] minimum =
        [
            new StandardConverters.MinConverter(),
        ];
        IMultiValueConverter[] proportional =
        [
            new StandardConverters.ProportialConverter(),
        ];

        foreach (var converter in animation)
        {
            await Assert.That(converter.Convert([ProportionalInput, Half], typeof(double), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(Five);
            await Assert.That(converter.Convert([ProportionalInput, Half], typeof(double), "negative", CultureInfo.InvariantCulture)).IsEqualTo(NegativeFive);
            await Assert.That(converter.Convert([InvalidValue, Half], typeof(double), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(Zero);
            await Assert.That(converter.Convert([ProportionalInput, InvalidValue], typeof(double), string.Empty, CultureInfo.InvariantCulture)).IsEqualTo(Zero);
            await Assert.That(converter.ConvertBack(Zero, [typeof(double)], null!, CultureInfo.InvariantCulture)).Contains(Binding.DoNothing);
        }

        foreach (var converter in minimum)
        {
            var minimumValue = converter.Convert([IntegerThree, IntegerOne, IntegerTwo], typeof(int), null!, CultureInfo.InvariantCulture);
            await Assert.That(minimumValue).IsEqualTo(IntegerOne);
            await Assert.That(() => converter.Convert([], typeof(int), null!, CultureInfo.InvariantCulture)).Throws<InvalidOperationException>();
            await Assert.That(converter.ConvertBack(IntegerZero, [typeof(int)], null!, CultureInfo.InvariantCulture)).Contains(Binding.DoNothing);
        }

        foreach (var converter in proportional)
        {
            var proportionalValue = converter.Convert([ProportionalInput, ProportionalMultiplier, ProportionalDivisor], typeof(double), null!, CultureInfo.InvariantCulture);
            var invalidFirstValue = converter.Convert([InvalidValue, ProportionalMultiplier, ProportionalDivisor], typeof(double), null!, CultureInfo.InvariantCulture);
            var invalidSecondValue = converter.Convert([ProportionalInput, InvalidValue, ProportionalDivisor], typeof(double), null!, CultureInfo.InvariantCulture);
            await Assert.That(proportionalValue).IsEqualTo(ExpectedProportionalValue);
            await Assert.That(invalidFirstValue).IsEqualTo(Zero);
            await Assert.That(invalidSecondValue).IsEqualTo(Zero);
            await Assert.That(converter.ConvertBack(IntegerZero, [typeof(double)], null!, CultureInfo.InvariantCulture)).Contains(Binding.DoNothing);
        }
    }
}
