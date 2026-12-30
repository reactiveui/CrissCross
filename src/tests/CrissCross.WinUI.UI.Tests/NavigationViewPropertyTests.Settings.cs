// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Verifies the attached HeaderContent is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderContent_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TargetAndOther(new Canvas(), new Canvas()),
            UiValues.Content.Null(),
            static (pair, value) =>
            {
                var before = NavigationView.GetHeaderContent(pair.Other);
                NavigationView.SetHeaderContent(pair.Target, value);
                return Equals(NavigationView.GetHeaderContent(pair.Target), value) && Equals(NavigationView.GetHeaderContent(pair.Other), before);
            })).IsTrue();
}
