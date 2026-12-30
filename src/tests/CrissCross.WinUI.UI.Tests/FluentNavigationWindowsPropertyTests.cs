// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks properties of the behaviour that the Fluent navigation windows share.</summary>
public sealed class FluentNavigationWindowsPropertyTests
{
    /// <summary>For any sequence of changes, each rise in activation is reported and each fall is published.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TryActivate_CountsTheEdges()
    {
        var window = OpenedWindows.Track(new HostingWindow());
        using var host = new ViewModelRoutedViewHost();
        await Assert.That(() => Gen.Bool.Array[0, 12].Sample(
            changes =>
            {
                using var deactivated = new Signal<Unit>();
                var published = 0;
                using var subscription = deactivated.Subscribe(_ => published++);

                // Registration is covered by its own test; it adds to a registry of the whole process.
                var state = new FluentNavigationWindowState { IsRegistered = true };
                var reported = 0;
                var rises = 0;
                var falls = 0;
                var last = false;
                foreach (var active in changes)
                {
                    rises += active && !last ? 1 : 0;
                    falls += !active && last ? 1 : 0;
                    last = active;
                    reported += FluentNavigationWindows.TryActivate(window, host, "unused", ref state, active, deactivated) ? 1 : 0;
                }

                return reported == rises && published == falls && state.IsActive == last;
            },
            iter: 50,
            threads: 1)).ThrowsNothing();
        window.Close();
    }

    /// <summary>A window that can have a navigation host.</summary>
    private sealed class HostingWindow : Microsoft.UI.Xaml.Window, ISetNavigation
    {
        /// <inheritdoc/>
        public string? Name => null;
    }
}
