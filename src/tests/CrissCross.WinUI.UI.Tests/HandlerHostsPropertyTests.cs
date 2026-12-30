// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>HandlerHosts</c> compares any pair of names.</summary>
public sealed class HandlerHostsPropertyTests
{
    /// <summary>The longest name tried.</summary>
    private const int LongestName = 4;

    /// <summary>Verifies a listener is found exactly when the requested name is its name, ordinally.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasName_IsOrdinalEquality()
    {
        var names = Gen.String[Gen.Char['a', 'c'], 0, LongestName];
        await Assert.That(() => Gen.Select(names, names, Gen.Bool, Drawn.Of).Sample(static (name, other, same) =>
        {
            var requested = same ? new string([.. name]) : other;
            return HandlerHosts.HasName(new TestMessageListener { Name = name }, requested)
                == string.Equals(name, requested, StringComparison.Ordinal);
        })).ThrowsNothing();
    }
}
