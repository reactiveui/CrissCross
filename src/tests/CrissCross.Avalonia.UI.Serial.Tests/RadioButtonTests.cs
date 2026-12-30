// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
#if REACTIVELIST_REACTIVE
using CrissCrossContextMenu = CrissCross.Reactive.Avalonia.UI.Controls.ContextMenu;
using CrissCrossDynamicScrollBar = CrissCross.Reactive.Avalonia.UI.Controls.DynamicScrollBar;
using CrissCrossDynamicScrollViewer = CrissCross.Reactive.Avalonia.UI.Controls.DynamicScrollViewer;
using CrissCrossExpander = CrissCross.Reactive.Avalonia.UI.Controls.Expander;
using CrissCrossGifImage = CrissCross.Reactive.Avalonia.UI.Controls.GifImage;
using CrissCrossIconElement = CrissCross.Reactive.Avalonia.UI.Controls.IconElement;
using CrissCrossImage = CrissCross.Reactive.Avalonia.UI.Controls.Image;
using CrissCrossItemsControl = CrissCross.Reactive.Avalonia.UI.Controls.ItemsControl;
using CrissCrossLabel = CrissCross.Reactive.Avalonia.UI.Controls.Label;
using CrissCrossListBox = CrissCross.Reactive.Avalonia.UI.Controls.ListBox;
using CrissCrossListView = CrissCross.Reactive.Avalonia.UI.Controls.ListView;
using CrissCrossMenu = CrissCross.Reactive.Avalonia.UI.Controls.Menu;
using CrissCrossMenuItem = CrissCross.Reactive.Avalonia.UI.Controls.MenuItem;
using CrissCrossScrollBar = CrissCross.Reactive.Avalonia.UI.Controls.ScrollBar;
using CrissCrossScrollViewer = CrissCross.Reactive.Avalonia.UI.Controls.ScrollViewer;
using CrissCrossSeparator = CrissCross.Reactive.Avalonia.UI.Controls.Separator;
using CrissCrossTabControl = CrissCross.Reactive.Avalonia.UI.Controls.TabControl;
using CrissCrossTextBlock = CrissCross.Reactive.Avalonia.UI.Controls.TextBlock;
using CrissCrossTreeView = CrissCross.Reactive.Avalonia.UI.Controls.TreeView;
using CrissCrossVirtualizingGridView = CrissCross.Reactive.Avalonia.UI.Controls.VirtualizingGridView;
using CrissCrossVirtualizingItemsControl = CrissCross.Reactive.Avalonia.UI.Controls.VirtualizingItemsControl;
using CrissCrossWindow = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCrossContextMenu = CrissCross.Avalonia.UI.Controls.ContextMenu;
using CrissCrossDynamicScrollBar = CrissCross.Avalonia.UI.Controls.DynamicScrollBar;
using CrissCrossDynamicScrollViewer = CrissCross.Avalonia.UI.Controls.DynamicScrollViewer;
using CrissCrossExpander = CrissCross.Avalonia.UI.Controls.Expander;
using CrissCrossGifImage = CrissCross.Avalonia.UI.Controls.GifImage;
using CrissCrossIconElement = CrissCross.Avalonia.UI.Controls.IconElement;
using CrissCrossImage = CrissCross.Avalonia.UI.Controls.Image;
using CrissCrossItemsControl = CrissCross.Avalonia.UI.Controls.ItemsControl;
using CrissCrossLabel = CrissCross.Avalonia.UI.Controls.Label;
using CrissCrossListBox = CrissCross.Avalonia.UI.Controls.ListBox;
using CrissCrossListView = CrissCross.Avalonia.UI.Controls.ListView;
using CrissCrossMenu = CrissCross.Avalonia.UI.Controls.Menu;
using CrissCrossMenuItem = CrissCross.Avalonia.UI.Controls.MenuItem;
using CrissCrossScrollBar = CrissCross.Avalonia.UI.Controls.ScrollBar;
using CrissCrossScrollViewer = CrissCross.Avalonia.UI.Controls.ScrollViewer;
using CrissCrossSeparator = CrissCross.Avalonia.UI.Controls.Separator;
using CrissCrossTabControl = CrissCross.Avalonia.UI.Controls.TabControl;
using CrissCrossTextBlock = CrissCross.Avalonia.UI.Controls.TextBlock;
using CrissCrossTreeView = CrissCross.Avalonia.UI.Controls.TreeView;
using CrissCrossVirtualizingGridView = CrissCross.Avalonia.UI.Controls.VirtualizingGridView;
using CrissCrossVirtualizingItemsControl = CrissCross.Avalonia.UI.Controls.VirtualizingItemsControl;
using CrissCrossWindow = CrissCross.Avalonia.UI.Controls.Window;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaThinWrapperStyleKeyFixtures;
using NativeScrollBar = Avalonia.Controls.Primitives.ScrollBar;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RadioButton</c>.</summary>
public sealed class RadioButtonTests
{
    /// <summary>Verifies RadioButton checked and disabled indicators use defined semantic brushes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RadioButtonTheme_WhenCheckedOrDisabled_UsesDefinedVisibleIndicatorBrushes()
    {
        var radioButtonTheme = await File.ReadAllTextAsync(GetAvaloniaThemePath(RadioButtonThemeFile));

        await Assert.That(radioButtonTheme).Contains(RadioButtonCheckedIndicatorBinding);
        await Assert.That(radioButtonTheme).Contains(TransparentControlFillBinding);
        await Assert.That(radioButtonTheme).Contains(DisabledControlStrokeBinding);
        await Assert.That(radioButtonTheme).DoesNotContain(UndefinedRadioButtonCheckedFillBinding);
        await Assert.That(radioButtonTheme).DoesNotContain(UndefinedRadioButtonCheckedStrokeBinding);
        await Assert.That(radioButtonTheme).DoesNotContain(UndefinedRadioButtonPointerOverStrokeBinding);
    }
}
