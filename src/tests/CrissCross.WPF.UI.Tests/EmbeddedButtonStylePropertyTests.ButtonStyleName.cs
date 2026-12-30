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

/// <summary>Checks <c>EmbeddedButtonStyle</c>.</summary>
public sealed partial class EmbeddedButtonStylePropertyTests
{
    /// <summary>Verifies only the part after the last dot names the style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortName_DropsTheNamespace()
    {
        var word = Gen.Char['a', 'z'].Array[1, 8].Select(static letters => new string(letters));
        Gen.Select(word.Array[0, 4], word, Drawn.Of).Sample(static (spaces, name) =>
            EmbeddedButtonStyle.ShortName(string.Join(".", [.. spaces, name])) == name);
        await Task.CompletedTask;
    }
}
