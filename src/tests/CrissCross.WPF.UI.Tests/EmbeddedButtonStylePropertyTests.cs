// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of loading the style of a button.</summary>
public sealed partial class EmbeddedButtonStylePropertyTests
{
    /// <summary>The longest part of a name.</summary>
    private const int Longest = 6;

    /// <summary>The short name is what follows the last full stop.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortName_IsTheLastPart() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["ab."], 0, Longest], Gen.String[Gen.Char["ab"], 0, Longest], Drawn.Of).Sample(
            static (first, last) => EmbeddedButtonStyle.ShortName($"{first}.{last}") == last)).ThrowsNothing();
}
