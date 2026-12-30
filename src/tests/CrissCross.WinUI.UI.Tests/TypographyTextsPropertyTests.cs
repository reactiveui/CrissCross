// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using NativeText = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the values copied between elements.</summary>
public sealed class TypographyTextsPropertyTests
{
    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>Any local value reaches the target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyLocalValue_CopiesAnyValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ContentControl(),
            Gen.Double[1D, 200D],
            static (source, size) =>
            {
                source.FontSize = size;
                var target = new NativeText();
                TypographyTexts.CopyLocalValue(source, Control.FontSizeProperty, target, NativeText.FontSizeProperty);
                return Math.Abs(target.FontSize - size) < Tolerance;
            })).IsTrue();
}
