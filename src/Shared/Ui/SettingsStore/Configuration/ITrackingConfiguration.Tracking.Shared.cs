// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Defines how the settings store identifies an object and saves and restores its properties.</summary>
public partial interface ITrackingConfiguration
{
    /// <summary>Saves the tracked object when it raises an event.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="subscribe">Makes the event run the given action and returns what stops it.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration PersistOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
        where TTarget : class;

    /// <summary>Stops tracking when the tracked object raises an event.</summary>
    /// <typeparam name="TTarget">The tracked object type.</typeparam>
    /// <param name="eventName">The name of the event.</param>
    /// <param name="subscribe">Makes the event run the given action and returns what stops it.</param>
    /// <returns>This configuration.</returns>
    ITrackingConfiguration StopTrackingOn<TTarget>(string eventName, Func<TTarget, Action, IDisposable> subscribe)
        where TTarget : class;
}
