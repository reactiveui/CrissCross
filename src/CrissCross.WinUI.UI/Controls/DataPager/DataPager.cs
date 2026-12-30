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

/// <summary>Requests pages of data from a local or remote source.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[WinRT.GeneratedBindableCustomProperty([nameof(FirstPageCommand), nameof(PreviousPageCommand), nameof(NextPageCommand), nameof(LastPageCommand)], [])]
public partial class DataPager : Control
{
    /// <summary>Property for <see cref="PaginationState"/>.</summary>
    public static readonly DependencyProperty PaginationStateProperty = DependencyProperty.Register(
        nameof(PaginationState),
        typeof(PaginationState),
        typeof(DataPager),
        new(null, static (d, _) => ((DataPager)d).OnPaginationStateChanged()));

    /// <summary>Initializes a new instance of the <see cref="DataPager"/> class.</summary>
    public DataPager()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DataPager));
        var commands = PagingRules.CreateCommands(() => PaginationState, MoveToPage);
        _firstPageCommand = commands.First;
        _previousPageCommand = commands.Previous;
        _nextPageCommand = commands.Next;
        _lastPageCommand = commands.Last;
    }

    /// <summary>Checks the commands again for the new page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnPaginationStateChanged() =>
        StateCommand.RaiseAll(_firstPageCommand, _previousPageCommand, _nextPageCommand, _lastPageCommand);
}
