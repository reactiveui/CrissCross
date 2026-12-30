// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks the activation hook of <see cref="NavigationWindow"/>.</summary>
public sealed partial class NavigationWindowPropertyTests
{
    /// <summary>The activation hook of a plain window changes nothing, however often it runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnActivated_OfAPlainWindow_ChangesNothing() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Int[1, 4],
            static count =>
            {
                using var window = new ActivationProbe();
                var name = window.NavigationFrame.HostName;
                var back = window.NavigateBackIsEnabled;
                for (var i = 0; i < count; i++)
                {
                    window.Raise();
                }

                return window.NavigationFrame.HostName == name && window.NavigateBackIsEnabled == back;
            },
            iterations: 10)).IsTrue();

    /// <summary>Makes the activation hook callable.</summary>
    private sealed class ActivationProbe : NavigationWindow
    {
        /// <summary>Runs the activation hook.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Raise() => OnActivated();
    }
}
