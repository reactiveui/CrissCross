// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Contains application-bar input observers.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class AppBar
{
    /// <summary>Observes whether the pointer is over the application bar.</summary>
    private void ObservePointerState() => _ = EventSignal
            .From<MouseEventHandler, MouseEventArgs>(
                static handler => handler.Invoke,
                handler => BottomAppBar.MouseEnter += handler,
                handler => BottomAppBar.MouseEnter -= handler)
            .Select(static _ => true)
            .Merge(
                EventSignal
                    .From<MouseEventHandler, MouseEventArgs>(
                        static handler => handler.Invoke,
                        handler => BottomAppBar.MouseLeave += handler,
                        handler => BottomAppBar.MouseLeave -= handler)
                    .Select(static _ => false))
            .Subscribe(isOver => _state = _state with { MouseIsOverAppBar = isOver })
            .DisposeWith(_disposables);

    /// <summary>Registers window-level input and message listeners.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _ = sender;
        _ = e;
        _disposables.Clear();
        ObservePointerState();
        var parentWindow = Window.GetWindow(this);
        if (parentWindow is not null)
        {
            ObserveWindowPointer(parentWindow);
        }

        this.AppBarIsStickyListener(() => AppBarIsSticky, isSticky => AppBarIsSticky = isSticky);
        this.AppBarLeftListener(() => AppBarLeft);
        this.AppBarRightListener(() => AppBarRight);
        this.ShowAppBarListener(ShowAppBar);
        this.HideAppBarListener(HideAppBar);
    }

    /// <summary>Observes pointer input on the owning window.</summary>
    /// <param name="parentWindow">The owning window.</param>
    private void ObserveWindowPointer(Window parentWindow) => _ = EventSignal
            .From<MouseButtonEventHandler, MouseButtonEventArgs>(
                static handler => handler.Invoke,
                handler => parentWindow.PreviewMouseDown += handler,
                handler => parentWindow.PreviewMouseDown -= handler)
            .Subscribe(e => ApplyAppBarChange(
                AppBarInput.ForMouse(_state.MouseIsOverAppBar, _state.AppBarVisible, AppBarIsSticky, e.ButtonState, e.ChangedButton)))
            .DisposeWith(_disposables);
}
