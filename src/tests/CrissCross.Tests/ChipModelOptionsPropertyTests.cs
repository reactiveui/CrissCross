// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the chip options.</summary>
public sealed class ChipModelOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are given and start enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepTheirValues()
    {
        var inputs = Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Generators.OptionalCommand, Generators.OptionalCommand, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (selected, removable, enabled, remove, select) = input;
            var icon = new object();
            var options = new ChipModelOptions { IsSelected = selected, IsRemovable = removable, IsEnabled = enabled, Icon = icon, RemoveCommand = remove, SelectCommand = select };
            return options.IsSelected == selected
                && options.IsRemovable == removable
                && options.IsEnabled == enabled
                && ReferenceEquals(options.Icon, icon)
                && ReferenceEquals(options.RemoveCommand, remove)
                && ReferenceEquals(options.SelectCommand, select)
                && new ChipModelOptions() is { IsEnabled: true, IsSelected: false, IsRemovable: false, Icon: null, RemoveCommand: null, SelectCommand: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
