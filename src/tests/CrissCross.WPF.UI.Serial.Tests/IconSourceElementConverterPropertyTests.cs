// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks values that are not icon sources pass through.</summary>
public sealed class IconSourceElementConverterPropertyTests
{
    /// <summary>Verifies other values are returned unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAnotherValue_ReturnsIt()
    {
        Gen.String.Sample(static text =>
        {
            var converter = new IconSourceElementConverter();
            return ReferenceEquals(converter.Convert(text, typeof(object), null!, CultureInfo.InvariantCulture), text)
                && ReferenceEquals(IconSourceElementConverter.ConvertToIconElement(null!, text), text)
                && converter.ConvertBack(text, typeof(object), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>An icon source element without a source is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AnElementWithoutASource_Throws()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            try
            {
                _ = new IconSourceElementConverter().Convert(new IconSourceElement(), typeof(object), null!, CultureInfo.InvariantCulture);
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }
    }
}
