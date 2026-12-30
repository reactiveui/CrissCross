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

/// <summary>Requests pages of data from a local or remote source.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DataPager : Control
{
    /// <summary>Property for <see cref="PaginationState"/>.</summary>
    public static readonly DependencyProperty PaginationStateProperty = DependencyProperty.Register(
        nameof(PaginationState),
        typeof(PaginationState),
        typeof(DataPager),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="DataPager"/> class.</summary>
    public DataPager()
    {
        var commands = PagingRules.CreateCommands(() => PaginationState, MoveToPage);
        _firstPageCommand = commands.First;
        _previousPageCommand = commands.Previous;
        _nextPageCommand = commands.Next;
        _lastPageCommand = commands.Last;
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property != PaginationStateProperty)
        {
            return;
        }

        StateCommand.RaiseAll(_firstPageCommand, _previousPageCommand, _nextPageCommand, _lastPageCommand);
    }
}
