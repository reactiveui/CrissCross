// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.Anchor;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.Anchor;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a click on <c>Anchor</c>.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>A click on an address that is not absolute starts nothing and leaves the address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_WithARelativeAddress_DoesNothing() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ClickProbe(),
            Gen.Char['a', 'z'].Array[0, 12],
            static (anchor, letters) =>
            {
                var address = new string(letters);
                anchor.NavigateUri = address;
                anchor.Follow();
                return anchor.NavigateUri == address;
            })).IsTrue();

    /// <summary>Reaches the click.</summary>
    private sealed class ClickProbe : Subject
    {
        /// <summary>Clicks the anchor.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Follow() => OnClick();
    }
}
