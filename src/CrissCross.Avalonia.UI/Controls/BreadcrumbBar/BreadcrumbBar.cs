// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Shows a breadcrumb trail, which is a row of items for the path the user took, and updates it as you navigate a hosted view.</summary>
[System.Diagnostics.DebuggerDisplay("BreadcrumbBar: {TemplateButtonCommand}")]
public partial class BreadcrumbBar : global::Avalonia.Controls.ItemsControl, IUseHostedNavigation
{
    /// <summary>Identifies the <see cref="Command"/> styled property.</summary>
    public static readonly StyledProperty<ICommand> CommandProperty = AvaloniaProperty.Register<
        BreadcrumbBar,
        ICommand
    >(nameof(Command));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> styled property.</summary>
    public static readonly StyledProperty<IReactiveCommand> TemplateButtonCommandProperty = AvaloniaProperty.Register<
        BreadcrumbBar,
        IReactiveCommand
    >(nameof(TemplateButtonCommand));

    /// <summary>Identifies the <see cref="ItemClicked"/> routed event. The event bubbles up the control tree.</summary>
    public static readonly RoutedEvent ItemClickedEvent = RoutedEvent.Register<BreadcrumbBarItemClickedEventArgs>(
        nameof(ItemClicked),
        RoutingStrategies.Bubble,
        typeof(BreadcrumbBar));

    /// <summary>The navigation host this bar moves.</summary>
    private BreadcrumbBarState _state;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar() => _ = SetValue(
            TemplateButtonCommandProperty,
            ReactiveCommand.Create<object>(static content => ArgumentExceptionHelper.ThrowIfNull(content)));

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>. <see cref="OnItemClicked"/> raises this event.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs> ItemClicked
    {
        add => AddHandler(ItemClickedEvent, value);
        remove => RemoveHandler(ItemClickedEvent, value);
    }

    /// <summary>Gets the <see cref="ReactiveCommand{Tin, Tout}"/> for item buttons in the control template. The built-in command only rejects null content.</summary>
    public IReactiveCommand TemplateButtonCommand => GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets your own command to run when an item is clicked. It gets the item, or null when it does not accept the item.</summary>
    public ICommand Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(BreadcrumbBar);

    /// <summary>Connects the bar to a navigation host,so that a click on an item opens its view. Call it before you navigate.</summary>
    /// <param name="hostName">The name of the navigation host.</param>
    /// <remarks>A later call changes the host.</remarks>
    public void SetupNavigation(string hostName)
    {
        _state = _state with { HostName = hostName };
        ItemClicked -= OnNavigationItemClicked;
        ItemClicked += OnNavigationItemClicked;
    }

    /// <summary>Navigates to the view registered for a view model type and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type) => NavigateTo(type, null, null, null);

    /// <summary>Updates the breadcrumb trail and then navigates to the view registered for a view model type. Works with trimming and Native AOT.</summary>
    /// <typeparam name="TViewModel">The type of the view model to show.</typeparam>
    /// <param name="request">The request. Its host name is ignored: the bar uses the host it was set up with.</param>
    /// <param name="breadcrumbItemContent">The content of a new breadcrumb item. <see langword="null"/> uses the type name. An existing item keeps its content.</param>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <remarks>If the trail already has an item for the type, the items after it are removed. Otherwise, a new item is added at the end.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo<TViewModel>(NavigationKeyRequest<TViewModel> request, string? breadcrumbItemContent)
        where TViewModel : class, IRxObject =>
        BreadcrumbTrail.OpenRequest(
            this,
            _state.HostName,
            request,
            breadcrumbItemContent,
            static (bar, shown, content) => bar.UpdateItems(shown, content),
            static (bar, aimed) => bar.NavigateToView(aimed));

    /// <summary>Navigates back and trims the breadcrumb trail to the view model that is shown.</summary>
    /// <returns>The view model navigated back to, or <see langword="null"/> when the trail is empty or there is nowhere to go back to.</returns>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack() => NavigateBack(null);

    /// <summary>Navigates back, passes a parameter, and trims the breadcrumb trail to the view model that is shown.</summary>
    /// <param name="parameter">A value to pass with the back navigation, or <see langword="null"/>.</param>
    /// <returns>The view model navigated back to, or <see langword="null"/> when the trail is empty or there is nowhere to go back to.</returns>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter) =>
        BreadcrumbTrail.Back(
            this,
            _state.HostName,
            Items.Count,
            parameter,
            static (bar, host, value) => bar.NavigateBack(host, value),
            static (bar, shown, content) => bar.UpdateItems(shown, content));

    /// <summary>Raises <see cref="ItemClicked"/> and then runs <see cref="Command"/> once, with the item, or with null if the command does not accept the item.</summary>
    /// <param name="item">The item that was clicked.</param>
    /// <param name="index">The position of the clicked item, starting at zero.</param>
    protected virtual void OnItemClicked(object item, int index)
    {
        RaiseEvent(new BreadcrumbBarItemClickedEventArgs(ItemClickedEvent, this, item, index));
        _ = CommandExecution.TryExecuteWithFallback(Command, item);
    }

    /// <summary>Creates the element that is used to display the given item.</summary>
    /// <param name="item">The item to display. This method does not use it.</param>
    /// <param name="index">The position of the item. This method does not use it.</param>
    /// <param name="recycleKey">The key used to reuse containers. This method does not use it.</param>
    /// <returns>
    /// A new <see cref="BreadcrumbBarItem"/>.
    /// </returns>
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) =>
        new BreadcrumbBarItem();

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        ArgumentExceptionHelper.ThrowIfNull(e);
        base.OnPointerReleased(e);

        // A pointer event comes from the visual under the pointer.
        if (e.InitialPressMouseButton != MouseButton.Left
            || ((Visual)e.Source!).FindAncestorOfType<BreadcrumbBarItem>(includeSelf: true) is not { } container)
        {
            return;
        }

        var index = IndexFromContainer(container);
        OnItemClicked(Items[index]!, index);
    }

    /// <summary>Opens the destination of a clicked item.</summary>
    /// <param name="sender">The bar.</param>
    /// <param name="e">The clicked item.</param>
    private void OnNavigationItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs e)
    {
        if (e.Item is not BreadcrumbBarItem { NavigationType: { } type })
        {
            return;
        }

        NavigateTo(type);
    }
}
