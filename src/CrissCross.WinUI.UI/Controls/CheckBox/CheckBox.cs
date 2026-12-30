// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A check box in the style of this library. It takes less space when it has no content.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class CheckBox : Microsoft.UI.Xaml.Controls.CheckBox
{
    /// <summary>The minimum width without content.</summary>
    private const double EmptyMinWidth = 30D;

    /// <summary>The values that change.</summary>
    private CheckBoxState _state;

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(CheckBox));
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
        UpdateMinWidth();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateMinWidth();
    }

    /// <summary>Narrows an empty check box, unless the application set its minimum width.</summary>
    private void UpdateMinWidth()
    {
        var isEmpty = Content is null or "";
        if (isEmpty == _state.IsNarrow)
        {
            return;
        }

        if (isEmpty && ReadLocalValue(MinWidthProperty) == DependencyProperty.UnsetValue)
        {
            _state = _state with { IsNarrow = true };
            MinWidth = EmptyMinWidth;
            return;
        }

        if (_state.IsNarrow && DoubleComparison.AreClose(MinWidth, EmptyMinWidth))
        {
            ClearValue(MinWidthProperty);
        }

        _state = _state with { IsNarrow = false };
    }
}
