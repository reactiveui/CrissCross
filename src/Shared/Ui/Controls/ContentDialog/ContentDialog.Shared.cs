// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class ContentDialog
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(object),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="TitleTemplate"/>.</summary>
    public static readonly DependencyProperty TitleTemplateProperty = DependencyProperty.Register(
        nameof(TitleTemplate),
        typeof(DataTemplate),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="DialogWidth"/>.</summary>
    public static readonly DependencyProperty DialogWidthProperty = DependencyProperty.Register(
        nameof(DialogWidth),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogHeight"/>.</summary>
    public static readonly DependencyProperty DialogHeightProperty = DependencyProperty.Register(
        nameof(DialogHeight),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogMaxWidth"/>.</summary>
    public static readonly DependencyProperty DialogMaxWidthProperty = DependencyProperty.Register(
        nameof(DialogMaxWidth),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="DialogMaxHeight"/>.</summary>
    public static readonly DependencyProperty DialogMaxHeightProperty = DependencyProperty.Register(
        nameof(DialogMaxHeight),
        typeof(double),
        typeof(ContentDialog),
        new(double.PositiveInfinity));

    /// <summary>Property for <see cref="CloseButtonText"/>.</summary>
    public static readonly DependencyProperty CloseButtonTextProperty = DependencyProperty.Register(
        nameof(CloseButtonText),
        typeof(string),
        typeof(ContentDialog),
        new("Close"));

    /// <summary>Property for <see cref="PrimaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonIconProperty = DependencyProperty.Register(
        nameof(PrimaryButtonIcon),
        typeof(UiIcon),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="SecondaryButtonIcon"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonIconProperty = DependencyProperty.Register(
        nameof(SecondaryButtonIcon),
        typeof(UiIcon),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="CloseButtonIcon"/>.</summary>
    public static readonly DependencyProperty CloseButtonIconProperty = DependencyProperty.Register(
        nameof(CloseButtonIcon),
        typeof(UiIcon),
        typeof(ContentDialog),
        new(null));

    /// <summary>Property for <see cref="PrimaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty PrimaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(PrimaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Primary));

    /// <summary>Property for <see cref="SecondaryButtonAppearance"/>.</summary>
    public static readonly DependencyProperty SecondaryButtonAppearanceProperty = DependencyProperty.Register(
        nameof(SecondaryButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="CloseButtonAppearance"/>.</summary>
    public static readonly DependencyProperty CloseButtonAppearanceProperty = DependencyProperty.Register(
        nameof(CloseButtonAppearance),
        typeof(ControlAppearance),
        typeof(ContentDialog),
        new(ControlAppearance.Secondary));

    /// <summary>Property for <see cref="DefaultButton"/>.</summary>
    public static readonly DependencyProperty DefaultButtonProperty = DependencyProperty.Register(
        nameof(DefaultButton),
        typeof(ContentDialogButton),
        typeof(ContentDialog),
        new(ContentDialogButton.Primary));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(IReactiveCommand),
        typeof(ContentDialog),
        new(null));

    /// <summary>The values that change while the instance is in use.</summary>
    private ContentDialogState _state;

    /// <summary>Gets or sets the content shown in the dialog header.</summary>
    /// <value>The title content, or null to leave it unset.</value>
    public object Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the template that renders the title content.</summary>
    /// <value>The title template, or null to use normal WPF content presentation.</value>
    public DataTemplate TitleTemplate
    {
        get => (DataTemplate)GetValue(TitleTemplateProperty);
        set => SetValue(TitleTemplateProperty, value);
    }

    /// <summary>Gets or sets the width limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxWidth
    {
        get => (double)GetValue(DialogMaxWidthProperty);
        set => SetValue(DialogMaxWidthProperty, value);
    }

    /// <summary>Gets or sets the height limit used when laying out the dialog.</summary>
    /// <value>The limit in device-independent units, or positive infinity for no limit.</value>
    public double DialogMaxHeight
    {
        get => (double)GetValue(DialogMaxHeightProperty);
        set => SetValue(DialogMaxHeightProperty, value);
    }

    /// <summary>Gets or sets the space around the dialog.</summary>
    /// <value>The margin on each side in device-independent units.</value>
    public Thickness DialogMargin
    {
        get => (Thickness)GetValue(DialogMarginProperty);
        set => SetValue(DialogMarginProperty, value);
    }

    /// <summary>Gets or sets the text to display on the primary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string PrimaryButtonText
    {
        get => (string)GetValue(PrimaryButtonTextProperty);
        set => SetValue(PrimaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the secondary button.</summary>
    /// <value>The label. An empty string hides the button in the default template.</value>
    public string SecondaryButtonText
    {
        get => (string)GetValue(SecondaryButtonTextProperty);
        set => SetValue(SecondaryButtonTextProperty, value);
    }

    /// <summary>Gets or sets the text to display on the close button.</summary>
    /// <value>The label. The default is <c>Close</c>.</value>
    public string CloseButtonText
    {
        get => (string)GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>Gets or sets the icon on the primary button, or null for no icon.</summary>
    public UiIcon? PrimaryButtonIcon
    {
        get => (UiIcon)GetValue(PrimaryButtonIconProperty);
        set => SetValue(PrimaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the secondary button, or null for no icon.</summary>
    public UiIcon? SecondaryButtonIcon
    {
        get => (UiIcon)GetValue(SecondaryButtonIconProperty);
        set => SetValue(SecondaryButtonIconProperty, value);
    }

    /// <summary>Gets or sets the icon on the close button, or null for no icon.</summary>
    public UiIcon? CloseButtonIcon
    {
        get => (UiIcon)GetValue(CloseButtonIconProperty);
        set => SetValue(CloseButtonIconProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the primary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsPrimaryButtonEnabled
    {
        get => (bool)GetValue(IsPrimaryButtonEnabledProperty);
        set => SetValue(IsPrimaryButtonEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the user can activate the secondary button.</summary>
    /// <value>True to enable the button. The default is true.</value>
    public bool IsSecondaryButtonEnabled
    {
        get => (bool)GetValue(IsSecondaryButtonEnabledProperty);
        set => SetValue(IsSecondaryButtonEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the theme appearance of the primary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Primary"/>.</value>
    public ControlAppearance PrimaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(PrimaryButtonAppearanceProperty);
        set => SetValue(PrimaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the secondary button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance SecondaryButtonAppearance
    {
        get => (ControlAppearance)GetValue(SecondaryButtonAppearanceProperty);
        set => SetValue(SecondaryButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets the theme appearance of the close button.</summary>
    /// <value>The appearance. The default is <see cref="ControlAppearance.Secondary"/>.</value>
    public ControlAppearance CloseButtonAppearance
    {
        get => (ControlAppearance)GetValue(CloseButtonAppearanceProperty);
        set => SetValue(CloseButtonAppearanceProperty, value);
    }

    /// <summary>Gets or sets which button acts as the default action when the user presses Enter.</summary>
    /// <value>The default action. It starts as <see cref="ContentDialogButton.Primary"/>.</value>
    public ContentDialogButton DefaultButton
    {
        get => (ContentDialogButton)GetValue(DefaultButtonProperty);
        set => SetValue(DefaultButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to display the dialog footer and its buttons.</summary>
    /// <value>True to show the footer. The default is true.</value>
    public bool IsFooterVisible
    {
        get => (bool)GetValue(IsFooterVisibleProperty);
        set => SetValue(IsFooterVisibleProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the command the template uses to report which dialog button the user activates.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <summary>Gets or sets the presenter where the dialog appears.</summary>
    /// <value>The host for the dialog, or null when no presenter has been assigned.</value>
    public ContentPresenter? ContentPresenter { get; set; }

    /// <summary>Shows the dialog until a close request succeeds.</summary>
    /// <returns>A task that supplies the result of the successful close request.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no presenter.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<ContentDialogResult> ShowAsync() => ShowAsync(CancellationToken.None);

    /// <summary>Requests to close the dialog with no button result.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Hide() => Hide(ContentDialogResult.None);
}
