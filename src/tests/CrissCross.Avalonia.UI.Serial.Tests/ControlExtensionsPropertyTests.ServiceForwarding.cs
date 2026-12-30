// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif
using static CrissCross.Avalonia.UI.Tests.ServiceForwardingPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using CheckBox = Avalonia.Controls.CheckBox;
using Rect = Avalonia.Rect;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ControlExtensions</c>.</summary>
public sealed partial class ControlExtensionsPropertyTests
{
    /// <summary>Checks a control is found by type above and below, at any depth, and placed relative to the root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ControlSearches_FindByType()
    {
        Gen.Select(Gen.Int[1, Deepest], Gen.Int[0, Longest], Drawn.Of).Sample(
            static (depth, offset) =>
            {
                var leaf = new Button { Width = Longest, Height = Longest };
                Control top = leaf;
                for (var i = 0; i < depth; i++)
                {
                    top = new StackPanel { Children = { new TextBox(), top } };
                }

                var root = new Border { Child = top, Padding = new(offset, offset, 0, 0) };
                var window = new global::Avalonia.Controls.Window { Content = root };
                window.Show();
                window.UpdateLayout();
                var bounds = root.GetBoundsRelativeToRoot();
                var isFound = ReferenceEquals(top.FindChild(typeof(Button)), leaf)
                    && top.FindChild(typeof(CheckBox)) is null
                    && leaf.FindChild(typeof(Button)) is null
                    && ReferenceEquals(leaf.FindParent(typeof(Border)), root)
                    && leaf.FindParent(typeof(CheckBox)) is null
                    && leaf.GetBoundsRelativeToRoot().Size == leaf.Bounds.Size
                    && bounds == new Rect(root.Bounds.Position, root.Bounds.Size);
                window.Close();
                return isFound;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new Border().GetBoundsRelativeToRoot()).IsEqualTo(default(Rect));
    }
}
