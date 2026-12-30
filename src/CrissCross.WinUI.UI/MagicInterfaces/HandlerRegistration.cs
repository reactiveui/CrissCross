// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The handler of a host.</summary>
/// <typeparam name="T">The type of the handler.</typeparam>
/// <param name="Host">The host.</param>
/// <param name="Handler">The handler.</param>
/// <param name="Release">The action that releases the registration, or null.</param>
internal readonly record struct HandlerRegistration<T>(object Host, T Handler, Action? Release)
    where T : class;
