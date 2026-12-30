// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace CrissCross.WPF.Examples.Tests;

/// <summary>Waits for what a window shows.</summary>
internal static class OnScreen
{
    /// <summary>Waits until a host shows a view of a type, loaded and visible.</summary>
    /// <typeparam name="TView">The view.</typeparam>
    /// <param name="host">The control that shows the view.</param>
    /// <returns>True once the view is on screen; false when it never appeared.</returns>
    internal static async Task<bool> Shows<TView>(ContentControl host)
        where TView : FrameworkElement
    {
        var held = await UiWait.Until(host, () => host.Content is TView, ContentControl.ContentProperty);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        return held && host.Content is TView { IsLoaded: true, IsVisible: true };
    }

    /// <summary>Finds the first element of a type below another.</summary>
    /// <typeparam name="TElement">The element.</typeparam>
    /// <param name="root">Where to look.</param>
    /// <returns>The element, or null.</returns>
    internal static TElement? Find<TElement>(DependencyObject root)
        where TElement : DependencyObject
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            var found = child as TElement ?? Find<TElement>(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}
