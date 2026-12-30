// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The handlers that a modern window attaches to itself.</summary>
/// <param name="ActivationChanged">Colors the border.</param>
/// <param name="Activated">Follows the activation of the window.</param>
/// <param name="Closed">Releases the window after it closes.</param>
internal readonly record struct ModernWindowEvents(
    TypedEventHandler<object, WindowActivatedEventArgs> ActivationChanged,
    TypedEventHandler<object, WindowActivatedEventArgs> Activated,
    TypedEventHandler<object, WindowEventArgs> Closed);
