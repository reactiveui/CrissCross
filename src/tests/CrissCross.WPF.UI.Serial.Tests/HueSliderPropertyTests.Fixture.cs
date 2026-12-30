// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>What the parallel and the serial checks of the class both use.</summary>
public sealed partial class HueSliderPropertyTests
{
    /// <summary>Finds the ring that takes the pointer.</summary>
    /// <param name="root">Where to look.</param>
    /// <returns>The ring.</returns>
    /// <exception cref="InvalidOperationException">The slider has no ring.</exception>
    private static System.Windows.Shapes.Path Circle(DependencyObject root)
    {
        Queue<DependencyObject> queue = new();
        queue.Enqueue(root);
        while (queue.Count > 0)
        {
            var next = queue.Dequeue();
            if (next is System.Windows.Shapes.Path { Data: System.Windows.Media.CombinedGeometry } path)
            {
                return path;
            }

            foreach (var child in LogicalTreeHelper.GetChildren(next))
            {
                if (child is DependencyObject node)
                {
                    queue.Enqueue(node);
                }
            }
        }

        throw new InvalidOperationException("The slider has no ring.");
    }
}
