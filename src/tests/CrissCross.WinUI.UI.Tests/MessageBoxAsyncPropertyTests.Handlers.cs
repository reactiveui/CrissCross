// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using MessageBoxAsync = CrissCross.Reactive.WinUI.UI.MessageBoxAsync;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using MessageBoxAsync = CrissCross.WinUI.UI.MessageBoxAsync;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>MessageBoxAsync</c>.</summary>
public sealed partial class MessageBoxAsyncPropertyTests
{
    /// <summary>A tap outside an idle message is used up and does no harm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DismissFromOutside_UsesTheTap() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 3],
            static (_, times) =>
            {
                var box = new MessageBoxAsync();
                var used = true;
                for (var index = 0; index < times; index++)
                {
                    used &= MessageBoxAsync.DismissFromOutside(box);
                }

                return used;
            })).IsTrue();
}
