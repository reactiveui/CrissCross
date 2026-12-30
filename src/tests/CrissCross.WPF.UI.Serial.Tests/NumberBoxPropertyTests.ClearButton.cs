// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the template command and clear button.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>A new box hides its clear button and has a command for its template buttons.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_PreparesTheTemplateButtons()
    {
        NumberBox box = new();
        await Assert.That(!box.ShowClearButton && box.TemplateButtonCommand is not null).IsTrue();
    }
}
