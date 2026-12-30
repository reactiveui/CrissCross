// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ItemCommand</c>.</summary>
public sealed partial class ItemCommandPropertyTests
{
    /// <summary>Verifies the attached CommandName is read back from the element it was set on, and from no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandName_AttachedValueIsReadBack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CommandNameAttachedValueIsReadBackTargetAndOther(new AppBarToggleButton(), new AppBarToggleButton()),
            UiValues.Text.Null(),
            static (pair, value) =>
            {
                var before = ItemCommand.GetCommandName(pair.Other);
                ItemCommand.SetCommandName(pair.Target, value);
                return Equals(ItemCommand.GetCommandName(pair.Target), value) && Equals(ItemCommand.GetCommandName(pair.Other), before);
            })).IsTrue();
}
