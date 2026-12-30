// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Interop;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.TaskBar;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Interop;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Interop;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.TaskBar;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Interop;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.TaskBar;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TaskBarService</c> and <c>TaskBarProgress</c>.</summary>
public sealed class TaskBarServicePropertyTests
{
    /// <summary>Verifies missing windows and handles are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_WithoutAWindow_ReturnFalse()
    {
        var service = new TaskBarService();
        const TaskBarProgressState State = TaskBarProgressState.Normal;
        Window? none = null;
        var zero = IntPtr.Zero;
        bool[] answers =
        [
            service.SetState(none, State),
            service.SetState(zero, State),
            service.SetValue(none, State, 1, 1),
            service.SetValue(none, 1, 1),
            service.SetValue(zero, State, 1, 1),
            service.SetValue(zero, 1, 1),
            TaskBarProgress.SetState(none, State),
            TaskBarProgress.SetState(zero, State),
            TaskBarProgress.SetValue(none, State, 1, 1),
            TaskBarProgress.SetValue(zero, State, 1, 1),
            TaskBarProgress.SetValue(zero, State, -1),
            TaskBarProgress.SetValue(zero, State, int.MaxValue),
        ];
        await Assert.That(Array.TrueForAll(answers, static answer => !answer)
            && service.GetState(none) == TaskBarProgressState.None
            && service.GetState(zero) == TaskBarProgressState.None).IsTrue();
    }
}
