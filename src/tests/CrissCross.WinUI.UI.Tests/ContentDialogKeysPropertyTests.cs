// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ContentDialogKeys"/> over generated keys and buttons.</summary>
public sealed class ContentDialogKeysPropertyTests
{
    /// <summary>A button is pressed exactly once when there is one, and the answer says whether there was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Press_ClicksTheButtonThatTheKeyNames()
    {
        var keys = Gen.OneOf(Gen.Const(VirtualKey.Enter), Gen.Const(VirtualKey.Escape), Gen.Enum<VirtualKey>());
        Gen.Select(keys, Gen.Bool, Gen.Enum<ContentDialogButton>(), Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of)
            .Sample(static (key, handled, defaultButton, footer, primary, secondary) =>
            {
                var shown = defaultButton == ContentDialogButton.Close
                    || (defaultButton == ContentDialogButton.Primary && primary)
                    || (defaultButton == ContentDialogButton.Secondary && secondary);
                ContentDialogButton? expected = null;
                if (!handled && key == VirtualKey.Escape)
                {
                    expected = ContentDialogButton.Close;
                }
                else if (!handled && key == VirtualKey.Enter && footer && shown)
                {
                    expected = defaultButton;
                }

                List<ContentDialogButton> clicked = [];
                var button = ContentDialogKeys.ButtonFor(key, handled, defaultButton, new(footer, primary, secondary));
                var pressed = ContentDialogKeys.Press(button, clicked.Add);
                return button == expected
                    && pressed == (expected is not null)
                    && clicked.Count == (pressed ? 1 : 0)
                    && (!pressed || clicked[0] == expected);
            });

        await Assert.That(keys).IsNotNull();
    }
}
