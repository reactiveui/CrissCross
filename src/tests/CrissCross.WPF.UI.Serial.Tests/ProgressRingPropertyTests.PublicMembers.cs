// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Protected member properties of <c>ProgressRing</c>.</summary>
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>Updating the angle, or the callback that does so, always gives the same angle for the same progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateProgressAngle_FollowsTheProgress()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Double[0, 100].Sample(
                static progress =>
                {
                    Probed ring = new() { Progress = progress };
                    var expected = ring.EngAngle;
                    ring.Update();
                    var updated = ring.EngAngle;
                    ring.Changed(new(ProgressRing.ProgressProperty, 0D, progress));
                    return updated.CompareTo(expected) == 0 && ring.EngAngle.CompareTo(expected) == 0;
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }

    /// <summary>A ring whose protected members the test can call.</summary>
    private sealed class Probed : ProgressRing
    {
        /// <summary>Updates the angle.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Update() => UpdateProgressAngle();

        /// <summary>Raises the property change callback.</summary>
        /// <param name="args">The change.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Changed(DependencyPropertyChangedEventArgs args) => PropertyChangedCallback(this, args);
    }
}
