// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>TitleBarButton</c> follows the pointer.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>The button is hovered after the pointer entered, until it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerEnteredAndOnPointerExited_SetTheHover() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PointerProbe(),
            Gen.Bool.Array[1, 8],
            static (button, reports) =>
            {
                foreach (var report in reports)
                {
                    button.Report(report);
                    if (button.IsHovered != report)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Reports the pointer, without event data.</summary>
    private sealed class PointerProbe : Subject
    {
        /// <summary>Reports that the pointer entered or left.</summary>
        /// <param name="over">True when it entered.</param>
        internal void Report(bool over)
        {
            if (over)
            {
                OnPointerEntered(null!);
            }
            else
            {
                OnPointerExited(null!);
            }
        }
    }
}
