// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the parts a navigation view can be given and have taken away.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The number of templates with a presenter given to a navigation view in turn.</summary>
    private const int Templates = 2;

    /// <summary>The template part that presents a navigation view's pages.</summary>
    private const string PresenterPart = "PART_NavigationViewContentPresenter";

    /// <summary>The search box, breadcrumb bar and title bar can be given and taken away again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Parts_CanBeGivenAndTakenAway()
    {
        var scene = new NavigationScene();
        var box = new AutoSuggestBox();
        var bar = new BreadcrumbBar();
        var title = new TitleBar();

        scene.View.AutoSuggestBox = box;
        scene.View.BreadcrumbBar = bar;
        scene.View.TitleBar = title;
        scene.View.IsPaneOpen = true;
        var open = title.Margin;
        scene.View.IsPaneOpen = false;
        var closed = title.Margin;
        scene.View.AutoSuggestBox = null;
        scene.View.BreadcrumbBar = null;
        await Assert.That(open != closed && scene.View.AutoSuggestBox is null && scene.View.BreadcrumbBar is null).IsTrue();
    }

    /// <summary>A navigation view takes a second template after one that has no parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_TakesATemplateAfterOneWithoutParts()
    {
        using var view = new NavigationView { Template = new(typeof(NavigationView)) };
        var first = view.ApplyTemplate();
        for (var index = 0; index < Templates; index++)
        {
            view.Template = new(typeof(NavigationView)) { VisualTree = new(typeof(NavigationViewContentPresenter), PresenterPart) };
            _ = view.ApplyTemplate();
        }

        await Assert.That(!first).IsTrue();
    }
}
