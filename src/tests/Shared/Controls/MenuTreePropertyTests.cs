// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>MenuTree</c>.</summary>
public sealed class MenuTreePropertyTests
{
    /// <summary>Each item comes before its children, the menu before the footer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Walk_GoesDepthFirst() =>
        await Assert.That(static () => Gen.Int[0, 3].Array[0, 4].Sample(static sizes =>
        {
            List<object> menu = [];
            Dictionary<object, List<object>> children = [];
            List<object> expected = [];
            foreach (var size in sizes)
            {
                var item = new object();
                var below = new List<object>(Array.ConvertAll(new int[size], static _ => new object()));
                menu.Add(item);
                children[item] = below;
                expected.Add(item);
                expected.AddRange(below);
            }

            var last = new object();
            expected.Add(last);
            return MenuTree.Walk<object>(menu, new[] { last }, item => children.GetValueOrDefault(item)).SequenceEqual(expected);
        })).ThrowsNothing();
}
