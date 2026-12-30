// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Microsoft.UI.Xaml.Media;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.TaskBar;
using Microsoft.UI.Xaml.Media;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Hardware;
using CrissCross.Reactive.WPF.UI.TaskBar;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Hardware;
using CrissCross.WPF.UI.TaskBar;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TaskBarProgressState</c>.</summary>
public sealed class TaskBarProgressStateTests
{
    /// <summary>The taskbar progress none flag value.</summary>
    private const int TaskBarProgressNoneValue = 0;

    /// <summary>The taskbar progress indeterminate flag value.</summary>
    private const int TaskBarProgressIndeterminateValue = 1;

    /// <summary>The taskbar progress normal flag value.</summary>
    private const int TaskBarProgressNormalValue = 2;

    /// <summary>The taskbar progress error flag value.</summary>
    private const int TaskBarProgressErrorValue = 4;

    /// <summary>The taskbar progress paused flag value.</summary>
    private const int TaskBarProgressPausedValue = 8;

    /// <summary>Verifies taskbar progress state values preserve Windows flag-compatible semantics.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TaskBarProgressState_UsesWindowsFlagCompatibleValues()
    {
        await Assert.That(typeof(TaskBarProgressState).IsDefined(typeof(FlagsAttribute), inherit: false)).IsTrue();
        await Assert.That(GetTaskBarProgressValue(TaskBarProgressState.None)).IsEqualTo(TaskBarProgressNoneValue);
        await Assert.That(GetTaskBarProgressValue(TaskBarProgressState.Indeterminate)).IsEqualTo(TaskBarProgressIndeterminateValue);
        await Assert.That(GetTaskBarProgressValue(TaskBarProgressState.Normal)).IsEqualTo(TaskBarProgressNormalValue);
        await Assert.That(GetTaskBarProgressValue(TaskBarProgressState.Error)).IsEqualTo(TaskBarProgressErrorValue);
        await Assert.That(GetTaskBarProgressValue(TaskBarProgressState.Paused)).IsEqualTo(TaskBarProgressPausedValue);
    }

    /// <summary>Gets the integer value for a taskbar progress state through the public enum surface.</summary>
    /// <param name="expectedState">The state to locate.</param>
    /// <returns>The integer value for the matching state.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The enum does not define the requested state.</exception>
    private static int GetTaskBarProgressValue(TaskBarProgressState expectedState)
    {
        foreach (var state in Enum.GetValues<TaskBarProgressState>())
        {
            if (state == expectedState)
            {
                return (int)state;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(expectedState), expectedState, "State was not defined.");
    }
}
