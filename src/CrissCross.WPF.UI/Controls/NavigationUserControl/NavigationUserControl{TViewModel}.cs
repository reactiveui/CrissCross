// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A NavigationUserControl with a strongly-typed ViewModel, wired for ReactiveUI activation.</summary>
/// <typeparam name="TViewModel">The view model type.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
[System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763.0")]
public partial class NavigationUserControl<TViewModel> : NavigationUserControl, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
}
