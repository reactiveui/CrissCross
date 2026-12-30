// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a command in a menu, with an optional icon.</summary>
[DebuggerDisplay("{Text ?? GetType().Name,nq}")]
public partial class MenuItem : Microsoft.UI.Xaml.Controls.MenuFlyoutItem
{
    /// <summary>Initializes a new instance of the <see cref="MenuItem"/> class.</summary>
    public MenuItem()
    {
        if (DerivedControlStyles.IsSubclass(GetType(), typeof(MenuItem)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(MenuItem));
        }
    }
}
