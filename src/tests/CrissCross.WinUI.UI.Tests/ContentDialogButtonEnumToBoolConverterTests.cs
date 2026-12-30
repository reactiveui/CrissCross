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

/// <summary>Checks <c>ContentDialogButtonEnumToBoolConverter</c>.</summary>
public sealed class ContentDialogButtonEnumToBoolConverterTests
{
    /// <summary>The converter only reads, so the way back leaves the source alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfOneWayConverters_SetsNothing()
    {
        var seen = (new ContentDialogButtonEnumToBoolConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) == DependencyProperty.UnsetValue);

        await Assert.That(seen).IsTrue();
    }
}
