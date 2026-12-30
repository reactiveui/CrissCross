// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Creates a hyperlink to web pages, files, email addresses, locations in the same page, or anything else a
/// URL can address.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Anchor : System.Windows.Controls.Button, IStyledButton
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly DependencyProperty NavigateUriProperty = HyperlinkButton.NavigateUriProperty.AddOwner(typeof(Anchor));

    /// <summary>The values that change while the instance is in use.</summary>
    private readonly HyperlinkButtonState _state = new() { Launcher = HyperlinkButton.Start };

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => (GetValue(NavigateUriProperty) as string) ?? string.Empty;
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Opens the address when the button is clicked.</summary>
    protected override void OnClick()
    {
        base.OnClick();
        HyperlinkButton.Open(NavigateUri, _state.Launcher);
    }
}
