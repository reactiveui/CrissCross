// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows automation registration tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsAutomationRegistrationFixtures
{
    /// <summary>The window message that asks for an accessibility object.</summary>
    internal const uint GetObjectMessage = 0x003D;

    /// <summary>The object identifier of the root provider.</summary>
    internal const int RootObjectId = -25;

    /// <summary>The error for an element that no longer exists.</summary>
    internal const int ElementUnavailableError = unchecked((int)0x8004_0201);

    /// <summary>The error for an element that cannot be used.</summary>
    internal const int ElementDisabledError = unchecked((int)0x8004_0200);

    /// <summary>The error for an argument that is not valid.</summary>
    internal const int InvalidArgumentError = unchecked((int)0x8007_0057);
}
