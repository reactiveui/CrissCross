// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>IconSource</c>.</summary>
public sealed class IconSourcePropertyTests
{
    /// <summary>Checks a source keeps its foreground and hands it to the icon it creates.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ForegroundAndForegroundPropertyAndCreateIconElement_CarryTheBrush() =>
        await Assert.That(static () => Gen.UInt.Sample(
            static raw =>
            {
                var brush = new SolidColorBrush(Color.FromUInt32(raw));
                Painted source = new() { Foreground = brush };
                var icon = source.CreateIconElement();
                return ReferenceEquals(source.GetValue(IconSource.ForegroundProperty), brush) && ReferenceEquals(icon.Foreground, brush);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A source of a plain icon.</summary>
    [System.Diagnostics.DebuggerDisplay("Painted")]
    private sealed class Painted : IconSource
    {
        /// <inheritdoc/>
        public override IconElement CreateIconElement() => new() { Foreground = Foreground };
    }
}
