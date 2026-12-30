// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a row of menus. Its items are <see cref="MenuBarItem"/> elements.</summary>
[DebuggerDisplay("{GetType().Name,nq}, {Items.Count,nq} menus")]
public partial class Menu : Microsoft.UI.Xaml.Controls.MenuBar
{
    /// <summary>Initializes a new instance of the <see cref="Menu"/> class.</summary>
    public Menu()
    {
        if (DerivedControlStyles.IsSubclass(GetType(), typeof(Menu)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(Menu));
        }
    }
}
