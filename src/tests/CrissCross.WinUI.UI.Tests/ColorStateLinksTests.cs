// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;

#if REACTIVE_SHIM
using Links = CrissCross.Reactive.WinUI.UI.ColorStateLinks;
using Picker = CrissCross.Reactive.WinUI.UI.PickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Links = CrissCross.WinUI.UI.ColorStateLinks;
using Picker = CrissCross.WinUI.UI.PickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ColorStateLinks</c>.</summary>
public sealed class ColorStateLinksTests
{
    /// <summary>The second picker takes the color of the first, and then each follows the other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_TwoPickers_KeepsThemEqual()
    {
        var source = new Picker { SelectedColor = Colors.Red };
        var target = new Picker();
        var links = new Links();

        links.Add(source, Picker.ColorStateProperty, target, Picker.ColorStateProperty);
        var copied = target.SelectedColor;
        source.SelectedColor = Colors.Blue;
        var forward = target.SelectedColor;
        target.SelectedColor = Colors.Lime;

        await Assert.That(copied).IsEqualTo(Colors.Red);
        await Assert.That(forward).IsEqualTo(Colors.Blue);
        await Assert.That(source.SelectedColor).IsEqualTo(Colors.Lime);
    }

    /// <summary>Cleared links leave each picker alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clear_Linked_StopsFollowing()
    {
        var source = new Picker { SelectedColor = Colors.Red };
        var target = new Picker();
        var links = new Links();
        links.Add(source, Picker.ColorStateProperty, target, Picker.ColorStateProperty);

        links.Clear();
        source.SelectedColor = Colors.Blue;
        var followed = target.SelectedColor;
        target.SelectedColor = Colors.Lime;

        await Assert.That(followed).IsEqualTo(Colors.Red);
        await Assert.That(source.SelectedColor).IsEqualTo(Colors.Blue);
    }

    /// <summary>A part that the template lacks links nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_WithoutATarget_LeavesTheSource()
    {
        var source = new Picker { SelectedColor = Colors.Red };
        var links = new Links();

        links.Add(source, Picker.ColorStateProperty, null, Picker.ColorStateProperty);
        links.Clear();

        await Assert.That(source.SelectedColor).IsEqualTo(Colors.Red);
    }
}
