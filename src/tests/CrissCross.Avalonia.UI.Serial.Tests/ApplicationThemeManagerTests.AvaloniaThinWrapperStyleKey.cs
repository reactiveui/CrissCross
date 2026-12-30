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

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies wrappers keep their custom style keys and reuse native control themes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ThinWrappers_WhenAttached_ReuseNativeTemplatesWithCustomStyleKeys()
    {
        var cases = new[]
        {
            new StyleKeyCase(new CrissCrossContextMenu(), typeof(ContextMenu)),
            new StyleKeyCase(new CrissCrossDynamicScrollBar(), typeof(NativeScrollBar)),
            new StyleKeyCase(new CrissCrossDynamicScrollViewer(), typeof(ScrollViewer)),
            new StyleKeyCase(new CrissCrossGifImage(), typeof(Image)),
            new StyleKeyCase(new CrissCrossImage(), typeof(Image)),
            new StyleKeyCase(new CrissCrossItemsControl(), typeof(ItemsControl)),
            new StyleKeyCase(new CrissCrossLabel(), typeof(TextBlock)),
            new StyleKeyCase(new CrissCrossListBox(), typeof(ListBox)),
            new StyleKeyCase(new CrissCrossListView(), typeof(ListBox)),
            new StyleKeyCase(new CrissCrossMenu(), typeof(Menu)),
            new StyleKeyCase(new CrissCrossMenuItem(), typeof(MenuItem)),
            new StyleKeyCase(new CrissCrossScrollBar(), typeof(NativeScrollBar)),
            new StyleKeyCase(new CrissCrossScrollViewer(), typeof(ScrollViewer)),
            new StyleKeyCase(new CrissCrossSeparator(), typeof(Separator)),
            new StyleKeyCase(new CrissCrossTabControl(), typeof(TabControl)),
            new StyleKeyCase(new CrissCrossTextBlock(), typeof(TextBlock)),
            new StyleKeyCase(new CrissCrossTreeView(), typeof(TreeView)),
            new StyleKeyCase(new CrissCrossVirtualizingGridView(), typeof(ListBox)),
            new StyleKeyCase(new CrissCrossVirtualizingItemsControl(), typeof(ItemsControl)),
            new StyleKeyCase(new CrissCrossWindow(), typeof(Window)),
        };

        foreach (var testCase in cases)
        {
            var wrapper = testCase.Wrapper;
            var window = wrapper as Window ?? new Window { Content = wrapper };
            try
            {
                window.Show();
                window.UpdateLayout();
                await Assert.That(wrapper.StyleKey).IsEqualTo(wrapper.GetType());
                if (wrapper is TemplatedControl templated)
                {
                    await Assert.That(templated.Theme?.TargetType).IsEqualTo(testCase.NativeThemeTarget);
                    await Assert.That(templated.Template).IsNotNull();
                }
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies CheckBox and RadioButton content text binds to semantic foreground resources.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SelectionControlThemes_WhenStringContentIsUsed_BindContentPresenterForegroundToSemanticTextBrushes()
    {
        var checkBoxTheme = await File.ReadAllTextAsync(GetAvaloniaThemePath(CheckBoxThemeFile));
        var radioButtonTheme = await File.ReadAllTextAsync(GetAvaloniaThemePath(RadioButtonThemeFile));

        await Assert.That(checkBoxTheme).Contains(PrimaryForegroundBinding);
        await Assert.That(checkBoxTheme).Contains(ContentPresenterForegroundBinding);
        await Assert.That(checkBoxTheme).Contains(DisabledForegroundBinding);
        await Assert.That(checkBoxTheme).DoesNotContain(LegacyThemeForegroundBinding);

        await Assert.That(radioButtonTheme).Contains(PrimaryForegroundBinding);
        await Assert.That(radioButtonTheme).Contains(ContentPresenterForegroundBinding);
        await Assert.That(radioButtonTheme).Contains(DisabledForegroundBinding);
    }
}
