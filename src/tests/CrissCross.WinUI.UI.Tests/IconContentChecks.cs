// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Markup;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the visual state of a button that has an icon with a plain model of its icon and content.</summary>
internal static class IconContentChecks
{
    /// <summary>A template that has only the icon states.</summary>
    private const string Markup =
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         TargetType="Button">
          <Grid>
            <VisualStateManager.VisualStateGroups>
              <VisualStateGroup x:Name="IconStates">
                <VisualState x:Name="NoIcon" />
                <VisualState x:Name="IconOnly" />
                <VisualState x:Name="IconAndContent" />
              </VisualStateGroup>
            </VisualStateManager.VisualStateGroups>
          </Grid>
        </ControlTemplate>
        """;

    /// <summary>Checks the state follows the icon and the content, before and after the template is applied.</summary>
    /// <typeparam name="T">The button type.</typeparam>
    /// <param name="create">Creates a button.</param>
    /// <param name="setIcon">Sets or removes the icon.</param>
    /// <returns>True when the state always matches.</returns>
    internal static Task<bool> FollowsTheIconAndContent<T>(Func<T> create, Action<T, bool> setIcon)
        where T : NativeButton
    {
        var content = Gen.OneOf(null, string.Empty, "text");
        var steps = Gen.Select(Gen.Bool, content, static (hasIcon, text) => new IconAndText(hasIcon, text)).Array[1, 6];
        return ShownSamples.Sample(
            steps,
            (panel, sequence) =>
            {
                var button = create();
                setIcon(button, sequence[0].HasIcon);
                button.Content = sequence[0].Text;
                button.Template = (NativeTemplate)XamlReader.Load(Markup);
                _ = ShownSamples.Place(panel, button);
                foreach (var step in sequence)
                {
                    setIcon(button, step.HasIcon);
                    button.Content = step.Text;
                    var shown = step.Text is null or "" ? "IconOnly" : "IconAndContent";
                    var expected = step.HasIcon ? shown : "NoIcon";
                    if (ShownSamples.State(button, "NoIcon", "IconOnly", "IconAndContent") != expected)
                    {
                        return false;
                    }
                }

                return true;
            });
    }
}
