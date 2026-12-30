// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.StateListPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TreeGrid</c>.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>Checks a tree grid keeps one list of headers and reports it once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TreeGrid_KeepsItsHeaders()
    {
        Gen.Int[0, Most].Sample(
            static count =>
            {
                var grid = new ExposedGrid();
                var headers = grid.Headers;
                for (var i = 0; i < count; i++)
                {
                    headers.Add(i);
                }

                grid.ContentChanged();
                return Every.One(
                    ReferenceEquals(grid.Headers, headers),
                    grid.Headers.Count == count,
                    grid.HeaderChanges == 1 && grid.Notices == 1,
                    grid.ContentChanges == 1);
            },
            threads: 1);

        await Assert.That(new TreeGrid().Headers).IsEmpty();
    }
}
