// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>IconSourceElement</c>.</summary>
public sealed partial class IconSourceElementPropertyTests
{
    /// <summary>Checks the element makes an icon from the source it holds, with the colour of the source.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task IconSourceProperty_DecidesTheIconMade() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                SymbolSource source = new() { Foreground = Registration.Brush(pick) };
                IconSourceElement element = new() { IconSource = source };
                var held = ReferenceEquals(element.GetValue(IconSourceElement.IconSourceProperty), source)
                    && ReferenceEquals(source.GetValue(IconSource.ForegroundProperty), source.Foreground);
                var made = element.CreateIconElement() is SymbolIcon;
                element.IconSource = null;
                return held && made && element.CreateIconElement() is null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A source of symbol icons.</summary>
    [System.Diagnostics.DebuggerDisplay("SymbolSource: {Foreground}")]
    private sealed class SymbolSource : IconSource
    {
        /// <inheritdoc/>
        public override IIconElement CreateIconElement() => new SymbolIcon();
    }
}
