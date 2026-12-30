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

/// <summary>Checks the less used members of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>A subclass can show the clear button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClearButton_CanBeSet()
    {
        Shown box = new();
        box.Show();
        await Assert.That(box.ShowClearButton).IsTrue();
    }

    /// <summary>A number box that can show its clear button.</summary>
    private sealed class Shown : NumberBox
    {
        /// <summary>Shows the clear button.</summary>
        internal void Show() => ShowClearButton = true;
    }
}
