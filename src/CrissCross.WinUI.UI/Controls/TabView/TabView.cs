// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Displays a set of tabs and the content of the selected tab. Users can rearrange, open and close tabs.</summary>
[DebuggerDisplay("{GetType().Name,nq}, {TabItems.Count,nq} tabs")]
public partial class TabView : Microsoft.UI.Xaml.Controls.TabView
{
    /// <summary>Initializes a new instance of the <see cref="TabView"/> class.</summary>
    public TabView()
    {
        if (DerivedControlStyles.IsSubclass(GetType(), typeof(TabView)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(TabView));
        }
    }
}
