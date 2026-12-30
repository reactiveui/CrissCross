// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ReactiveTreeItemHost</c>.</summary>
public sealed partial class ReactiveTreeItemHostPropertyTests
{
    /// <summary>Verifies Item keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Item_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new ReactiveTreeItemHost(),
            Gen.Const(static () => (ReactiveTreeItem)new TestTreeItem("node")).Null(),
            static (owner, value) => owner.Item = value,
            static owner => owner.Item)).IsTrue();
}
