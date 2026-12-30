// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>Checks how <c>Animator</c> draws what only the WinUI library accepts.</summary>
public sealed partial class AnimatorPropertyTests
{
    /// <summary>Verifies a color the table does not have leaves its pixel as it was, without an error.</summary>
    /// <param name="cached">Whether the frames are decoded up front.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Drawing_SkipsAColorOutsideTheTable(bool cached)
    {
        const byte Missing = 3;
        const int Two = 2;
        var builder = new GifBuilder().Header(1, 1, TwoColorTable).ColorTable(Two);
        _ = builder.Frame(GifFrameDisposalMethod.None, 0, [Missing]).Bytes(EndOfFile);
        await using var stream = builder.ToStream();
        using var animator = await ImageAnimator.CreateAsync(stream, new(1), new(), cached, ControlResourceLimits.Default);
        var errors = 0;
        animator.Error += (_, _) => errors++;
        await animator.ShowFirstFrameAsync();
        await Assert.That(errors).IsEqualTo(0);
    }
}
