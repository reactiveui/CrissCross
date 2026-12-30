// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using Base = CrissCross.Reactive.WinUI.UI.Controls.SegmentedControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Base = CrissCross.WinUI.UI.Controls.SegmentedControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the protected members of <c>SegmentedControl</c> that the framework calls.</summary>
public sealed partial class SegmentedControlPropertyTests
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

    /// <summary>Reaches the members that the framework calls.</summary>
    private sealed partial class Probe : Base
    {
    /// <summary>Makes a container.</summary>
    /// <returns>The container.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Microsoft.UI.Xaml.DependencyObject Container() => GetContainerForItemOverride();
    }
}
