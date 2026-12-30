// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Button that opens a URL in a web browser.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class HyperlinkButton : System.Windows.Controls.Button, IStyledButton
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly DependencyProperty NavigateUriProperty = DependencyProperty.Register(
        nameof(NavigateUri),
        typeof(string),
        typeof(HyperlinkButton),
        new(string.Empty));

    /// <summary>The values that change while the instance is in use.</summary>
    private readonly HyperlinkButtonState _state = new() { Launcher = Start };

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => (GetValue(NavigateUriProperty) as string) ?? string.Empty;
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Hands an address to a launcher. An empty or unusable address, or a failed launch, does nothing.</summary>
    /// <param name="navigateUri">The address.</param>
    /// <param name="launcher">What starts the program for the address.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Open(string navigateUri, Action<ProcessStartInfo> launcher) =>
        LinkStart.Open(navigateUri, launcher, "CrissCross.WPF.UI.HyperlinkButton");

    /// <summary>Hands an address to the Windows shell, which opens the program registered for it.</summary>
    /// <param name="startInfo">What to start.</param>
    [ExcludeFromCodeCoverage]
    internal static void Start(ProcessStartInfo startInfo) => _ = Process.Start(startInfo);

    /// <summary>Called when a <see cref="T:System.Windows.Controls.Button" /> is clicked.</summary>
    protected override void OnClick()
    {
        base.OnClick();
        Open(NavigateUri, _state.Launcher);
    }
}
