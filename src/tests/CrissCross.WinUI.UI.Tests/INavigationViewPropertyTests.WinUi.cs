// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of navigation items that need WinUI.</summary>
public sealed partial class INavigationViewPropertyTests
{
    /// <summary>Verifies an item without a tag takes its text as the tag, and a tag that was set stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsureTargetPageTag_GivesABlankTagItsName() =>
        await Assert.That(await UiProperty.Sample(
                    static () => 0,
                    Gen.Select(
                        Gen.Char['a', 'z'].Array[1, 8],
                        Gen.Char['a', 'z'].Array[0, 8],
                        static (firstValue, secondValue) => new ContentAndTag(firstValue, secondValue)),
                    static (_, value) =>
            {
                var content = new string(value.Content);
                var tag = new string(value.Tag);
                using var item = new NavigationViewItem { Content = content, TargetPageTag = tag };
                item.EnsureTargetPageTag();
                return item.TargetPageTag.AsSpan().SequenceEqual(tag.Length == 0 ? content : tag);
            })).IsTrue();
}
