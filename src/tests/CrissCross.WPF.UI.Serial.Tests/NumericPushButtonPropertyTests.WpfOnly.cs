// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>Verifies the error hides itself after being shown, every time it is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorVisible_HidesAgainEachTimeItIsShown()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int Times = 2;

            // The button makes its timers when it is initialized, as it is once it joins a window.
            // Showing an error before then has no timer to start.
            var button = new NumericPushButton { ErrorVisible = Visibility.Visible };
            button.ErrorVisible = Visibility.Hidden;
            button.BeginInit();
            button.EndInit();
            for (var time = 0; time < Times; time++)
            {
                button.ErrorVisible = Visibility.Visible;
                if (!await UiWait.Until(button, () => button.ErrorVisible == Visibility.Collapsed, NumericPushButton.ErrorVisibleProperty))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
