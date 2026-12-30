// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using TreeGridHeader = CrissCross.Reactive.WinUI.UI.Controls.TreeGridHeader;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using TreeGridHeader = CrissCross.WinUI.UI.Controls.TreeGridHeader;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TreeGridHeader"/>.</summary>
public sealed partial class TreeGridHeaderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TreeGridHeader(),
                SettingCheck.Of<TreeGridHeader, string>(nameof(TreeGridHeader.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<TreeGridHeader, string>(
                    nameof(TreeGridHeader.Title),
                    Gen.String,
                    static (owner, value) => owner.SetValue(TreeGridHeader.TitleProperty, value),
                    static owner => owner.Title)) > 0)).IsTrue();

    /// <summary>Checks the group keeps its value when it is the only setting written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Group_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TreeGridHeader(),
                SettingCheck.Of<TreeGridHeader, string>(nameof(TreeGridHeader.Group), Gen.String, static (owner, value) => owner.Group = value, static owner => owner.Group),
                SettingCheck.Of<TreeGridHeader, string>(
                    nameof(TreeGridHeader.Group),
                    Gen.String,
                    static (owner, value) => owner.SetValue(TreeGridHeader.GroupProperty, value),
                    static owner => owner.Group)) > 0)).IsTrue();

    /// <summary>A title gives a header without a group one, and leaves a group that is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesTheGroup()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.String, Gen.String, Drawn.Of).Sample(
            (group, title) =>
            {
                inputs++;
                var header = new TreeGridHeader { Group = group, Title = title };
                failures += header.Title == title && header.Group == TreeGridHeader.GetGroup(group, title) ? 0 : 1;
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
