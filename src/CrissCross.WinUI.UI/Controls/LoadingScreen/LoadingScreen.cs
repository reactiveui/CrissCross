// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Prestyled loading screen with <see cref="ProgressRing"/>.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class LoadingScreen : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="LoadingScreen"/> class.</summary>
    public LoadingScreen() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(LoadingScreen));
}
