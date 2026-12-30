// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>GridView</c>.</summary>
public sealed class GridViewPropertyTests
{
    /// <summary>Verifies the plain controls and containers start empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Containers_StartEmpty()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var grid = new Controls.GridView();
            var left = new NavigationVMLeft();
            var top = new NavigationVMTop();
            var window = new Controls.Window();
            var source = new ProbeIconSource();
            var item = new Controls.MenuItem();
            var tree = new ReactiveTreeViewModel();
            var view = new ReactiveTreeView { ViewModel = tree };
            try
            {
                return grid.Columns.Count == 0 && VisualTreeHelper.GetChildrenCount(left) == VisualTreeHelper.GetChildrenCount(top) && window.Content is null
                    && source.Foreground is not null == source.Foreground is Brush && item.Icon is null
                    && tree.Children.Count == 0 && ReferenceEquals(view.BindingRoot, tree);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>An icon source.</summary>
    private sealed class ProbeIconSource : IconSource
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override IIconElement CreateIconElement() => new SymbolIcon(SymbolRegular.Add24);
    }
}
