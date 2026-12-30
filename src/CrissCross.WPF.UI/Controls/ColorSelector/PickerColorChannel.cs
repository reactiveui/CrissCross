// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>
/// One color of a picker that is kept both as a dependency property and as a notifiable color.
/// Each direction of the copy is guarded so that it does not copy straight back.
/// </summary>
/// <typeparam name="THost">The picker that holds the color.</typeparam>
/// <param name="Ensure">Creates the notifiable color when the picker has none.</param>
/// <param name="Notifiable">Gets the notifiable color.</param>
/// <param name="IgnoresProperty">Gets whether a change of the property is the picker's own write.</param>
/// <param name="GuardProperty">Sets whether the picker is writing the property.</param>
/// <param name="IgnoresNotifiable">Gets whether a change of the notifiable color is the picker's own write.</param>
/// <param name="GuardNotifiable">Sets whether the picker is writing the notifiable color.</param>
internal sealed record PickerColorChannel<THost>(
    Action<THost> Ensure,
    Func<THost, NotifyableColor> Notifiable,
    Func<THost, bool> IgnoresProperty,
    Action<THost, bool> GuardProperty,
    Func<THost, bool> IgnoresNotifiable,
    Action<THost, bool> GuardNotifiable)
    where THost : class, IColorPickerHost;
