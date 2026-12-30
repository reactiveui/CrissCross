// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using NativeButton = System.Windows.Controls.Button;
using NativeTextBlock = System.Windows.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Registers factories for the framework pages the navigation tests show, which have no registration of their own.</summary>
internal static class TestPageRegistrations
{
    /// <summary>Registers the pages.</summary>
    /// <returns>The page types that were registered.</returns>
    internal static Type[] Register()
    {
        PageRegistrations.Register(static _ => new System.Windows.Controls.Border());
        PageRegistrations.Register(static _ => new NativeButton());
        PageRegistrations.Register(static _ => new Canvas());
        PageRegistrations.Register(static _ => new System.Windows.Controls.CheckBox());
        PageRegistrations.Register(static _ => new System.Windows.Controls.Grid());
        PageRegistrations.Register(static _ => new NativeTextBlock());
        PageRegistrations.Register(static _ => new UserControl());
        return
        [
            typeof(System.Windows.Controls.Border),
            typeof(NativeButton),
            typeof(Canvas),
            typeof(System.Windows.Controls.CheckBox),
            typeof(System.Windows.Controls.Grid),
            typeof(NativeTextBlock),
            typeof(UserControl),
        ];
    }

    /// <summary>Takes the registrations away again.</summary>
    /// <param name="pageTypes">What <see cref="Register"/> returned.</param>
    internal static void Unregister(Type[] pageTypes)
    {
        foreach (var pageType in pageTypes)
        {
            _ = PageRegistrations.Unregister(pageType);
        }
    }
}
