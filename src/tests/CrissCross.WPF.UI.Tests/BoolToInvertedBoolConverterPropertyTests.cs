// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks only false converts to true.</summary>
public sealed class BoolToInvertedBoolConverterPropertyTests
{
    /// <summary>Verifies the result is true only for false.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_IsTrueOnlyForFalse()
    {
        Gen.OneOf(Gen.Bool.Select(static x => (object)x), Gen.Int.Select(static x => (object)x), Gen.String.Select(static x => (object)x)).Sample(static value =>
        {
            var converter = new BoolToInvertedBoolConverter();
            return (bool)converter.Convert(value, typeof(bool), null!, CultureInfo.InvariantCulture) == value is false
                && converter.ConvertBack(value, typeof(bool), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
