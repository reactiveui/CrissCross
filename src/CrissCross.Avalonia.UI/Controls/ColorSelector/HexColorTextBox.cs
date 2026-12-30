// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A text box for entering color values, such as hex codes, that stays in step with its <see cref="Color"/> property.</summary>
[System.Diagnostics.DebuggerDisplay("HexColorTextBox: {Color}")]
public partial class HexColorTextBox : global::Avalonia.Controls.TextBox, IIconTextBox
{
    /// <summary>Identifies the <see cref="Color"/> styled property. The default value is red.</summary>
    public static readonly StyledProperty<Color> ColorProperty =
        AvaloniaProperty.Register<HexColorTextBox, Color>(nameof(Color), Colors.Red);

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = TextBox.IconProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="IconPlacement"/>.</summary>
    public static readonly StyledProperty<ElementPlacement> IconPlacementProperty = TextBox.IconPlacementProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="PlaceholderText"/>.</summary>
    public static new readonly StyledProperty<string?> PlaceholderTextProperty = global::Avalonia.Controls.TextBox.PlaceholderTextProperty;

    /// <summary>Property for <see cref="PlaceholderEnabled"/>.</summary>
    public static readonly StyledProperty<bool> PlaceholderEnabledProperty = TextBox.PlaceholderEnabledProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="CurrentPlaceholderEnabled"/>.</summary>
    public static readonly StyledProperty<bool> CurrentPlaceholderEnabledProperty = TextBox.CurrentPlaceholderEnabledProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="ClearButtonEnabled"/>.</summary>
    public static readonly StyledProperty<bool> ClearButtonEnabledProperty = TextBox.ClearButtonEnabledProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="ShowClearButton"/>.</summary>
    public static readonly StyledProperty<bool> ShowClearButtonProperty = TextBox.ShowClearButtonProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly StyledProperty<bool> IsTextSelectionEnabledProperty = TextBox.IsTextSelectionEnabledProperty.AddOwner<HexColorTextBox>();

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> TemplateButtonCommandProperty = TextBox.TemplateButtonCommandProperty.AddOwner<HexColorTextBox>();

    /// <summary>Whether the text or color is being copied, so that the copy does not trigger itself.</summary>
    private UpdateState _state;

    /// <summary>Initializes static members of the <see cref="HexColorTextBox"/> class. It links changes between the color and the text.</summary>
    static HexColorTextBox()
    {
        _ = ColorProperty.Changed.AddClassHandler<HexColorTextBox>(static (x, e) => x.OnColorChanged(e));
        _ = TextProperty.Changed.AddClassHandler<HexColorTextBox>(static (x, e) => x.OnTextChanged(e));
    }

    /// <summary>Initializes a new instance of the <see cref="HexColorTextBox"/> class. The text starts as <c>#FF0000</c>, which is red.</summary>
    public HexColorTextBox()
    {
        TemplateButtonCommand = ReactiveCommand.Create<string?>(OnTemplateButtonClick);
        CurrentPlaceholderEnabled = PlaceholderEnabled;
        Text = "#FF0000";
    }

    /// <summary>Gets or sets the color. Setting it replaces the text with the color's string form. Valid color text sets it; other text leaves it unchanged.</summary>
    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Called when placeholder enabled property changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();

    /// <summary>Writes a new color into the text box.</summary>
    /// <param name="e">The change data, whose new value is the new color.</param>
    private void OnColorChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (_state.IsUpdating)
        {
            return;
        }

        _state = new(true);
        try
        {
            var color = (Color)e.NewValue!;
            Text = color.ToString();
        }
        finally
        {
            _state = default;
        }
    }

    /// <summary>Sets the color from new text when the text can be read as a color.</summary>
    /// <param name="e">The change data, whose new value is the new text. Empty or unreadable text is ignored.</param>
    private void OnTextChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (_state.IsUpdating)
        {
            return;
        }

        _state = new(true);
        try
        {
            var text = (string?)e.NewValue;
            if (!string.IsNullOrEmpty(text) && Color.TryParse(text, out var color))
            {
                Color = color;
            }
        }
        finally
        {
            _state = default;
        }
    }
}
