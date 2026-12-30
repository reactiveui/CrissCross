// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>A registered property callback.</summary>
/// <param name="Owner">The object that holds the callback.</param>
/// <param name="Property">The property that is watched.</param>
/// <param name="Token">The token that removes the callback.</param>
internal readonly record struct PropertyRegistration(DependencyObject Owner, DependencyProperty Property, long Token);
