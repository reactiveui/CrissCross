// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Properties of <see cref="NavigationFormHosting"/>.</summary>
public sealed class NavigationFormHostingPropertyTests
{
    /// <summary>Verifies a rename keeps a non-blank name and otherwise falls back to the form's name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Rename_AnyNames_StoresTheNameAndNamesTheFrame() => await Assert.That(static () =>
        Gen.Select(TestGenerators.Names, Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char.AlphaNumeric, 1, 8]), Drawn.Of).Sample(
            static (hostName, formName) =>
            {
                using var form = new PlainHostForm { Name = formName };
                using var frame = NavigationFormHosting.CreateFrame();
                FormHostState state = new("Before", false);

                NavigationFormHosting.Rename(form, frame, ref state, hostName);

                var stored = string.IsNullOrWhiteSpace(hostName) ? null : hostName;
                var expected = stored ?? formName;
                var named = expected.Length == 0
                    ? frame.HostName.StartsWith("__crisscross_navhost_NavigationForm_", StringComparison.Ordinal)
                    : frame.HostName == expected;
                return named && state == new FormHostState(stored, false);
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies attaching adds the frame to the form, and registers it only outside a designer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Attach_AnyNamesAndModes_AddsTheFrame() => await Assert.That(static () =>
        Gen.Select(TestGenerators.Names, Gen.Bool, Drawn.Of).Sample(
            static (hostName, isDesignMode) =>
            {
                using var form = new PlainHostForm { Text = NavigationFormHosting.DefaultTitle, ClientSize = NavigationFormHosting.DefaultClientSize };
                var frame = NavigationFormHosting.CreateFrame();
                FormHostState state = new(hostName, false);

                NavigationFormHosting.Attach(form, frame, ref state, isDesignMode);

                return form.Controls.Contains(frame)
                    && state.HostName == frame.HostName
                    && state.IsRegistered != isDesignMode
                    && !string.IsNullOrWhiteSpace(frame.Name)
                    && (string.IsNullOrWhiteSpace(hostName) || frame.HostName == hostName);
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();
}
