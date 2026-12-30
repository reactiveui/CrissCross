// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests for ViewModelRoutedViewHostMixins class.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Verifies that registering a navigated-from callback marks the view's hook as configured.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigatedFrom_SetsUpNavigatedFromFlag()
    {
        // Arrange
        using var vm = new TestViewModel(LifecycleTestHostName);
        using var view = new TestView(vm);

        // Act
        view.WhenNavigatedFrom(static _ => { });

        // Assert
        await Assert.That(view.ISetupNavigatedFrom).IsTrue();
    }

    /// <summary>Verifies that a navigated-from callback cannot be registered on a null view.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigatedFrom_ThrowsWhenViewIsNull()
    {
        // Arrange
        TestView? view = null;

        // Act & Assert
        await Assert.That(() => view!.WhenNavigatedFrom(static _ => { })).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that registering a callback before navigation marks the view's hook as configured.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigating_SetsUpNavigatingFlag()
    {
        // Arrange
        using var vm = new TestViewModel(LifecycleTestHostName);
        using var view = new TestView(vm);

        // Act
        view.WhenNavigating(static e => e);

        // Assert
        await Assert.That(view.ISetupNavigating).IsTrue();
    }

    /// <summary>Verifies that a pre-navigation callback cannot be registered on a null view.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WhenNavigating_ThrowsWhenViewIsNull()
    {
        // Arrange
        TestView? view = null;

        // Act & Assert
        await Assert.That(() => view!.WhenNavigating(static e => e)).Throws<ArgumentNullException>();
    }
}
