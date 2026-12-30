// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="IconSourceElementConverter"/>.</summary>
public sealed class IconSourceElementConverterTests
{
    /// <summary>A value that is not an icon source passes through.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("icon")]
    [Arguments(null)]
    public async Task Convert_KeepsAnotherValue(object? value)
    {
        await Assert.That(new IconSourceElementConverter().Convert(value!, typeof(object), string.Empty, string.Empty)).IsSameReferenceAs(value);
        await Assert.That(IconSourceElementConverter.ConvertToIconElement(null!, value!)).IsSameReferenceAs(value);
    }

    /// <summary>A converter given a value of another kind says so or passes it on.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OtherValues_ArePassedOnOrRefused()
    {
        const string sample = "Sample";
        var icons = new IconSourceElementConverter();
        var passed = icons.Convert(sample, typeof(object), null!, string.Empty);
        var made = IconSourceElementConverter.ConvertToIconElement(null!, new Microsoft.UI.Xaml.Controls.IconSourceElement { IconSource = new Microsoft.UI.Xaml.Controls.FontIconSource() });
        var refused = false;
        try
        {
            _ = icons.Convert(new Microsoft.UI.Xaml.Controls.IconSourceElement(), typeof(object), null!, string.Empty);
        }
        catch (ArgumentException)
        {
            refused = true;
        }

        var seen = ($"{passed} {made is not null} {refused}");

        await Assert.That(seen).IsEqualTo("Sample True True");
    }

    /// <summary>The converter only reads, so the way back leaves the source alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfOneWayConverters_SetsNothing()
    {
        var seen = (new IconSourceElementConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) == DependencyProperty.UnsetValue);

        await Assert.That(seen).IsTrue();
    }
}
