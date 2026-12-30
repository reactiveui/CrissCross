// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters;
#else
using CrissCross.WPF.UI.Controls.Gauges.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the offset moves the image down.</summary>
public sealed class ImageOffsetConverterPropertyTests
{
    /// <summary>Verifies the transform moves down by the offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_MovesDownByTheOffset()
    {
        Gen.Double[-1e6, 1e6].Sample(static offset =>
        {
            var converter = new ImageOffsetConverter();
            var transform = (TranslateTransform)converter.Convert(offset, typeof(Transform), null!, CultureInfo.InvariantCulture);
            return DoubleComparison.AreClose(transform.Y, offset) && DoubleComparison.AreClose((double)converter.ConvertBack(offset, typeof(double), null!, CultureInfo.InvariantCulture), offset);
        });

        await Task.CompletedTask;
    }
}
