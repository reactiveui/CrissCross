// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Labels a column and lets the user resize it.</summary>
[TemplatePart(Name = PartHeaderGripper, Type = typeof(Thumb))]
[TemplateVisualState(GroupName = "RoleStates", Name = "NormalRole")]
[TemplateVisualState(GroupName = "RoleStates", Name = "FloatingRole")]
[TemplateVisualState(GroupName = "RoleStates", Name = "PaddingRole")]
[DebuggerDisplay("{GetType().Name,nq}, {Role,nq}")]
public partial class GridViewColumnHeader : ButtonBase
{
    /// <summary>Identifies the <see cref="Role"/> dependency property.</summary>
    public static readonly DependencyProperty RoleProperty = DependencyProperty.Register(
        nameof(Role),
        typeof(GridViewColumnHeaderRole),
        typeof(GridViewColumnHeader),
        new(GridViewColumnHeaderRole.Normal, static (d, _) => ((GridViewColumnHeader)d).UpdateRoleState()));

    /// <summary>The name of the resize handle in the template.</summary>
    private const string PartHeaderGripper = "PART_HeaderGripper";

    /// <summary>The values that change.</summary>
    private GridViewColumnHeaderState _state;

    /// <summary>Initializes a new instance of the <see cref="GridViewColumnHeader"/> class.</summary>
    public GridViewColumnHeader() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(GridViewColumnHeader));

    /// <summary>Gets what the header is used for.</summary>
    public GridViewColumnHeaderRole Role
    {
        get => (GridViewColumnHeaderRole)GetValue(RoleProperty);
        internal set => SetValue(RoleProperty, value);
    }

    /// <summary>Gets the column that the header labels, or <c>null</c> for the header after the last column.</summary>
    public GridViewColumn? Column
    {
        get => _state.Column;
        internal set => _state = _state with { Column = value };
    }

    /// <summary>Gets a value indicating whether the user is resizing the column.</summary>
    internal bool IsResizing
    {
        get => _state.IsResizing;
        private set => _state = _state with { IsResizing = value };
    }

    /// <summary>Remembers that the user holds the resize handle.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    internal void OnGripperDragStarted(object sender, DragStartedEventArgs e) => IsResizing = true;

    /// <summary>Remembers that the user released the resize handle.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    internal void OnGripperDragCompleted(object sender, DragCompletedEventArgs e) => IsResizing = false;

    /// <summary>Changes the column width by the distance that the handle moved.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The drag data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void OnGripperDragDelta(object sender, DragDeltaEventArgs e) =>
        Column?.Width = Math.Max(0D, Column.ActualWidth + e.HorizontalChange);

    /// <summary>Fits the column to its content.</summary>
    /// <param name="sender">The resize handle.</param>
    /// <param name="e">The event data.</param>
    internal void OnGripperDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        Column?.FitToContent();
        e.Handled = true;
    }

    /// <summary>Connects the resize handle of the new template.</summary>
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_state.Gripper is { } previous)
        {
            previous.DragStarted -= OnGripperDragStarted;
            previous.DragDelta -= OnGripperDragDelta;
            previous.DragCompleted -= OnGripperDragCompleted;
            previous.DoubleTapped -= OnGripperDoubleTapped;
        }

        _state = _state with { Gripper = GetTemplateChild(PartHeaderGripper) as Thumb };
        if (_state.Gripper is { } current)
        {
            current.DragStarted += OnGripperDragStarted;
            current.DragDelta += OnGripperDragDelta;
            current.DragCompleted += OnGripperDragCompleted;
            current.DoubleTapped += OnGripperDoubleTapped;
        }

        UpdateRoleState();
    }

    /// <summary>Shows the visual state of the current role.</summary>
    private void UpdateRoleState()
    {
        var state = Role switch
        {
            GridViewColumnHeaderRole.Floating => "FloatingRole",
            GridViewColumnHeaderRole.Padding => "PaddingRole",
            _ => "NormalRole",
        };
        _ = VisualStateManager.GoToState(this, state, false);
    }
}
