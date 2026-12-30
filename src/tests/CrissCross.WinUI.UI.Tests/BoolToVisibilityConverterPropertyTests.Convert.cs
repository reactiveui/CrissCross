// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>BoolToVisibilityConverter</c> does.</summary>
public sealed partial class BoolToVisibilityConverterPropertyTests
{
    /// <summary>A true value shows an element and a false value hides it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Flag_GivesTheVisibility() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BoolToVisibilityConverter(),
            Gen.Bool,
            static (converter, value) => Equals(
                converter.Convert(value, typeof(Visibility), null!, string.Empty),
                value ? Visibility.Visible : Visibility.Collapsed))).IsTrue();
}
