// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Makes a template that only holds visual states, for a subclass that cannot take the themed style.</summary>
internal static class StateTemplate
{
    /// <summary>Makes the template.</summary>
    /// <param name="groups">The names of the states of each group, separated by spaces.</param>
    /// <returns>The template.</returns>
    internal static ControlTemplate Of(params ReadOnlySpan<string> groups)
    {
        var text = new System.Text.StringBuilder(
            "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
            + "<Grid><VisualStateManager.VisualStateGroups>");
        foreach (var group in groups)
        {
            _ = text.Append("<VisualStateGroup>");
            foreach (var state in group.Split(' '))
            {
                _ = text.Append("<VisualState x:Name=\"").Append(state).Append("\" />");
            }

            _ = text.Append("</VisualStateGroup>");
        }

        return (ControlTemplate)XamlReader.Load(text.Append("</VisualStateManager.VisualStateGroups></Grid></ControlTemplate>").ToString());
    }
}
