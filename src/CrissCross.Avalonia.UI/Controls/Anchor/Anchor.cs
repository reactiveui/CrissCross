// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using Avalonia;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Creates a hyperlink to web pages, files, email addresses, locations in the same page, or anything else a
/// URL can address.</summary>
[System.Diagnostics.DebuggerDisplay("Anchor: {NavigateUri}")]
public class Anchor : global::Avalonia.Controls.Button, IHyperlinkControl
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly StyledProperty<string> NavigateUriProperty =
        HyperlinkButton.NavigateUriProperty.AddOwner<Anchor>();

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => GetValue(NavigateUriProperty);
        set => SetValue(NavigateUriProperty, value);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        base.OnClick();
        HyperlinkButton.Open(NavigateUri, Process.Start);
    }
}
