// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents an item in a <see cref="BreadcrumbBar"/> control.</summary>
[DebuggerDisplay("BreadcrumbBarItem: {Content}")]
[TemplatePart(Name = ButtonPartName, Type = typeof(Microsoft.UI.Xaml.Controls.Button))]
[TemplateVisualState(GroupName = "PositionStates", Name = InnerState)]
[TemplateVisualState(GroupName = "PositionStates", Name = LastState)]
public partial class BreadcrumbBarItem : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(BreadcrumbBarItem),
        new(null, static (d, e) => _ = IconValue.TryUnwrap(d, IconProperty!, e.NewValue)));

    /// <summary>Property for <see cref="IsLast"/>.</summary>
    public static readonly DependencyProperty IsLastProperty = DependencyProperty.Register(
        nameof(IsLast),
        typeof(bool),
        typeof(BreadcrumbBarItem),
        new(false, static (d, _) => ((BreadcrumbBarItem)d).UpdatePositionState()));

    /// <summary>The size of the default icon.</summary>
    private const double DefaultIconSize = 18D;

    /// <summary>The name of the button that shows the content.</summary>
    private const string ButtonPartName = "PART_Button";

    /// <summary>The state of an item with other items after it.</summary>
    private const string InnerState = "Inner";

    /// <summary>The state of the last item.</summary>
    private const string LastState = "Last";

    /// <summary>The values that change.</summary>
    private BreadcrumbBarItemState _state;

    /// <summary>Initializes a new instance of the <see cref="BreadcrumbBarItem"/> class.</summary>
    public BreadcrumbBarItem()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(BreadcrumbBarItem));
        Self = this;
    }

    /// <summary>Gives the item the command and content template of the bar that shows it.</summary>
    /// <param name="owner">The bar, or null when it removes the item.</param>
    internal void SetOwner(BreadcrumbBar? owner)
    {
        _state = _state with { Owner = owner };
        ConnectButton();
    }

    /// <summary>Connects the button of a new template to the bar.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (Icon is null && ReadLocalValue(IconProperty) == DependencyProperty.UnsetValue)
        {
            Icon = new SymbolIcon(SymbolRegular.ChevronRight24, DefaultIconSize, false) { FontWeight = Microsoft.UI.Text.FontWeights.SemiBold };
        }

        _state = _state with { Button = GetTemplateChild(ButtonPartName) as Microsoft.UI.Xaml.Controls.Button };
        ConnectButton();
        UpdatePositionState();
    }

    /// <summary>Copies the settings of the bar to the button.</summary>
    private void ConnectButton()
    {
        if (_state.Button is not { } button)
        {
            return;
        }

        button.Command = (System.Windows.Input.ICommand?)_state.Owner?.TemplateButtonCommand;
        button.ContentTemplate = _state.Owner?.ItemTemplate;
        button.ContentTemplateSelector = _state.Owner?.ItemTemplateSelector;
    }

    /// <summary>Shows the item as the current one if it is last.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdatePositionState() => _ = VisualStateManager.GoToState(this, IsLast ? LastState : InnerState, false);
}
