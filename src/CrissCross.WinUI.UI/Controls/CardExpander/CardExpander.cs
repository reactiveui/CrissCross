// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Inherited from the Expander control which can hide the collapsible content.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconAndContent")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconOnly")]
[TemplateVisualState(GroupName = "IconStates", Name = "NoIcon")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Normal")]
[TemplateVisualState(GroupName = "CommonStates", Name = "Disabled")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class CardExpander : Expander
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(CardExpander),
        new(null, static (d, _) => ((CardExpander)d).UpdateStates()));

    /// <summary>Property for <see cref="ContentPadding"/>.</summary>
    public static readonly DependencyProperty ContentPaddingProperty = DependencyProperty.Register(
        nameof(ContentPadding),
        typeof(Thickness),
        typeof(CardExpander),
        new(new Thickness(
            ControlDefaults.CardExpanderPaddingX,
            ControlDefaults.CardExpanderPaddingY,
            ControlDefaults.CardExpanderPaddingX,
            ControlDefaults.CardExpanderPaddingY)));

    /// <summary>Initializes a new instance of the <see cref="CardExpander"/> class.</summary>
    public CardExpander()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CardExpander));
        IsEnabledChanged += static (sender, _) => ((CardExpander)sender).UpdateStates();

        if (DerivedControlStyles.IsSubclass(GetType(), typeof(CardExpander)))
        {
            Loading += static (sender, _) => DerivedControlStyles.Apply(sender, typeof(CardExpander));
        }
    }

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IconElement? Icon
    {
        get => (IconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets content padding Property.</summary>
    [Bindable(true)]
    [Category("Layout")]
    public Thickness ContentPadding
    {
        get => (Thickness)GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows the icon and whether the card is enabled.</summary>
    private void UpdateStates()
    {
        IconFontSize.Inherit(GetTemplateChild("ControlIcon") as ContentPresenter, Icon);
        IconStates.Update(this, Icon, Header);
        _ = VisualStateManager.GoToState(this, IsEnabled ? "Normal" : "Disabled", false);
    }
}
