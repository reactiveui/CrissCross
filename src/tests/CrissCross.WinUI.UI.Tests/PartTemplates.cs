// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Markup;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Gives controls templates with chosen parts, and clicks buttons as a user would.</summary>
internal static class PartTemplates
{
    /// <summary>The namespace of the controls of the library in markup.</summary>
#if REACTIVE_SHIM
    private const string Controls = "using:CrissCross.Reactive.WinUI.UI.Controls";
#else
    private const string Controls = "using:CrissCross.WinUI.UI.Controls";
#endif

    /// <summary>Makes a template whose root is a grid with the given content.</summary>
    /// <param name="content">The markup of the parts. The prefix <c>c</c> names the controls of the library.</param>
    /// <returns>The template.</returns>
    internal static NativeTemplate Load(string content) =>
        (NativeTemplate)XamlReader.Load(
            "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" "
            + $"xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:c=\"{Controls}\"><Grid>{content}</Grid></ControlTemplate>");

    /// <summary>Takes the template of a shown control away and gives it back, so that it gets new parts.</summary>
    /// <param name="control">The control.</param>
    internal static void Reapply(NativeControl control)
    {
        var template = control.Template;
        control.Template = new();
        _ = control.ApplyTemplate();
        control.Template = template;
        _ = control.ApplyTemplate();
        control.UpdateLayout();
    }

    /// <summary>Clicks a button through its automation peer.</summary>
    /// <param name="button">The button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Click(NativeButton button) =>
        ((IInvokeProvider)new ButtonAutomationPeer(button)).Invoke();
}
