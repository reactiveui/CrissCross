// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows automation announcement tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsAutomationAnnouncementFixtures
{
    /// <summary>The focus changed event.</summary>
    internal const int FocusChanged = 20_005;

    /// <summary>The text selection changed event.</summary>
    internal const int SelectionChanged = 20_014;

    /// <summary>The text changed event.</summary>
    internal const int TextChanged = 20_015;

    /// <summary>The live region changed event.</summary>
    internal const int LiveRegionChanged = 20_024;

    /// <summary>The name property.</summary>
    internal const int NameProperty = 30_005;

    /// <summary>The message that asks a window for its accessibility object.</summary>
    internal const uint GetObject = 0x003D;

    /// <summary>The object asked for when the root provider is wanted.</summary>
    internal const nint RootObject = -25;

    /// <summary>The answer the recorded provider call gives.</summary>
    internal const nint Answer = 7;

    /// <summary>Creates calls that record what they are asked to do.</summary>
    /// <param name="calls">Receives one entry for each call.</param>
    /// <returns>The calls.</returns>
    internal static WindowsAutomationCalls Record(List<string> calls) => new()
    {
        RaiseEvent = (_, eventId) => calls.Add($"event {eventId}"),
        RaisePropertyChanged = (_, property, oldValue, newValue) => calls.Add($"property {property} {oldValue} {newValue}"),
        RaiseChildrenChanged = _ => calls.Add("children"),
        HostProvider = _ =>
        {
            calls.Add("host");
            return null;
        },
        ReturnProvider = (_, _, _, _) =>
        {
            calls.Add("answer");
            return Answer;
        },
    };
}
