// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents NavigationView.</summary>
/// <seealso cref="System.Windows.Controls.Control" />
/// <seealso cref="INavigationView" />
[TemplatePart(Name = TemplateElementNavigationViewContentPresenter, Type = typeof(NavigationViewContentPresenter))]
[TemplatePart(Name = TemplateElementMenuItemsItemsControl, Type = typeof(System.Windows.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementFooterMenuItemsItemsControl, Type = typeof(System.Windows.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementBackButton, Type = typeof(System.Windows.Controls.Button))]
[TemplatePart(Name = TemplateElementToggleButton, Type = typeof(System.Windows.Controls.Button))]
[TemplatePart(Name = TemplateElementAutoSuggestBoxSymbolButton, Type = typeof(System.Windows.Controls.Button))]
public partial class NavigationView
{
    /// <summary>Gets or sets the control responsible for rendering the content.</summary>
    protected NavigationViewContentPresenter NavigationViewContentPresenter
    {
        get => _state.NavigationViewContentPresenter;
        set => _state = _state with { NavigationViewContentPresenter = value };
    }

    /// <summary>Gets or sets the menu item control located in the pane.</summary>
    protected System.Windows.Controls.ItemsControl MenuItemsItemsControl
    {
        get => _state.MenuItemsItemsControl;
        set => _state = _state with { MenuItemsItemsControl = value };
    }

    /// <summary>Gets or sets the footer menu item control located in the pane.</summary>
    protected System.Windows.Controls.ItemsControl FooterMenuItemsItemsControl
    {
        get => _state.FooterMenuItemsItemsControl;
        set => _state = _state with { FooterMenuItemsItemsControl = value };
    }

    /// <summary>Gets or sets the control located at the top of the pane with left arrow icon.</summary>
    protected System.Windows.Controls.Button? BackButton
    {
        get => _state.BackButton;
        set => _state = _state with { BackButton = value };
    }

    /// <summary>Gets or sets the control located at the top of the pane with hamburger icon.</summary>
    protected System.Windows.Controls.Button? ToggleButton
    {
        get => _state.ToggleButton;
        set => _state = _state with { ToggleButton = value };
    }

    /// <summary>Gets or sets the control that is visitable if PaneDisplayMode="Left" and in compact state.</summary>
    protected System.Windows.Controls.Button? AutoSuggestBoxSymbolButton
    {
        get => _state.AutoSuggestBoxSymbolButton;
        set => _state = _state with { AutoSuggestBoxSymbolButton = value };
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // A template may leave out a part; the view then does without what that part shows.
        NavigationViewContentPresenter?.Navigated -= NavigationFrameEventHandler.Handler;
        NavigationViewContentPresenter = (GetTemplateChild(TemplateElementNavigationViewContentPresenter) as NavigationViewContentPresenter)!;
        MenuItemsItemsControl = (GetTemplateChild(TemplateElementMenuItemsItemsControl) as System.Windows.Controls.ItemsControl)!;
        FooterMenuItemsItemsControl = (GetTemplateChild(TemplateElementFooterMenuItemsItemsControl) as System.Windows.Controls.ItemsControl)!;

        MenuItemsItemsControl?.ItemsSource = MenuItems;
        FooterMenuItemsItemsControl?.ItemsSource = FooterMenuItems;
        NavigationViewContentPresenter?.Navigated += NavigationFrameEventHandler.Handler;

        DetachTemplateButtons();
        AutoSuggestBoxSymbolButton = GetTemplateChild(TemplateElementAutoSuggestBoxSymbolButton) as System.Windows.Controls.Button;
        BackButton = GetTemplateChild(TemplateElementBackButton) as System.Windows.Controls.Button;
        ToggleButton = GetTemplateChild(TemplateElementToggleButton) as System.Windows.Controls.Button;
        AttachTemplateButtons();
    }

    /// <summary>Listens to the optional template buttons, once each.</summary>
    private void AttachTemplateButtons()
    {
        DetachTemplateButtons();
        AutoSuggestBoxSymbolButton?.Click += AutoSuggestBoxSymbolButtonOnClick;
        BackButton?.Click += OnBackButtonClick;
        ToggleButton?.Click += OnToggleButtonClick;
    }

    /// <summary>Stops listening to the optional template buttons.</summary>
    private void DetachTemplateButtons()
    {
        AutoSuggestBoxSymbolButton?.Click -= AutoSuggestBoxSymbolButtonOnClick;
        BackButton?.Click -= OnBackButtonClick;
        ToggleButton?.Click -= OnToggleButtonClick;
    }
}
