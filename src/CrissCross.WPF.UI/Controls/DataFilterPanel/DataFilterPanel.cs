// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Edits filters for a grid or list. The panel uses filter definitions to show the available actions.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DataFilterPanel : Control
{
    /// <summary>Property for <see cref="FilterState"/>.</summary>
    public static readonly DependencyProperty FilterStateProperty = DependencyProperty.Register(
        nameof(FilterState),
        typeof(DataFilterPanelState),
        typeof(DataFilterPanel),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        _applyCommand = new(ApplyFilters, () => FilterState is { CanApply: true });
        _clearCommand = new(ClearFilters, () => FilterState is { CanClear: true });
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property != FilterStateProperty)
        {
            return;
        }

        StateCommand.RaiseAll(_applyCommand, _clearCommand);
    }
}
