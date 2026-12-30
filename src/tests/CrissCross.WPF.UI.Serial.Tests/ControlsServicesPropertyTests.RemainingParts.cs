// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CrissCross.Reactive.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.Menu;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
using CrissCross.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.WPF.UI.Styles.Controls.Menu;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ControlsServices</c>.</summary>
public sealed class ControlsServicesPropertyTests
{
    /// <summary>Verifies the services are reachable through their contracts and controls take a provider.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ServiceContracts_AreImplemented()
    {
        IContentDialogService[] dialogs = [new ContentDialogService()];
        INavigationService[] navigation = [new NavigationService(new Empty())];
        ISnackbarService[] snackbars = [new SnackbarService()];
        ITaskBarService[] taskBars = [new TaskBarService()];
        ControlsServices.Initialize(new Empty());
        var presenter = new ContentPresenter();
        dialogs[0].SetContentPresenter(presenter);
        await Assert.That(ReferenceEquals(dialogs[0].GetContentPresenter(), presenter) && navigation.Length == 1
            && snackbars[0].DefaultTimeOut > TimeSpan.Zero
            && taskBars[0].GetState(IntPtr.Zero) == TaskBarProgressState.None
            && ControlsServices.ControlsServiceProvider is Empty).IsTrue();
    }

    /// <summary>A provider with no services.</summary>
    private sealed class Empty : IServiceProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => null;
    }
}
