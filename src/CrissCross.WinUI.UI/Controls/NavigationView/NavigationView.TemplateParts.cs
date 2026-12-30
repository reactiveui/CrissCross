// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Finds and connects the parts of the template.</summary>
[TemplatePart(Name = TemplateElementNavigationViewContentPresenter, Type = typeof(NavigationViewContentPresenter))]
[TemplatePart(Name = TemplateElementMenuItemsItemsControl, Type = typeof(Microsoft.UI.Xaml.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementFooterMenuItemsItemsControl, Type = typeof(Microsoft.UI.Xaml.Controls.ItemsControl))]
[TemplatePart(Name = TemplateElementBackButton, Type = typeof(Microsoft.UI.Xaml.Controls.Button))]
public partial class NavigationView
{
    /// <summary>The names of the elements that show content supplied by the application.</summary>
    private static readonly string[] contentPresenterNames =
    [
        "PaneHeaderPresenter",
        "PaneFooterPresenter",
        "AutoSuggestBoxContentPresenter",
        "HeaderPresenter",
        "ContentOverlayPresenter",
    ];

    /// <summary>The parts of the current template that show elements of the application.</summary>
    private readonly TemplateContent _templateContent = new();

    /// <summary>Gets or sets the control responsible for rendering the content.</summary>
    protected NavigationViewContentPresenter? NavigationViewContentPresenter { get; set; }

    /// <summary>Gets or sets the menu item control located in the pane.</summary>
    protected Microsoft.UI.Xaml.Controls.ItemsControl? MenuItemsItemsControl { get; set; }

    /// <summary>Gets or sets the footer menu item control located in the pane.</summary>
    protected Microsoft.UI.Xaml.Controls.ItemsControl? FooterMenuItemsItemsControl { get; set; }

    /// <summary>Gets or sets the control located at the top of the pane with left arrow icon.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? BackButton { get; set; }

    /// <summary>Gets or sets the control located at the top of the pane with hamburger icon.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? ToggleButton { get; set; }

    /// <summary>Gets or sets the control that is visitable if PaneDisplayMode="Left" and in compact state.</summary>
    protected Microsoft.UI.Xaml.Controls.Button? AutoSuggestBoxSymbolButton { get; set; }

    /// <summary>Connects the parts of a new template and shows the menus and the current page in them.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        ReleaseTemplate();

        // Every part is optional, so that a custom template can leave out what it does not show.
        NavigationViewContentPresenter = GetTemplateChild(TemplateElementNavigationViewContentPresenter) as NavigationViewContentPresenter;
        MenuItemsItemsControl = GetTemplateChild(TemplateElementMenuItemsItemsControl) as Microsoft.UI.Xaml.Controls.ItemsControl;
        FooterMenuItemsItemsControl = GetTemplateChild(TemplateElementFooterMenuItemsItemsControl) as Microsoft.UI.Xaml.Controls.ItemsControl;
        if (MenuItemsItemsControl is not null)
        {
            MenuItemsItemsControl.ItemsSource = MenuItems;
            _templateContent.Track(MenuItemsItemsControl);
        }

        if (FooterMenuItemsItemsControl is not null)
        {
            FooterMenuItemsItemsControl.ItemsSource = FooterMenuItems;
            _templateContent.Track(FooterMenuItemsItemsControl);
        }

        foreach (var name in contentPresenterNames)
        {
            _templateContent.Track(GetTemplateChild(name));
        }

        AutoSuggestBoxSymbolButton = GetTemplateChild(TemplateElementAutoSuggestBoxSymbolButton) as Microsoft.UI.Xaml.Controls.Button;
        BackButton = GetTemplateChild(TemplateElementBackButton) as Microsoft.UI.Xaml.Controls.Button;
        ToggleButton = GetTemplateChild(TemplateElementToggleButton) as Microsoft.UI.Xaml.Controls.Button;
        if (AutoSuggestBoxSymbolButton is not null)
        {
            AutoSuggestBoxSymbolButton.Click += AutoSuggestBoxSymbolButtonOnClick;
        }

        if (BackButton is not null)
        {
            BackButton.Click += OnBackButtonClick;
        }

        if (ToggleButton is not null)
        {
            ToggleButton.Click += OnToggleButtonClick;
        }

        _state = _state with { PaneGrid = GetTemplateChild("PaneGrid") as FrameworkElement };
        UpdatePaneWidth(false);
        UpdateToggleButton();
        UpdateSearchButtonIcon();
        UpdateVisualState(this);
        ShowPendingContent();
    }

    /// <summary>Disconnects the current template so that a new one can show the same elements.</summary>
    /// <remarks>An element can have only one parent. The method keeps the current page for the next template.</remarks>
    private void ReleaseTemplate()
    {
        if (NavigationViewContentPresenter is not null)
        {
            _state = _state with { IsPendingContentNew = false };
            var released = NavigationViewContentPresenter.Release();
            _state = _state with { PendingContent = released };
            NavigationViewContentPresenter = null;
        }

        _templateContent.Release();

        if (AutoSuggestBoxSymbolButton is not null)
        {
            AutoSuggestBoxSymbolButton.Click -= AutoSuggestBoxSymbolButtonOnClick;
        }

        if (BackButton is not null)
        {
            BackButton.Click -= OnBackButtonClick;
        }

        if (ToggleButton is not null)
        {
            ToggleButton.Click -= OnToggleButtonClick;
        }
    }

    /// <summary>Puts the page that waits for a presenter into the presenter of the template.</summary>
    /// <remarks>A template without a presenter keeps the page for a later template.</remarks>
    private void ShowPendingContent()
    {
        if (NavigationViewContentPresenter is not { } presenter || _state.PendingContent is not { } content)
        {
            return;
        }

        _state = _state with { PendingContent = null };
        if (_state.IsPendingContentNew)
        {
            _state = _state with { IsPendingContentNew = false };
            _ = presenter.ShowPage(content);
            return;
        }

        presenter.Restore(content);
    }
}
