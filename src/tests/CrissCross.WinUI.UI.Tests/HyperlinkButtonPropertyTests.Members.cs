// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using HyperlinkButton = CrissCross.Reactive.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using HyperlinkButton = CrissCross.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>HyperlinkButton</c>.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>A click opens nothing for an address that is not absolute.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_IgnoresAnAddressThatIsNotAbsolute() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.String[Gen.Char.AlphaNumeric, 0, 8],
            static (_, address) =>
            {
                var link = new ProbeLink { NavigateUri = address };
                link.PressIt();
                return link.NavigateUri == address;
            })).IsTrue();

    /// <summary>Exposes the protected method.</summary>
    private sealed class ProbeLink : HyperlinkButton
    {
        /// <summary>Clicks the link.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void PressIt() => OnClick();
    }
}
