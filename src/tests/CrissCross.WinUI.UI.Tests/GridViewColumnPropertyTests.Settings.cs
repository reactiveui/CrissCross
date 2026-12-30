// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Data;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>GridViewColumn</c>.</summary>
public sealed partial class GridViewColumnPropertyTests
{
    /// <summary>Verifies DisplayMemberBinding keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayMemberBinding_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new GridViewColumn(),
            Gen.Const(static () => new Binding()).Null(),
            static (owner, value) => owner.DisplayMemberBinding = value,
            static owner => owner.DisplayMemberBinding)).IsTrue();
}
