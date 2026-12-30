// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Controls;
using HostedWindow = CrissCross.Reactive.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Controls;
using HostedWindow = CrissCross.WinUI.UI.Tests.ApplicationHostServiceTests.HostWindow;
using Page = Microsoft.UI.Xaml.Controls.Page;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using HostedWindow = CrissCross.Reactive.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using HostedWindow = CrissCross.WPF.UI.Tests.HostBuilderMixinsPropertyTests.HostedWindow;
using Page = System.Windows.Controls.Page;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ControlMixins</c> over any tree.</summary>
public sealed class ControlMixinsPropertyTests
{
    /// <summary>The most items and children tried.</summary>
    private const int Most = 4;

    /// <summary>Verifies every item and child gives its values after the first one, once each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlattenAndSelect_GivesEachNodeOnce() =>
        await Assert.That(static () => Gen.Int[0, Most].Array[0, Most].Sample(static children =>
        {
            List<string> expected = [];
            List<string> seen = [];
            List<Node> nodes = [];
            var items = new ReactiveTreeItem[children.Length];
            for (var i = 0; i < children.Length; i++)
            {
                Node parent = new($"{i}");
                items[i] = parent;
                nodes.Add(parent);
                expected.Add($"{i}");
                for (var j = 0; j < children[i]; j++)
                {
                    Node child = new($"{i}.{j}");
                    nodes.Add(child);
                    parent.AddChild(child);
                    expected.Add($"{i}.{j}");
                }
            }

            using (ControlMixins
                .FlattenAndSelect(
                    new IEnumerable<ReactiveTreeItem>[] { items }.ToObservable(),
                    static item => new[] { "first", (string)item.ViewModel }.ToObservable())
                .Subscribe(seen.Add))
            {
                foreach (var node in nodes)
                {
                    node.Dispose();
                }
            }

            seen.Sort(StringComparer.Ordinal);
            expected.Sort(StringComparer.Ordinal);
            return string.Equals(string.Join(' ', seen), string.Join(' ', expected), StringComparison.Ordinal);
        })).ThrowsNothing();

    /// <summary>A tree node that shows its name.</summary>
    private sealed class Node : ReactiveTreeItem
    {
        /// <summary>Initializes a new instance of the <see cref="Node"/> class.</summary>
        /// <param name="name">The name of the node.</param>
        internal Node(string name) => ViewModel = name;

        /// <inheritdoc />
        public override object ViewModel { get; }
    }
}
