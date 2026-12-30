// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Markup;
#else
namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>The values that change after start up.</summary>
/// <param name="InDesignMode">Whether a designer hosts the process, or null until first asked.</param>
internal readonly record struct DesignState(bool? InDesignMode);
