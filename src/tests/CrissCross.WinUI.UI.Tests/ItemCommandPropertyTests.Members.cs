// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ItemCommand = CrissCross.Reactive.WinUI.UI.Controls.ItemCommand;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ItemCommand = CrissCross.WinUI.UI.Controls.ItemCommand;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ItemCommand</c>.</summary>
public sealed partial class ItemCommandPropertyTests
{
    /// <summary>The name set on a button is the value of the attached property, and buttons do not share it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandNameProperty_HoldsTheNameOfEachButton() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NativeButton(),
            Gen.String[Gen.Char.AlphaNumeric, 1, 12].Null(),
            static (button, name) =>
            {
                ItemCommand.SetCommandName(button, name);
                var other = new NativeButton();
                return Equals(button.GetValue(ItemCommand.CommandNameProperty), name)
                    && other.GetValue(ItemCommand.CommandNameProperty) is null;
            })).IsTrue();
}
