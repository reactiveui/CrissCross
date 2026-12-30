// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows status items and separators in one row, usually at the bottom of a window.</summary>
/// <remarks>Items with a right alignment stand at the right end. The last other item fills the space between.</remarks>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class StatusBar : ItemsControl
{
    /// <summary>Initializes a new instance of the <see cref="StatusBar"/> class.</summary>
    public StatusBar() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(StatusBar));

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item) => item is StatusBarItem or StatusBarSeparator;

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride() => new StatusBarItem();
}
