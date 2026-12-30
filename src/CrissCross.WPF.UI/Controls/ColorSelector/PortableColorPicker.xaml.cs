// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Represents PortableColorPicker.</summary>
/// <seealso cref="DualPickerControlBase" />
[DebuggerDisplay("{ToString(),nq}")]
public partial class PortableColorPicker : System.Windows.Controls.UserControl, IDualColorPicker
{
    /// <summary>Initializes a new instance of the <see cref="PortableColorPicker"/> class.</summary>
    public PortableColorPicker() => InitializeComponent();
}
