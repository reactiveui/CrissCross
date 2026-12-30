// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="LinkLaunching"/> over generated links.</summary>
public sealed class LinkLaunchingPropertyTests
{
    /// <summary>The launcher gets the link once, and its answer is the answer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenAsync_GivesTheLaunchersAnswer()
    {
        var holds = false;
        await Gen.Select(Gen.Int[0, int.MaxValue], Gen.Bool, Drawn.Of).SampleAsync(async (number, opened) =>
        {
            var link = new Uri($"https://example.com/{number}");
            List<Uri> asked = [];
            var answer = await LinkLaunching.OpenAsync(
                link,
                uri =>
                {
                    asked.Add(uri);
                    return Task.FromResult(opened);
                });
            return answer == opened && asked.Count == 1 && asked[0] == link;
        });
        holds = true;

        await Assert.That(holds).IsTrue();
    }
}
