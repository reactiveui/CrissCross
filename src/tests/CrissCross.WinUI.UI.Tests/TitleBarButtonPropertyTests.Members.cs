// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using TitleBarButton = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TitleBarButton = CrissCross.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TitleBarButton</c>.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>Each invocation clicks an enabled button once, and no pointer is over a button that is only invoked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvokeClickAndIsHovered_ClickWithoutAPointer() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[0, 4],
            static (_, times) =>
            {
                var button = new TitleBarButton();
                var clicks = 0;
                button.Click += (_, _) => clicks++;
                for (var index = 0; index < times; index++)
                {
                    button.InvokeClick();
                }

                return clicks == times && !button.IsHovered;
            })).IsTrue();
}
