// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a command name on an element that is no button.</summary>
public sealed partial class ItemCommandTests
{
    /// <summary>Markup can put the name on any element, which then keeps it and does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandName_OnAnElementThatIsNoButton_IsOnlyKept()
    {
        var border = new Microsoft.UI.Xaml.Controls.Border();

        border.SetValue(ItemCommand.CommandNameProperty, "RemoveFilterCommand");

        await Assert.That((string)border.GetValue(ItemCommand.CommandNameProperty)).IsEqualTo("RemoveFilterCommand");
    }
}
