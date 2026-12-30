// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Clicks a button the way an accessibility tool does.</summary>
internal static class Click
{
    /// <summary>Clicks the named button below an element.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="name">The name of the button in the template.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Part(DependencyObject root, string name) => On(TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(root, name)!);

    /// <summary>Clicks a button.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void On(UIElement button) =>
        ((IInvokeProvider)FrameworkElementAutomationPeer.CreatePeerForElement(button).GetPattern(PatternInterface.Invoke)).Invoke();
}
