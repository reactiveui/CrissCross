// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what <c>NavigationView</c> keeps of an item once the item leaves its menus.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>A path saved on the way back to an earlier item loses the items that are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedItems_LeaveTheSavedPaths()
    {
        var scene = new NavigationScene();
        var bar = new BreadcrumbBar();
        scene.View.BreadcrumbBar = bar;
        var walked = scene.View.NavigateWithHierarchy(typeof(Border))
            && scene.View.NavigateWithHierarchy(typeof(TextBlock))
            && scene.View.NavigateWithHierarchy(typeof(Button))
            && scene.View.NavigateWithHierarchy(typeof(Border));
        scene.View.MenuItems.Remove(scene.Items[1]);
        await Assert.That(walked && Shows(bar, scene, [0]) && scene.View.GoBack() && Shows(bar, scene, [1 + 1])).IsTrue();
    }

    /// <summary>A derived view may pass the mouse down handler no event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMouseDown_AcceptsNoEvent()
    {
        var scene = new NavigationScene();
        scene.View.ExposedOnMouseDown(null!);
        await Assert.That(scene.Selected == -1).IsTrue();
    }
}
