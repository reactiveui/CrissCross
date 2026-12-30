// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Names another control. The access key of the label moves the focus to that control.</summary>
/// <remarks>In text content, the character after an underscore is the access key.</remarks>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplatePart(Name = PartAccessText, Type = typeof(AccessText))]
[TemplateVisualState(GroupName = "ContentStates", Name = TextState)]
[TemplateVisualState(GroupName = "ContentStates", Name = ElementState)]
public partial class Label : ContentControl
{
    /// <summary>Identifies the <see cref="Target"/> dependency property.</summary>
    public static readonly DependencyProperty TargetProperty = DependencyProperty.Register(
        nameof(Target),
        typeof(UIElement),
        typeof(Label),
        new(null));

    /// <summary>The template part that shows text content.</summary>
    private const string PartAccessText = "PART_AccessText";

    /// <summary>The state for text content.</summary>
    private const string TextState = "TextContent";

    /// <summary>The state for all other content.</summary>
    private const string ElementState = "ElementContent";

    /// <summary>The values that change.</summary>
    private LabelState _state;

    /// <summary>Initializes a new instance of the <see cref="Label"/> class.</summary>
    public Label()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Label));
        AccessKeyInvoked += OnAccessKeyInvoked;
    }

    /// <summary>Gets or sets the control that gets the focus when the user presses the access key.</summary>
    public UIElement? Target
    {
        get => (UIElement?)GetValue(TargetProperty);
        set => SetValue(TargetProperty, value);
    }

    /// <summary>Gives the focus to the target of a label.</summary>
    /// <param name="label">The label.</param>
    /// <returns>Whether a target took the focus.</returns>
    internal static bool FocusTarget(Label label) => label.Target is { } target && target.Focus(FocusState.Keyboard);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with { AccessText = GetTemplateChild(PartAccessText) as AccessText };
        UpdateContent();
    }

    /// <inheritdoc />
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateContent();
    }

    /// <inheritdoc />
    protected override void OnContentTemplateChanged(DataTemplate oldContentTemplate, DataTemplate newContentTemplate)
    {
        base.OnContentTemplateChanged(oldContentTemplate, newContentTemplate);
        UpdateContent();
    }

    /// <summary>Moves the focus to the target.</summary>
    /// <param name="sender">The label.</param>
    /// <param name="e">The event data.</param>
    [ExcludeFromCodeCoverage]
    private static void OnAccessKeyInvoked(UIElement sender, AccessKeyInvokedEventArgs e) => e.Handled |= FocusTarget((Label)sender);

    /// <summary>Shows text content with its access key, or other content as it is.</summary>
    private void UpdateContent()
    {
        var text = ContentTemplate is null && ContentTemplateSelector is null ? Content as string : null;
        if (_state.AccessText is not null)
        {
            _state.AccessText.Text = text ?? string.Empty;
        }

        _ = VisualStateManager.GoToState(this, text is null ? ElementState : TextState, false);
    }
}
