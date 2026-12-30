// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the path to the current view and lets users return to an earlier view in that path.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ui:BreadcrumbBar x:Name="BreadcrumbBar" /&gt;
/// </code>
/// </example>
[DebuggerDisplay("BreadcrumbBar: {ItemsSource}")]
public partial class BreadcrumbBar : Microsoft.UI.Xaml.Controls.ItemsControl, IUseHostedNavigation
{
    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBar"/> class.</summary>
    public BreadcrumbBar()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(BreadcrumbBar));
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object?>(OnTemplateButtonClick));
        Loaded += static (sender, _) => ((BreadcrumbBar)sender).UpdateLastContainer();
    }

    /// <summary>Occurs when an item is clicked in the <see cref="BreadcrumbBar"/>.</summary>
    public event EventHandler<BreadcrumbBarItemClickedEventArgs>? ItemClicked;

    /// <summary>Gets or sets the command to run after <see cref="ItemClicked"/>. The default is no command.</summary>
    /// <remarks>The bar runs the command once, with the clicked item, or with null if the command does not accept the item.</remarks>
    [Bindable(true)]
    [Category("Action")]
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Raises <see cref="ItemClicked"/> and then runs <see cref="Command"/> once, with the item, or with null if the command does not accept the item.</summary>
    /// <param name="item">The item that was clicked.</param>
    /// <param name="index">The position of the clicked item, starting at zero.</param>
    protected virtual void OnItemClicked(object item, int index)
    {
        ItemClicked?.Invoke(this, new(item, index));
        _ = CommandExecution.TryExecuteWithFallback(Command, item);
    }

    /// <summary>Connects a container to this bar and marks the last one.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item that the container shows.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        if (element is not BreadcrumbBarItem container)
        {
            return;
        }

        container.SetOwner(this);
        UpdateLastContainer();

        // The bar cannot find the position of a container until this method returns.
        container.IsLast = Equals(item, Items[^1]);
    }

    /// <summary>Disconnects a container that no longer shows an item.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item that the container showed.</param>
    protected override void ClearContainerForItemOverride(DependencyObject element, object item)
    {
        (element as BreadcrumbBarItem)?.SetOwner(null);
        base.ClearContainerForItemOverride(element, item);
    }

    /// <summary>Moves the last-item marker to the end of the changed path.</summary>
    /// <param name="e">The change data.</param>
    protected override void OnItemsChanged(object e)
    {
        base.OnItemsChanged(e);
        UpdateLastContainer();
    }

    /// <summary>Finds the clicked item and its position and passes both to <see cref="OnItemClicked"/>.</summary>
    /// <param name="obj">The container or the item supplied by the clicked button.</param>
    /// <exception cref="ArgumentNullException">The clicked button supplied no item.</exception>
    private void OnTemplateButtonClick(object? obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        if (obj is BreadcrumbBarItem container && IndexFromContainer(container) is var index and >= 0)
        {
            OnItemClicked(Items[index], index);
            return;
        }

        OnItemClicked(obj, Items.IndexOf(obj));
    }

    /// <summary>Marks the last item and clears the mark of the others.</summary>
    private void UpdateLastContainer()
    {
        for (var index = 0; index < Items.Count; index++)
        {
            if (ContainerFromIndex(index) is BreadcrumbBarItem container)
            {
                container.IsLast = index == Items.Count - 1;
            }
        }
    }
}
