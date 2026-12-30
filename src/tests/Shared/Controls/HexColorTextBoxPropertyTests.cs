// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml.Media;
using TextBox = CrissCross.Reactive.WinUI.UI.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml.Media;
using TextBox = CrissCross.WinUI.UI.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>HexColorTextBox</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class HexColorTextBoxPropertyTests
#else
public sealed partial class HexColorTextBoxPropertyTests
#endif
{
    /// <summary>Verifies ShowAlpha keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new HexColorTextBox(),
            HexColorTextBox.ShowAlphaProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowAlpha = value,
            static owner => owner.ShowAlpha)).IsTrue();
}
