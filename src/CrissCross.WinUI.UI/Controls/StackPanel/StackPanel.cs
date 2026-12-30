// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Arranges its children in one row or one column.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.StackPanel" />
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class StackPanel : Microsoft.UI.Xaml.Controls.StackPanel
{
}
