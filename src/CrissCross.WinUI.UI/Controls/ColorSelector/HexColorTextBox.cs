// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Displays and edits the selected color as hexadecimal text.</summary>
/// <seealso cref="PickerControlBase" />
[TemplatePart(Name = TextBoxPart, Type = typeof(NativeTextBox))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class HexColorTextBox : Control, IColorPickerHost
{
    /// <summary>Property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = DependencyProperty.Register(
        nameof(ColorState),
        typeof(ColorState),
        typeof(HexColorTextBox),
        ColorPickers.ColorStateMetadata());

    /// <summary>Property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
        nameof(SelectedColor),
        typeof(Color),
        typeof(HexColorTextBox),
        ColorPickers.SelectedColorMetadata());

    /// <summary>Property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
        nameof(Color),
        typeof(NotifyableColor),
        typeof(HexColorTextBox),
        new(null));

    /// <summary>Property for <see cref="ShowAlpha"/>.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(HexColorTextBox),
        new(true, static (d, _) => ((HexColorTextBox)d).UpdateText()));

    /// <summary>The name of the text box in the template.</summary>
    private const string TextBoxPart = "PART_TextBox";

    /// <summary>Connects the text box and the color.</summary>
    private readonly HexTextEditor _editor;

    /// <summary>The values that change.</summary>
    private PickerControlBaseState _picker = ColorPickers.NewState();

    /// <summary>Initializes a new instance of the <see cref="HexColorTextBox"/> class.</summary>
    public HexColorTextBox()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(HexColorTextBox));
        _editor = new(color => SelectedColor = color, isLive: false);
        _ = RegisterPropertyChangedCallback(SelectedColorProperty, static (d, _) => ((HexColorTextBox)d).UpdateText());
    }

    /// <summary>Gets or sets a value indicating whether the hexadecimal text includes the alpha channel.</summary>
    /// <value>True to include the color's opacity; otherwise, false. The default is true.</value>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc/>
    ref PickerControlBaseState IColorPickerHost.PickerState => ref _picker;

    /// <inheritdoc/>
    NotifyableColor? IColorPickerHost.ExistingColor => GetValue(ColorProperty) as NotifyableColor;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // Reading the model creates it, which connects the bindings of the template.
        _ = Color;
        _editor.Attach(GetTemplateChild(TextBoxPart) as NativeTextBox, SelectedColor, ShowAlpha);
    }

    /// <inheritdoc/>
    void IColorPickerHost.OnComponentsChanged()
    {
        // Nothing but the channel model follows the channels.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IColorPickerHost.RaiseColorChanged(Windows.UI.Color color) => ColorChanged?.Invoke(this, new(color));

    /// <summary>Shows the current color.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateText() => _editor.Update(SelectedColor, ShowAlpha);
}
