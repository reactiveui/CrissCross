// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data;
using Avalonia.Media;
using CsCheck;
using Border = Avalonia.Controls.Border;
using Panel = Avalonia.Controls.Panel;
using StackPanel = Avalonia.Controls.StackPanel;
using WrapPanel = Avalonia.Controls.WrapPanel;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>ControlExtensions</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ControlExtensionsPropertyTests
{
    /// <summary>Checks a control is found above and below in a tree of any depth.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlExtensions_FindParentsAndChildren()
    {
        const int deepest = 5;
        Gen.Int[0, deepest].Sample(
            static depth =>
            {
                var root = new StackPanel();
                Panel current = root;
                for (var level = 0; level < depth; level++)
                {
                    var next = new WrapPanel();
                    current.Children.Add(new Border());
                    current.Children.Add(next);
                    current = next;
                }

                var leaf = new global::Avalonia.Controls.Button();
                current.Children.Add(leaf);
                return ReferenceEquals(leaf.FindParent(typeof(StackPanel)), root)
                    && ReferenceEquals(root.FindChild(typeof(global::Avalonia.Controls.Button)), leaf)
                    && root.FindChild(typeof(global::Avalonia.Controls.TextBox)) is null
                    && root.FindParent(typeof(StackPanel)) is null;
            },
            threads: 1);

        var lone = new Border();
        await Assert.That(lone.FindChild(typeof(Border))).IsNull();
        await Assert.That(lone.GetBoundsRelativeToRoot()).IsEqualTo(default(global::Avalonia.Rect));
        using var host = new ControlHost(lone);
        await Assert.That(lone.GetBoundsRelativeToRoot().Size).IsEqualTo(lone.Bounds.Size);
    }
}
