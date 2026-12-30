// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>LocalImagePath</c>.</summary>
public sealed class LocalImagePathPropertyTests
{
    /// <summary>The longest name tried.</summary>
    private const int LongestName = 8;

    /// <summary>Checks a plain path is kept, and a network path or a web address is refused.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Get_KeepsOnlyLocalPaths() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, LongestName].Sample(static name => Every.One(
            string.Equals(LocalImagePath.Get(name), name, StringComparison.Ordinal),
            LocalImagePath.Get($@"\\{name}\share") is null,
            LocalImagePath.Get($"//{name}/share") is null,
            LocalImagePath.Get($"https://{name}.example/picture.png") is null,
            LocalImagePath.IsNetworkPath($@"  \\{name}"),
            !LocalImagePath.IsNetworkPath(name)))).ThrowsNothing();
}
