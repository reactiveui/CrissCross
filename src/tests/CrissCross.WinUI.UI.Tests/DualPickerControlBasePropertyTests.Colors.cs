// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.DualPickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.DualPickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the colour members of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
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

    /// <summary>The second colour follows its state and its setting, and leaves the main colour alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondColorStateAndSecondaryColorAndSecondColor_FollowEachOther() =>
        await Assert.That(await PickerChecks.FollowsTheSecondColor(
            static () => new Subject(),
            Subject.SecondColorStateProperty,
            Subject.SecondaryColorProperty)).IsTrue();

    /// <summary>The hint colour follows its state and its setting, and can become the main colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintColorStateAndHintColorAndHintNotifyableColorAndUseHintColorAndSetMainColorFromHintColor_FollowEachOther() =>
        await Assert.That(await PickerChecks.FollowsTheHintColor(
            static () => new Subject(),
            Subject.HintColorStateProperty,
            Subject.HintColorProperty,
            Subject.UseHintColorProperty)).IsTrue();

    /// <summary>Each swap exchanges the two colours.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapColors_ExchangesTheColors() =>
        await Assert.That(await PickerChecks.SwapsTheColors(static () => new Subject())).IsTrue();
}
