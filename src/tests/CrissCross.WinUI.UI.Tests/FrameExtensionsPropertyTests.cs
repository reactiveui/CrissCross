// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Frame = Microsoft.UI.Xaml.Controls.Frame;
using FrameExtensions = CrissCross.Reactive.WinUI.UI.Extensions.FrameExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Frame = Microsoft.UI.Xaml.Controls.Frame;
using FrameExtensions = CrissCross.WinUI.UI.Extensions.FrameExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>FrameExtensions</c>.</summary>
public sealed class FrameExtensionsPropertyTests
{
    /// <summary>The back stack is emptied, and a missing frame is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CleanNavigation_EmptiesTheBackStack() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[0, 4],
            static (_, pages) =>
            {
                var frame = new Frame();
                for (var index = 0; index < pages; index++)
                {
                    frame.BackStack.Add(new(typeof(Microsoft.UI.Xaml.Controls.Page), null, null));
                }

                FrameExtensions.CleanNavigation(frame);
                FrameExtensions.CleanNavigation(null!);
                return frame.BackStack.Count == 0;
            })).IsTrue();
}
