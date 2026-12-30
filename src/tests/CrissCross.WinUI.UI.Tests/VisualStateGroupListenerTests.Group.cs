// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>VisualStateGroupListener</c>.</summary>
public sealed partial class VisualStateGroupListenerTests
{
    /// <summary>The attached listener of a visual state group needs a group.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task VisualStateGroupListener_WithoutAGroup_IsRefused()
    {
        await Assert.That(static () => VisualStateGroupListener.GetListener(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => VisualStateGroupListener.SetListener(null!, null)).Throws<ArgumentNullException>();
    }
}
