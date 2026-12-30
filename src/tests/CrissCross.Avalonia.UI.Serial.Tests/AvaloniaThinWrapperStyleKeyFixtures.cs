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
using NativeScrollBar = Avalonia.Controls.Primitives.ScrollBar;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia thin wrapper style key tests share.</summary>
internal static class AvaloniaThinWrapperStyleKeyFixtures
{
    /// <summary>Provides the Avalonia UI project directory name.</summary>
    internal const string AvaloniaUiProject = "CrissCross.Avalonia.UI";

    /// <summary>Provides the themes directory name.</summary>
    internal const string ThemesDirectory = "Themes";

    /// <summary>Provides the CheckBox theme filename.</summary>
    internal const string CheckBoxThemeFile = "CheckBox.axaml";

    /// <summary>Provides the Button theme filename.</summary>
    internal const string ButtonThemeFile = "Button.axaml";

    /// <summary>Provides the RadioButton theme filename.</summary>
    internal const string RadioButtonThemeFile = "RadioButton.axaml";

    /// <summary>Provides the semantic primary foreground brush key.</summary>
    internal const string PrimaryForegroundBinding = "TextFillColorPrimaryBrush";

    /// <summary>Provides the disabled foreground brush key.</summary>
    internal const string DisabledForegroundBinding = "TextFillColorDisabledBrush";

    /// <summary>Provides the button disabled foreground brush key.</summary>
    internal const string ButtonDisabledForegroundBinding = "ButtonForegroundDisabled";

    /// <summary>Provides the attached text foreground binding used by generated string content.</summary>
    internal const string ContentPresenterForegroundBinding = "TextElement.Foreground=\"{TemplateBinding Foreground}\"";

    /// <summary>Provides the checked radio indicator brush binding.</summary>
    internal const string RadioButtonCheckedIndicatorBinding = "RadioButtonOuterEllipseCheckedStroke";

    /// <summary>Provides the transparent control fill brush binding.</summary>
    internal const string TransparentControlFillBinding = "ControlAltFillColorTransparentBrush";

    /// <summary>Provides the disabled control stroke brush binding.</summary>
    internal const string DisabledControlStrokeBinding = "ControlStrongStrokeColorDisabledBrush";

    /// <summary>Provides the obsolete checked radio fill key that is not in the theme dictionaries.</summary>
    internal const string UndefinedRadioButtonCheckedFillBinding = "RadioButtonOuterEllipseFillChecked";

    /// <summary>Provides the obsolete checked radio stroke key that is not in the theme dictionaries.</summary>
    internal const string UndefinedRadioButtonCheckedStrokeBinding = "RadioButtonOuterEllipseStrokeChecked";

    /// <summary>Provides the obsolete pointer-over radio stroke key that is not in the theme dictionaries.</summary>
    internal const string UndefinedRadioButtonPointerOverStrokeBinding = "RadioButtonOuterEllipseStrokePointerOver";

    /// <summary>Provides the legacy theme foreground brush key that does not exist in the Avalonia semantic palette.</summary>
    internal const string LegacyThemeForegroundBinding = "ThemeForegroundBrush";

    /// <summary>Provides the source root used to locate Avalonia UI theme files.</summary>
    internal static readonly string SourceRoot = LocateSourceRoot();

    /// <summary>Gets the path to an Avalonia theme file.</summary>
    /// <param name="themeFileName">The theme file name.</param>
    /// <returns>The full theme path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetAvaloniaThemePath(string themeFileName) =>
        Path.Combine(SourceRoot, AvaloniaUiProject, ThemesDirectory, themeFileName);

    /// <summary>Locates the repository source root.</summary>
    /// <returns>The source root path.</returns>
    /// <exception cref="DirectoryNotFoundException">The test cannot find its source root above its output directory.</exception>
    internal static string LocateSourceRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, AvaloniaUiProject);
            if (Directory.Exists(candidate))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException($"Could not locate {AvaloniaUiProject} from {AppContext.BaseDirectory}.");
    }

    /// <summary>Provides a wrapper type and its expected native Avalonia theme target.</summary>
    /// <param name="Wrapper">The CrissCross wrapper.</param>
    /// <param name="NativeThemeTarget">The native control theme target type.</param>
    internal sealed record StyleKeyCase(Control Wrapper, Type NativeThemeTarget);
}
