// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationRequest</c>.</summary>
public sealed partial class NavigationRequestTests
{
    /// <summary>Checks a blank contract is dropped from a request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankContract_IsNull()
    {
        var viewModel = new TestNavigationViewModel();
        var request = new NavigationRequest(
            NavigationSourceKind.ViewModel,
            viewModel,
            typeof(TestNavigationViewModel),
            "   ",
            null,
            NavigationType.New,
            default);

        await Assert.That(request.Contract).IsNull();
        await Assert.That(request.Parameter).IsNull();
    }

    /// <summary>Checks a request without a contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentContract_StaysNull()
    {
        var request = new NavigationRequest(NavigationSourceKind.View, null, typeof(string), null, null, NavigationType.New, CancellationToken.None);
        await Assert.That(request.Contract).IsNull();
    }
}
