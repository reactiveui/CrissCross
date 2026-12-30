// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="MinConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class MinConverterPropertyTests
{
    /// <summary>The largest size of a generated number.</summary>
    private const double Most = 100;

    /// <summary>Checks the smaller of the value and its limit is given, and what is not a number is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Convert_TakesTheSmaller()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.Select(Gen.Double[-Most, Most], Gen.Double[-Most, Most], Drawn.Of).Sample(
            (value, limit) => Math.Min(value, limit).Equals(MinConverter.Instance.Convert(value, typeof(double), limit, culture))
                && MinConverter.Instance.Convert(value, typeof(double), limit.ToString("R"), CultureInfo.CurrentCulture) is double,
            threads: 1);

        await Assert.That(MinConverter.Instance.Convert("x", typeof(double), 1D, culture)).IsEqualTo("x");
        await Assert.That(MinConverter.Instance.Convert(1D, typeof(double), "x", culture)).IsEqualTo(1D);
        await Assert.That(MinConverter.Instance.ConvertBack(1D, typeof(double), null, culture)).IsSameReferenceAs(BindingOperations.DoNothing);
    }
}
