// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.WinUI.UI.Controls.Button;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>MarginSetter</c>.</summary>
public sealed class MarginSetterPropertyTests
{
    /// <summary>Verifies the attached Margin value is kept on the element it is set on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Margin_IsKeptOnTheElement() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            MarginSetter.MarginProperty,
            UiValues.Margin,
            MarginSetter.SetMargin,
            MarginSetter.GetMargin)).IsTrue();
}
