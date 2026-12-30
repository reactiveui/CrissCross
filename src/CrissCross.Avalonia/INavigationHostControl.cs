// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>A window or control that hosts routed navigation.</summary>
public interface INavigationHostControl : ISetNavigation, IUseNavigation
{
    /// <summary>Gets the name requests are routed by.</summary>
    new string? Name { get; }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    bool? NavigateBackIsEnabled { get; set; }

    /// <summary>Gets a stream that reports whether back navigation is possible, or <see langword="null"/> before there is a frame.</summary>
    IObservable<bool?>? CanNavigateBack { get; }

    /// <summary>Gets the frame that shows the views, or <see langword="null"/> before initialization.</summary>
    ViewModelRoutedViewHost? NavigationFrame { get; }
}
