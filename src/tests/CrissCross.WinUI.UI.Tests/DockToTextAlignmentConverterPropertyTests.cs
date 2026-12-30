// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Converters;
using Dock = CrissCross.Reactive.WinUI.UI.Controls.Dock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Converters;
using Dock = CrissCross.WinUI.UI.Controls.Dock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>DockToTextAlignmentConverter</c> does.</summary>
public sealed class DockToTextAlignmentConverterPropertyTests
{
    /// <summary>A dock converts to the side of the text it sits on, and back to the dock of that side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dock_ConvertsToAnAlignmentAndBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DockToTextAlignmentConverter(),
            Gen.Enum<Dock>(),
            static (converter, dock) =>
            {
                var expected = dock switch
                {
                    Dock.Left => TextAlignment.Left,
                    Dock.Right => TextAlignment.Right,
                    _ => TextAlignment.Center,
                };
                var back = dock switch
                {
                    Dock.Right => Dock.Right,
                    _ => Dock.Left,
                };
                var alignment = converter.Convert(dock, typeof(TextAlignment), null!, string.Empty);
                return Equals(alignment, expected)
                    && Equals(converter.ConvertBack(alignment, typeof(Dock), null!, string.Empty), back)
                    && Equals(converter.Convert("no dock", typeof(TextAlignment), null!, string.Empty), TextAlignment.Left)
                    && Equals(converter.ConvertBack("no alignment", typeof(Dock), null!, string.Empty), Dock.Left);
            })).IsTrue();
}
