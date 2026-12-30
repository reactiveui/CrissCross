// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Edits filters for a grid or list. The panel uses filter definitions to show the available actions.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[WinRT.GeneratedBindableCustomProperty([nameof(ApplyCommand), nameof(ClearCommand)], [])]
public partial class DataFilterPanel : Control, IItemCommandSource
{
    /// <summary>Property for <see cref="FilterState"/>.</summary>
    public static readonly DependencyProperty FilterStateProperty = DependencyProperty.Register(
        nameof(FilterState),
        typeof(DataFilterPanelState),
        typeof(DataFilterPanel),
        new(null, static (d, _) => ((DataFilterPanel)d).OnFilterStateChanged()));

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DataFilterPanel));
        _applyCommand = new(ApplyFilters, () => FilterState is { CanApply: true });
        _clearCommand = new(ClearFilters, () => FilterState is { CanClear: true });
    }

    /// <inheritdoc />
    bool IItemCommandSource.HasItemCommand(string name) => name is nameof(AddFilterCommand) or nameof(RemoveFilterCommand);

    /// <summary>Checks the commands again for the new state.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnFilterStateChanged() =>
        StateCommand.RaiseAll(_applyCommand, _clearCommand);
}
