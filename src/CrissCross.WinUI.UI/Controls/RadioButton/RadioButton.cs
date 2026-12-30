// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A radio button in the style of this library.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class RadioButton : Microsoft.UI.Xaml.Controls.RadioButton
{
    /// <summary>Initializes a new instance of the <see cref="RadioButton"/> class.</summary>
    public RadioButton()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(RadioButton));
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Hand);
    }
}
