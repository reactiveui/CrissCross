// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml;
using Button = CrissCross.WinUI.UI.Controls.Button;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>MessageBoxAsync</c>.</summary>
public sealed class MessageBoxAsyncPropertyTests
{
    /// <summary>Verifies Buttons reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new MessageBoxAsync(),
            MessageBoxAsync.ButtonsProperty,
            static owner => owner.Buttons)).IsTrue();
}
