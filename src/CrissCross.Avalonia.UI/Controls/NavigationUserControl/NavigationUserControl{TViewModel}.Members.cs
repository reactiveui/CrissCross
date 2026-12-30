// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
using CoreViewModelRoutedViewHost = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
#else
using CoreViewModelRoutedViewHost = CrissCross.Avalonia.ViewModelRoutedViewHost;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationUserControl<TViewModel>
{
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == NavigateBackIsEnabledProperty && NavigationFrame is { } host)
        {
            host.NavigateBackIsEnabled = NavigateBackIsEnabled;
            return;
        }

        if (change.Property != ContentProperty)
        {
            return;
        }

        NavigationUserControlOperations.HandleContentChanged(this, NavigationFrame, ref _state, change.NewValue);
    }

    /// <summary>Removes and disposes the navigation frame. Only the first call has any effect.</summary>
    /// <param name="disposing">True to dispose managed resources; false to only mark the control as disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!NavigationUserControlOperations.BeginDispose(ref _disposedValue, disposing))
        {
            return;
        }

        var frame = NavigationFrame;
        NavigationFrame = null;
        NavigationUserControlOperations.Release(this, frame);
    }
}
