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

/// <summary>Property tests for <see cref="NavigationForm"/>.</summary>
public sealed partial class NavigationFormPropertyTests
{
    /// <summary>Verifies a new form and its frame agree on their defaults whatever the form is called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Constructor_FrameMatchesFormDefaults() => await Assert.That(static () =>
        Gen.OneOf(Gen.Const(string.Empty), Gen.String[Gen.Char.AlphaNumeric, 1, 8]).Sample(
            static formName =>
            {
                using var form = new NavigationForm { Name = formName };
                var frame = form.NavigationFrame;
                return ReferenceEquals(frame, form.NavigationFrame)
                    && form.NavigateBackIsEnabled
                    && frame.NavigateBackIsEnabled == true
                    && form.NavigationFrameDock == DockStyle.Fill
                    && frame.Dock == DockStyle.Fill
                    && form.HostName == formName
                    && frame.HostName.Length == 0
                    && form.Controls.Count == 0;
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();
}
