// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Makes control templates from markup, for controls whose parts a template of an app may leave out.</summary>
internal static class InlineTemplate
{
    /// <summary>The namespace of the elements.</summary>
    private const string Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

    /// <summary>The namespace of the markup language.</summary>
    private const string Language = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>Makes a template that shows the given elements in a grid.</summary>
    /// <param name="parts">The markup of the elements.</param>
    /// <returns>The template.</returns>
    internal static NativeTemplate Of(string parts) =>
        (NativeTemplate)XamlReader.Load(
            $"<ControlTemplate xmlns=\"{Presentation}\" xmlns:x=\"{Language}\"><Grid>{parts}</Grid></ControlTemplate>");
}
