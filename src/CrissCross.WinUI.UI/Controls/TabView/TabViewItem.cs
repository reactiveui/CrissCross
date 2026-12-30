// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a single tab within a <see cref="TabView"/>.</summary>
[DebuggerDisplay("{Header?.ToString() ?? GetType().Name,nq}")]
public partial class TabViewItem : Microsoft.UI.Xaml.Controls.TabViewItem
{
    /// <summary>Initializes a new instance of the <see cref="TabViewItem"/> class.</summary>
    public TabViewItem()
    {
        if (DerivedControlStyles.IsSubclass(GetType(), typeof(TabViewItem)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(TabViewItem));
        }
    }
}
