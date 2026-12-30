// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows the path to the current view and lets users return to an earlier view in that path.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:BreadcrumbBar x:Name="BreadcrumbBar" /&gt;
/// </code>
/// </example>
[StyleTypedProperty(Property = nameof(ItemContainerStyle), StyleTargetType = typeof(BreadcrumbBarItem))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class BreadcrumbBar : System.Windows.Controls.ItemsControl, IUseHostedNavigation
{
    /// <summary>Property for <see cref="ItemClicked"/>.</summary>
    public static readonly RoutedEvent ItemClickedRoutedEvent = EventManager.RegisterRoutedEvent(
        nameof(ItemClicked),
        RoutingStrategy.Bubble,
        typeof(EventHandler<BreadcrumbBarItemClickedEventArgs>),
        typeof(BreadcrumbBar));

    /// <summary>The offset from the end used to update the item before the current last item.</summary>
    private const int PreviousItemOffset = 2;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object?>(OnTemplateButtonClick));
        Loaded += (_, e) => OnLoaded(e);
        Unloaded += (_, e) => OnUnloaded(e);
    }

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs> ItemClicked
    {
        add => AddHandler(ItemClickedRoutedEvent, value);
        remove => RemoveHandler(ItemClickedRoutedEvent, value);
    }

    /// <summary>Gets or sets the command to run after <see cref="ItemClicked"/>. The default is no command.</summary>
    /// <remarks>The bar calls the command with the clicked item, then with null. Each call runs only if the command accepts that argument.</remarks>
    [Bindable(true)]
    [Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Tracks item containers while the bar is loaded and marks its last item.</summary>
    /// <param name="e">The load notification. The handler does not use it.</param>
    private void OnLoaded(RoutedEventArgs e)
    {
        _ = e;
        ItemContainerGenerator.ItemsChanged += ItemContainerGeneratorOnItemsChanged;
        ItemContainerGenerator.StatusChanged += ItemContainerGeneratorOnStatusChanged;

        UpdateLastContainer();
    }

    /// <summary>Stops listening to the item container generator when the bar unloads.</summary>
    /// <param name="e">The unload notification. The handler does not use it.</param>
    private void OnUnloaded(RoutedEventArgs e)
    {
        _ = e;
        ItemContainerGenerator.ItemsChanged -= ItemContainerGeneratorOnItemsChanged;
        ItemContainerGenerator.StatusChanged -= ItemContainerGeneratorOnStatusChanged;
    }

    /// <summary>Moves the last-item marker to the end of the path after containers are generated.</summary>
    /// <param name="sender">The container generator that raised the event.</param>
    /// <param name="e">The status notification. Read the current status from the generator.</param>
    private void ItemContainerGeneratorOnStatusChanged(object? sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }

        if (ItemContainerGenerator.Items.Count <= 1)
        {
            UpdateLastContainer();
            return;
        }

        InteractWithItemContainer(PreviousItemOffset, static item => item.IsLast = false);
        UpdateLastContainer();
    }

    /// <summary>Marks the last remaining item when the generator reports a removal.</summary>
    /// <param name="sender">The container generator that raised the event.</param>
    /// <param name="e">The change notification that identifies the collection action.</param>
    private void ItemContainerGeneratorOnItemsChanged(object sender, ItemsChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Remove)
        {
            return;
        }

        UpdateLastContainer();
    }

    /// <summary>Findsthe clicked item's position and passes both to <see cref="OnItemClicked"/>.</summary>
    /// <param name="obj">The item supplied by the clicked button.</param>
    /// <exception cref="ArgumentNullException">The clicked button supplied no item.</exception>
    private void OnTemplateButtonClick(object? obj)
    {
        if (obj is null)
        {
            throw new ArgumentNullException("Item content is null");
        }

        var container = ItemContainerGenerator.ContainerFromItem(obj);
        var index = container is null ? -1 : ItemContainerGenerator.IndexFromContainer(container);

        OnItemClicked(obj, index);
    }

    /// <summary>Runs an action on a generated container if the bar has any items.</summary>
    /// <param name="offsetFromEnd">The position counting back from the end, where 1 is the last item.</param>
    /// <param name="action">The action to run on that container.</param>
    private void InteractWithItemContainer(int offsetFromEnd, Action<BreadcrumbBarItem> action)
    {
        if (ItemContainerGenerator.Items.Count == 0)
        {
            return;
        }

        var item = ItemContainerGenerator.Items[^offsetFromEnd];
        var container = (BreadcrumbBarItem)ItemContainerGenerator.ContainerFromItem(item);

        action.Invoke(container);
    }

    /// <summary>Marks the last item's container when the bar is not empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateLastContainer() => InteractWithItemContainer(1, static item => item.IsLast = true);
}
