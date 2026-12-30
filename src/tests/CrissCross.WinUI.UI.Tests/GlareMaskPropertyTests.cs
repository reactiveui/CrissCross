// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>GlareMask</c>.</summary>
public sealed class GlareMaskPropertyTests
{
    /// <summary>A mask multiplies the alpha of the color under it and keeps its channels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_MultipliesTheAlphas() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of),
            static (_, value) =>
            {
                var (alpha, red, mask) = value;
                var brush = new SolidColorBrush(Color.FromArgb(alpha, red, 0, 0));
                var masked = (SolidColorBrush)GlareMask.Apply(brush, new SolidColorBrush(Color.FromArgb(mask, 0, 0, 0)))!;
                return masked.Color.R == red
                    && masked.Color.A == (byte)Math.Round((double)alpha * mask / byte.MaxValue)
                    && ReferenceEquals(GlareMask.Apply(brush, null), brush);
            })).IsTrue();
}
