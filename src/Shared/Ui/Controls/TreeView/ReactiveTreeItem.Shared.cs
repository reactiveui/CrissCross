// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.SourceGenerators;
#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using ReactiveList.Collections;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveList.Reactive.Collections;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveList.Collections;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public abstract partial class ReactiveTreeItem : ReactiveObject, IRxObject
{
    /// <summary>Stores the child collection.</summary>
    private readonly ReactiveList<ReactiveTreeItem> _children = [];

    /// <summary>The values that change while the instance is in use.</summary>
    private ReactiveTreeItemState _state;

    /// <summary>Gets or sets a value indicating whether this instance is expanded.</summary>
    /// <value>
    ///   <c>true</c> if this instance is expanded; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isExpanded;

    /// <summary>Gets or sets a value indicating whether this instance is selected.</summary>
    /// <value>
    ///   <c>true</c> if this instance is selected; otherwise, <c>false</c>.
    /// </value>
    [Reactive]
    private bool _isSelected;

    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    [Reactive]
    private UiIcon? _icon;

    /// <summary>The disposables and display name.</summary>
    private RxObjectState _rxState = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="ReactiveTreeItem"/> class.</summary>
    protected ReactiveTreeItem() { }

    /// <summary>Gets the data shown for this node.</summary>
    public abstract object ViewModel { get; }

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _rxState.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _rxState, value);
    }

    /// <summary>Gets a value indicating whether the instance is disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _rxState);

    /// <summary>Gets the subscriptions that are released with this instance.</summary>
    protected CompositeDisposable Disposables => _rxState.Disposables;

    /// <summary>Sets a node's parent to this item and adds it to the list of children.</summary>
    /// <param name="child">The node to attach to this item.</param>
    /// <exception cref="ArgumentNullException">The child is null.</exception>
    public void AddChild(ReactiveTreeItem child)
    {
        ArgumentExceptionHelper.ThrowIfNull(child);

        child._state = child._state with { Parent = this };
        Children.Add(child);
    }

    /// <summary>Removes this node and its subtree from its parent. A root has no parent to remove it from.</summary>
    public void RemoveChild()
    {
        if (_state.Parent is not { } parent)
        {
            return;
        }

        _ = parent.Children.Remove(this);
        _state = _state with { Parent = null };
    }

    /// <summary>Expands this node and each of its ancestors.</summary>
    public void ExpandPath()
    {
        IsExpanded = true;
        _state.Parent?.ExpandPath();
    }

    /// <summary>Collapses this node and each of its ancestors.</summary>
    public void CollapsePath()
    {
        IsExpanded = false;
        _state.Parent?.CollapsePath();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Releases the resources used by the current instance of the class.</summary>
    /// <param name="disposing">A value indicating whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _children.Dispose();
        }

        RxObjectOperations.Dispose(in _rxState, disposing);
    }
}
