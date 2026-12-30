// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.System;
#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the keys that do not step a number.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>A key beside the step keys changes nothing.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(VirtualKey.Home)]
    [Arguments(VirtualKey.Left)]
    [Arguments(VirtualKey.Right)]
    [Arguments(VirtualKey.Print)]
    [Arguments(VirtualKey.A)]
    public async Task GetKeyStep_OtherKeys_DoNotStep(VirtualKey key) =>
        await Assert.That(NumberBox.GetKeyStep(key, 1D, 1D)).IsNull();
}
