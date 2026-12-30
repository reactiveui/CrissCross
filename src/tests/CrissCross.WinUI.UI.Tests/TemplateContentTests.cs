// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Border = Microsoft.UI.Xaml.Controls.Border;
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
using ItemsControl = Microsoft.UI.Xaml.Controls.ItemsControl;

#if REACTIVE_SHIM
using TemplateContent = CrissCross.Reactive.WinUI.UI.Controls.TemplateContent;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TemplateContent = CrissCross.WinUI.UI.Controls.TemplateContent;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>TemplateContent</c> frees.</summary>
public sealed class TemplateContentTests
{
    /// <summary>Releasing takes the elements out of presenters and lists, and leaves other parts alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_EmptiesPresentersAndLists()
    {
        var presenter = new ContentPresenter { Content = new Border() };
        var items = new ItemsControl { ItemsSource = new[] { "one" } };
        var child = new Border();
        var other = new Border { Child = child };
        var content = new TemplateContent();
        content.Track(presenter);
        content.Track(items);
        content.Track(other);
        content.Track(null);

        content.Release();

        await Assert.That(presenter.Content).IsNull();
        await Assert.That(items.ItemsSource).IsNull();
        await Assert.That(other.Child).IsSameReferenceAs(child);
    }
}
