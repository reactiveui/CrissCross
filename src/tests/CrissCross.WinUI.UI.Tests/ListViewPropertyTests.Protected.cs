// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using Base = CrissCross.Reactive.WinUI.UI.Controls.ListView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Base = CrissCross.WinUI.UI.Controls.ListView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the protected members of <c>ListView</c> that the framework calls.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>Each call gives a new container, so that two items never share one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetContainerForItemOverride_GivesANewContainerEachTime() =>
        await Assert.That(await UiProperty.Sample(
                    static () => new Probe(),
                    Gen.Int[2, 6],
                    static (probe, calls) =>
                    {
                        var made = new HashSet<object>(ReferenceEqualityComparer.Instance);
                        for (var i = 0; i < calls; i++)
                        {
                            _ = made.Add(probe.Container());
                        }

                        return made.Count == calls;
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
    private sealed partial class Probe : Base
    {
    /// <summary>Makes a container.</summary>
    /// <returns>The container.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Microsoft.UI.Xaml.DependencyObject Container() => GetContainerForItemOverride();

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
