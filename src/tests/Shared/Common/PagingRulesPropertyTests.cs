// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="PagingRules"/>.</summary>
public sealed class PagingRulesPropertyTests
{
    /// <summary>Checks every request names a page that holds items, or the first page when there are none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRequest_NamesAPageThatExists() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 50], Gen.Int[0, 500], Gen.Int, Drawn.Of).Sample(static (size, total, asked) =>
        {
            var pages = 1;
            while (pages * size < total)
            {
                pages++;
            }

            var request = PagingRules.CreateRequest(new(0, size, total), asked, null, false, null);
            return request.PageIndex == Math.Min(Math.Max(asked, 0), pages - 1) && request.PageSize == size;
        })).ThrowsNothing();

    /// <summary>Checks a pager command that can run always moves to a page that exists and is not the current one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCommands_MoveOnlyToAnotherExistingPage() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 20], Gen.Int[0, 200], Gen.Int[0, 30], Drawn.Of).Sample(static (size, total, index) =>
        {
            PaginationState state = new(index, size, total);
            List<int> moves = [];
            var (first, previous, next, last) = PagingRules.CreateCommands(() => state, moves.Add);
            first.Execute(null);
            previous.Execute(null);
            next.Execute(null);
            last.Execute(null);
            return moves.TrueForAll(page => page >= 0 && page < state.TotalPages && page != state.PageIndex);
        })).ThrowsNothing();
}
