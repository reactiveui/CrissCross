// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Input;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="TitleBarPointer"/> against a plain model of a click.</summary>
public sealed class TitleBarPointerPropertyTests
{
    /// <summary>A release over the maximize region is a click only after a press there that the pointer did not leave.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clicks_FollowThePressAndRelease()
    {
        var kinds = Gen.OneOf(Gen.Const(NonClientRegionKind.Maximize), Gen.Enum<NonClientRegionKind>());
        Gen.Select(Gen.Int[0, 2], kinds, Gen.Bool, Drawn.Of).Array[0, 30].Sample(static steps =>
        {
            var state = new TitleBarRegionsState { AppliedInteractive = [] };
            bool? pressed = null;
            foreach (var (action, kind, maximized) in steps)
            {
                var onMaximize = kind == NonClientRegionKind.Maximize;
                bool? clicked = null;
                bool? expected = null;
                if (action == 0)
                {
                    state = TitleBarPointer.Pressed(in state, kind, maximized);
                    pressed = onMaximize ? maximized : null;
                }
                else if (action == 1)
                {
                    state = TitleBarPointer.Released(in state, kind, out clicked);
                    expected = onMaximize ? pressed : null;
                    pressed = onMaximize ? null : pressed;
                }
                else
                {
                    TitleBarPointer.Entered(in state, kind);
                    state = TitleBarPointer.Exited(in state, kind);
                    pressed = onMaximize ? null : pressed;
                }

                if (clicked != expected || state.WasMaximized != pressed)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(kinds).IsNotNull();
    }
}
