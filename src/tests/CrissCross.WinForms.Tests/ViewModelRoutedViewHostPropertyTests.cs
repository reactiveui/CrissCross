// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Property tests for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>Verifies the content property shows exactly the assigned control, filling the host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Content_ShowsOnlyTheAssignedControl() => await Assert.That(static () =>
        Gen.Int[-1, 2].Array[1, 8].Sample(
            static choices =>
            {
                using var host = new ViewModelRoutedViewHost();
                Control[] controls = [new Panel(), new Label(), new Button()];
                try
                {
                    foreach (var choice in choices)
                    {
                        var control = choice < 0 ? null : controls[choice];
                        host.Content = control;
                        if (!ReferenceEquals(host.Content, control)
                            || host.Controls.Count != (control is null ? 0 : 1)
                            || (control is not null && (!ReferenceEquals(host.Controls[0], control) || control.Dock != DockStyle.Fill)))
                        {
                            return false;
                        }
                    }

                    return true;
                }
                finally
                {
                    foreach (var control in controls)
                    {
                        control.Dispose();
                    }
                }
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the settable properties return the latest value in any order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Properties_ReturnTheLatestValue() => await Assert.That(static () =>
        Gen.Select(Gen.String, Gen.Bool.Nullable(), Gen.Bool.Nullable(), Gen.Bool, Drawn.Of).Array[1, 6].Sample(
            static changes =>
            {
                using var host = new ViewModelRoutedViewHost();
                var locator = new TestLocator();
                foreach (var (name, enabled, canGoBack, located) in changes)
                {
                    host.HostName = name;
                    host.NavigateBackIsEnabled = enabled;
                    host.CanNavigateBack = canGoBack;
                    host.ViewLocator = located ? locator : null;
                    if (host.HostName != name
                        || host.NavigateBackIsEnabled != enabled
                        || host.CanNavigateBack != canGoBack
                        || !ReferenceEquals(host.ViewLocator, located ? locator : null))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();
}
