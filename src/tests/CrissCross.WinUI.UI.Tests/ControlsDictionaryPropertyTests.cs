// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ControlsDictionary = CrissCross.Reactive.WinUI.UI.Markup.ControlsDictionary;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ControlsDictionary = CrissCross.WinUI.UI.Markup.ControlsDictionary;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ControlsDictionary</c>.</summary>
public sealed class ControlsDictionaryPropertyTests
{
    /// <summary>Every new dictionary reads its resources from the same library file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_PointsEveryDictionaryAtTheSameFile() =>
        await Assert.That(static () => Gen.Int[1, 4].Sample(
                static count =>
                {
                    var first = new ControlsDictionary().Source;
                    for (var index = 1; index < count; index++)
                    {
                        if (new ControlsDictionary().Source != first)
                        {
                            return false;
                        }
                    }

                    return first is not null;
                },
                iter: 5,
                threads: 1)).ThrowsNothing();
}
