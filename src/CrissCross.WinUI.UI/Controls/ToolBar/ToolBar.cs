// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a row of commands and moves those without space to an overflow menu.</summary>
[DebuggerDisplay("{GetType().Name,nq}, {PrimaryCommands.Count,nq} commands")]
public partial class ToolBar : Microsoft.UI.Xaml.Controls.CommandBar
{
    /// <summary>Initializes a new instance of the <see cref="ToolBar"/> class.</summary>
    public ToolBar()
    {
        if (DerivedControlStyles.IsSubclass(GetType(), typeof(ToolBar)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(ToolBar));
        }
    }
}
