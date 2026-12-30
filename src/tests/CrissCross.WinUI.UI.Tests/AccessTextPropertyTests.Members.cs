// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using AccessText = CrissCross.Reactive.WinUI.UI.Controls.AccessText;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AccessText = CrissCross.WinUI.UI.Controls.AccessText;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>AccessText</c>.</summary>
public sealed partial class AccessTextPropertyTests
{
    /// <summary>The marked letter is the access key in upper case, and the marker is not shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTextChanged_TakesTheAccessKeyOutOfTheText() =>
        await Assert.That(await UiProperty.Sample(
            static () => new AccessText(),
            Gen.Select(Gen.String[Gen.Char['a', 'z'], 0, 4], Gen.Char['a', 'z'], Gen.String[Gen.Char['a', 'z'], 0, 4], Gen.Bool, Drawn.Of),
            static (access, input) =>
            {
                var (before, key, after, marked) = input;
                access.Text = before + (marked ? "_" : string.Empty) + key + after;
                return access.Text == before + key + after
                    && access.AccessKeyText == (marked ? char.ToUpperInvariant(key).ToString() : string.Empty);
            })).IsTrue();
}
