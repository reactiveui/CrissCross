// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationThemeManager</c>.</summary>
public sealed class ApplicationThemeManagerPropertyTests
{
    /// <summary>The answer is the contrast setting of Windows, however often it is asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSystemHighContrast_FollowsWindows() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 4],
            static (_, times) =>
            {
                var expected = new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast;
                for (var i = 0; i < times; i++)
                {
                    if (ApplicationThemeManager.IsSystemHighContrast() != expected)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
