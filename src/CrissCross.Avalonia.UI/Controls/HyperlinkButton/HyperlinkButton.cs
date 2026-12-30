// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Avalonia;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Button that opens a URL in a web browser.</summary>
[System.Diagnostics.DebuggerDisplay("HyperlinkButton: {NavigateUri}")]
public class HyperlinkButton : global::Avalonia.Controls.Button, IHyperlinkControl
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly StyledProperty<string> NavigateUriProperty = AvaloniaProperty.Register<
        HyperlinkButton,
        string
    >(nameof(NavigateUri), string.Empty);

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => GetValue(NavigateUriProperty);
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Opens an absolute address with the program the system has for it. Anything else is left alone.</summary>
    /// <param name="navigateUri">The address.</param>
    /// <param name="launch">Starts the program.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Open(string navigateUri, Func<ProcessStartInfo, Process?> launch) =>
        LinkStart.Open(navigateUri, startInfo => _ = launch(startInfo), "CrissCross.Avalonia.UI.HyperlinkButton");

    /// <summary>Called when a <see cref="T:Avalonia.Controls.Button" /> is clicked.</summary>
    protected override void OnClick()
    {
        base.OnClick();
        Open(NavigateUri, Process.Start);
    }
}
