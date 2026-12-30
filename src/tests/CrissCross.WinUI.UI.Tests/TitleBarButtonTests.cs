// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the parameter and the hover of <see cref="TitleBarButton"/>.</summary>
public sealed class TitleBarButtonTests
{
    /// <summary>The kind of the button is what its command receives.</summary>
    /// <param name="type">The kind.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TitleBarButtonType.Close)]
    [Arguments(TitleBarButtonType.Help)]
    [Arguments(TitleBarButtonType.Minimize)]
    public async Task ButtonType_BecomesTheCommandParameter(TitleBarButtonType type)
    {
        var button = new TitleBarButton { ButtonType = type };

        await Assert.That(button.CommandParameter).IsEqualTo(type);
    }

    /// <summary>Removing the hover brings back the background that code had set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveHover_RestoresALocalBackground()
    {
        var normal = new SolidColorBrush(Microsoft.UI.Colors.Red);
        var button = new TitleBarButton { Background = normal, MouseOverBackground = new SolidColorBrush(Microsoft.UI.Colors.Blue) };

        button.Hover();
        var hovered = button.Background;
        button.RemoveHover();

        await Assert.That(hovered).IsSameReferenceAs(button.MouseOverBackground);
        await Assert.That(button.Background).IsSameReferenceAs(normal);
    }

    /// <summary>Removing the hover of a button whose background comes from its style leaves no local value behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveHover_WithoutALocalBackground_ReturnsToTheStyle()
    {
        var button = new TitleBarButton { MouseOverBackground = new SolidColorBrush(Microsoft.UI.Colors.Blue) };

        button.Hover();
        button.RemoveHover();

        await Assert.That(button.ReadLocalValue(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty))
            .IsSameReferenceAs(Microsoft.UI.Xaml.DependencyProperty.UnsetValue);
    }
}
