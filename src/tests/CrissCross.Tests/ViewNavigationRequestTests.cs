// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ViewNavigationRequest</c>.</summary>
public sealed class ViewNavigationRequestTests
{
    /// <summary>Checks a view request names its view model type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModelType_IsTheViewModelArgument()
    {
        var viewRequest = new ViewNavigationRequest<TestNavigationViewModel, TestNavigationView>();
        await Assert.That(viewRequest.ViewModelType).IsEqualTo(typeof(TestNavigationViewModel));
    }
}
