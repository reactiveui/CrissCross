// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ViewModelNavigationRequest</c>.</summary>
public sealed class ViewModelNavigationRequestTests
{
    /// <summary>Checks a view model request names its view type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewType_IsTheViewArgument()
    {
        var viewModelRequest = new ViewModelNavigationRequest<TestNavigationViewModel, TestNavigationView>();
        await Assert.That(viewModelRequest.ViewType).IsEqualTo(typeof(TestNavigationView));
    }
}
