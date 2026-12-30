// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.PickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.PickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the colour members of <c>PickerControlBase</c>.</summary>
public sealed partial class PickerControlBasePropertyTests
{
    /// <summary>The state, the selected colour, the channel model and the change event follow each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorStateAndSelectedColorAndColorAndColorChanged_FollowEachOther() =>
        await Assert.That(await PickerChecks.FollowsTheMainColor(
            static () => new Subject(),
            Subject.ColorStateProperty,
            Subject.SelectedColorProperty,
            Subject.ColorProperty)).IsTrue();

    /// <summary>A replaced channel model is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_KeepsAReplacement() =>
        await Assert.That(await PickerChecks.KeepsAReplacedModel(static () => new Subject())).IsTrue();
}
