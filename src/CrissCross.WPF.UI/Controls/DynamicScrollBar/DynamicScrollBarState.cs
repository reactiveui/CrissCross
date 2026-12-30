// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="IsScrolling">The last observed scrolling state.</param>
/// <param name="IsInteracted">The last observed interaction state.</param>
internal readonly record struct DynamicScrollBarState(
    bool IsScrolling,
    bool IsInteracted);
