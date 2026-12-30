// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using Base = CrissCross.Reactive.WinUI.UI.ColorDisplay;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Base = CrissCross.WinUI.UI.ColorDisplay;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the protected members of <c>ColorDisplay</c> that the framework calls.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>ArrangeOverride answers every finite size with a finite size that is not negative, as the layout system requires.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrangeOverride_GivesAFiniteSize() =>
        await Assert.That(await UiProperty.Sample(
                            static () => new Probe(),
                            Gen.Select(
                                Gen.Int[0, 800],
                                Gen.Int[0, 800],
                                static (firstNumber, secondNumber) => new WidthAndHeight(firstNumber, secondNumber)),
                            static (probe, input) =>
                    {
                        var size = probe.Arranged(new(input.Width, input.Height));
                        return double.IsFinite(size.Width) && double.IsFinite(size.Height) && size.Width >= 0 && size.Height >= 0;
                    })).IsTrue();

    /// <summary>MeasureOverride answers every finite size with a finite size that is not negative, as the layout system requires.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverride_GivesAFiniteSize() =>
        await Assert.That(await UiProperty.Sample(
                            static () => new Probe(),
                            Gen.Select(
                                Gen.Int[0, 800],
                                Gen.Int[0, 800],
                                static (firstNumber, secondNumber) => new WidthAndHeight(firstNumber, secondNumber)),
                            static (probe, input) =>
                    {
                        var size = probe.Measured(new(input.Width, input.Height));
                        return double.IsFinite(size.Width) && double.IsFinite(size.Height) && size.Width >= 0 && size.Height >= 0;
                    })).IsTrue();

    /// <summary>Applying the template again, any number of times, throws nothing and leaves the settings as they were.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_KeepsTheSettings() =>
        await Assert.That(await UiProperty.Sample(
                    static () => new Probe(),
                    Gen.Select(Gen.Int[1, 4], Gen.Int[0, 500], UiValues.Flag, Drawn.Of),
                    static (probe, input) =>
                    {
                        var (times, width, tagged) = input;
                        var tag = tagged ? new object() : null;
                        probe.Width = width;
                        probe.Tag = tag;
                        var refusals = 0;
                        for (var i = 0; i < times; i++)
                        {
                            refusals += probe.RefusesTemplate() ? 1 : 0;
                        }

                        return refusals == 0 && DoubleComparison.AreClose(probe.Width, width) && ReferenceEquals(probe.Tag, tag);
                    })).IsTrue();

    /// <summary>Reaches the members that the framework calls.</summary>
    private sealed class Probe : Base
    {
    /// <summary>Runs the arrange pass.</summary>
    /// <param name="size">The size offered.</param>
    /// <returns>The size answered.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Windows.Foundation.Size Arranged(Windows.Foundation.Size size) => ArrangeOverride(size);

    /// <summary>Runs the measure pass.</summary>
    /// <param name="size">The size offered.</param>
    /// <returns>The size answered.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Windows.Foundation.Size Measured(Windows.Foundation.Size size) => MeasureOverride(size);

    /// <summary>Applies the template as the framework would.</summary>
    /// <returns>True when a missing part is refused.</returns>
    internal bool RefusesTemplate()
    {
        try
        {
            OnApplyTemplate();
            return false;
        }
        catch (ArgumentNullException)
        {
            return true;
        }
    }
    }
}
