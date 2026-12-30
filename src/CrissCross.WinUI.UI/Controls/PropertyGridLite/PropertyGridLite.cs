// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Represents a descriptor-driven property inspector surface.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = CategoriesPart, Type = typeof(ItemsControl))]
[WinRT.GeneratedBindableCustomProperty([nameof(CommitCommand), nameof(ResetCommand)], [])]
public partial class PropertyGridLite : Control
{
    /// <summary>Property for <see cref="InspectorState"/>.</summary>
    public static readonly DependencyProperty InspectorStateProperty = DependencyProperty.Register(
        nameof(InspectorState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        new(null, static (d, _) => ((PropertyGridLite)d).OnInspectorStateChanged()));

    /// <summary>Property for <see cref="SearchText"/>.</summary>
    public static readonly DependencyProperty SearchTextProperty = DependencyProperty.Register(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        new(null, static (d, _) => ((PropertyGridLite)d).UpdateVisibleProperties()));

    /// <summary>The name of the list of categories.</summary>
    private const string CategoriesPart = "PART_Categories";

    /// <summary>The values that change.</summary>
    private PropertyGridLiteState _state;

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(PropertyGridLite));
        _commitCommand = new(CommitChanges, () => InspectorState is { CanCommit: true });
        _resetCommand = new(ResetChanges, () => InspectorState is { CanReset: true });
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with { Categories = GetTemplateChild(CategoriesPart) as ItemsControl };
        UpdateVisibleProperties();
    }

    /// <summary>Shows the new state and checks the commands again.</summary>
    private void OnInspectorStateChanged()
    {
        UpdateVisibleProperties();
        StateCommand.RaiseAll(_commitCommand, _resetCommand);
    }

    /// <summary>Shows the properties that match the search text. Without search text, the filter of the state applies.</summary>
    private void UpdateVisibleProperties()
    {
        if (_state.Categories is null)
        {
            return;
        }

        _state.Categories.ItemsSource = ItemList.Create(string.IsNullOrWhiteSpace(SearchText) ? InspectorState?.Categories : CreateVisibleState().Categories);
    }
}
