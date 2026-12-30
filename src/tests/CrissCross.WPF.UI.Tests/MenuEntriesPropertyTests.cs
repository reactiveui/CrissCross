// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>MenuEntries</c>.</summary>
public sealed class MenuEntriesPropertyTests
{
    /// <summary>The menu ends up holding the items of a list, or a single value, and nothing it held before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_HoldsTheSource() =>
        await Assert.That(static () => Gen.Select(Gen.Int.Array[0, 5], Gen.Int.Array[0, 5], Drawn.Of).Sample(static (held, source) =>
        {
            var menu = new List<object>(Array.ConvertAll(held, static value => (object)value));
            MenuEntries.Replace(menu, source);
            var listed = menu.ConvertAll(static value => (int)value).ToArray().AsSpan().SequenceEqual(source);
            MenuEntries.Replace(menu, "one");
            var single = menu.Count == 1 && Equals(menu[0], "one");
            MenuEntries.Replace(menu, null);
            return listed && single && menu.Count == 0;
        })).ThrowsNothing();
}
