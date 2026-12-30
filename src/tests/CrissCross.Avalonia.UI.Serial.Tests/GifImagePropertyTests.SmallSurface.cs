// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Reactive.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Reactive.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Reactive.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Reactive.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif
using static CrissCross.Avalonia.UI.Tests.SmallSurfacePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>GifImage</c>.</summary>
public sealed partial class GifImagePropertyTests
{
    /// <summary>Checks a gif keeps whether it animates and goes back to its first frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Gif_KeepsItsAnimationState()
    {
        Gen.Select(Gen.Int[0, 3], Gen.Int[0, 50], Drawn.Of).Array[0, 8].Sample(
            static steps =>
            {
                var gif = new GifImage();
                var isAnimating = false;
                var frame = 0;
                foreach (var (kind, next) in steps)
                {
                    gif.CurrentFrameIndex = next;
                    frame = next;
                    switch (kind)
                    {
                        case 0:
                            {
                                gif.StartAnimation();
                                isAnimating = true;
                                break;
                            }

                        case 1:
                            {
                                gif.StopAnimation();
                                isAnimating = false;
                                break;
                            }

                        case Pausing:
                            {
                                gif.PauseAnimation();
                                isAnimating = false;
                                break;
                            }

                        default:
                            {
                                gif.ResetAnimation();
                                isAnimating = false;
                                frame = 0;
                                break;
                            }
                    }

                    if (gif.IsAnimating != isAnimating || gif.CurrentFrameIndex != frame)
                    {
                        return false;
                    }
                }

                return gif.IsAnimating == isAnimating;
            },
            threads: 1);

        await Assert.That(new GifImage().IsAnimating).IsFalse();
    }
}
