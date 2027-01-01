// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows.Input;
using CrissCross.ControlRules;
using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Designer;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Designer;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class TitleBar
{
    /// <summary>Property for <see cref="ApplicationTheme"/>.</summary>
    public static readonly DependencyProperty ApplicationThemeProperty = DependencyProperty.Register(
        nameof(ApplicationTheme),
        typeof(ApplicationTheme),
        typeof(TitleBar),
        new(ApplicationTheme.Unknown));

    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(TitleBar),
        new(null));

    /// <summary>Property for <see cref="ForceShutdown"/>.</summary>
    public static readonly DependencyProperty ForceShutdownProperty = DependencyProperty.Register(
        nameof(ForceShutdown),
        typeof(bool),
        typeof(TitleBar),
        new(false));

    /// <summary>Property for <see cref="CanMaximize"/>.</summary>
    public static readonly DependencyProperty CanMaximizeProperty = DependencyProperty.Register(
        nameof(CanMaximize),
        typeof(bool),
        typeof(TitleBar),
        new(true));

    /// <summary>Property for <see cref="CloseWindowByDoubleClickOnIcon"/>.</summary>
    public static readonly DependencyProperty CloseWindowByDoubleClickOnIconProperty = DependencyProperty.Register(
        nameof(CloseWindowByDoubleClickOnIcon),
        typeof(bool),
        typeof(TitleBar),
        new(false));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(TitleBar),
        new(null));

    /// <summary>The template part name for the window icon.</summary>
    private const string ElementIcon = "PART_Icon";

    /// <summary>The template part name for the help button.</summary>
    private const string ElementHelpButton = "PART_HelpButton";

    /// <summary>The template part name for the minimize button.</summary>
    private const string ElementMinimizeButton = "PART_MinimizeButton";

    /// <summary>The template part name for the maximize button.</summary>
    private const string ElementMaximizeButton = "PART_MaximizeButton";

    /// <summary>The template part name for the close button.</summary>
    private const string ElementCloseButton = "PART_CloseButton";

    /// <inheritdoc />
    public ApplicationTheme ApplicationTheme
    {
        get => (ApplicationTheme)GetValue(ApplicationThemeProperty);
        set => SetValue(ApplicationThemeProperty, value);
    }

    /// <summary>Gets or sets title displayed on the left.</summary>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the content displayed in the <see cref="TitleBar"/>.</summary>
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the content of the title.</summary>
    /// <value>
    /// The content of the title.
    /// </value>
    public object TitleContent
    {
        get => GetValue(TitleContentProperty);
        set => SetValue(TitleContentProperty, value);
    }

    /// <summary>Gets or sets foreground of the navigation buttons.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush ButtonsForeground
    {
        get => (Brush)GetValue(ButtonsForegroundProperty);
        set => SetValue(ButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets background of the navigation buttons when hovered.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public Brush ButtonsBackground
    {
        get => (Brush)GetValue(ButtonsBackgroundProperty);
        set => SetValue(ButtonsBackgroundProperty, value);
    }

    /// <summary>Gets whether gets or sets information whether the current window is maximized.</summary>
    public bool IsMaximized
    {
        get => (bool)GetValue(IsMaximizedProperty);
        internal set => SetValue(IsMaximizedProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the GetValue value.</summary>
    public bool ForceShutdown
    {
        get => (bool)GetValue(ForceShutdownProperty);
        set => SetValue(ForceShutdownProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets whether gets or sets information whether to show maximize button.</summary>
    public bool ShowMaximize
    {
        get => (bool)GetValue(ShowMaximizeProperty);
        set => SetValue(ShowMaximizeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets whether gets or sets information whether to show minimize button.</summary>
    public bool ShowMinimize
    {
        get => (bool)GetValue(ShowMinimizeProperty);
        set => SetValue(ShowMinimizeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether gets or sets information whether to show help button.</summary>
    public bool ShowHelp
    {
        get => (bool)GetValue(ShowHelpProperty);
        set => SetValue(ShowHelpProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets whether gets or sets information whether to show close button.</summary>
    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether enables or disables the maximize functionality if disables the
    /// MaximizeActionOverride action won't be called.</summary>
    public bool CanMaximize
    {
        get => (bool)GetValue(CanMaximizeProperty);
        set => SetValue(CanMaximizeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets whether enables or disable closing the window by double clicking on the icon.</summary>
    public bool CloseWindowByDoubleClickOnIcon
    {
        get => (bool)GetValue(CloseWindowByDoubleClickOnIconProperty);
        set => SetValue(CloseWindowByDoubleClickOnIconProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets command triggered after clicking the titlebar button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);
}
