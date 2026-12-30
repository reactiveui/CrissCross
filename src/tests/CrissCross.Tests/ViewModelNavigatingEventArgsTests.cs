// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ViewModelNavigatingEventArgs"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ViewModelNavigatingEventArgsTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that the event raised before navigation retains all the supplied navigation data.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_Constructor_SetsProperties()
    {
        // Arrange
        var from = new TestRxObject();
        var to = new TestRxObject();
        const NavigationType navType = NavigationType.New;
        var view = new TestView();
        const string hostName = "TestHost";
        var parameter = new object();

        // Act
        var eventArgs = new ViewModelNavigatingEventArgs(from, to, navType, view, hostName, parameter);

        // Assert
        await Assert.That(eventArgs.From).IsEqualTo(from);
        await Assert.That(eventArgs.To).IsEqualTo(to);
        await Assert.That(eventArgs.NavigationType).IsEqualTo(navType);
        await Assert.That(eventArgs.View).IsEqualTo(view);
        await Assert.That(eventArgs.HostName).IsEqualTo(hostName);
        await Assert.That(eventArgs.NavigationParameter).IsEqualTo(parameter);
    }

    /// <summary>Verifies that an event raised before navigation does not cancel it by default.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_Cancel_IsFalseByDefault()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs.Cancel).IsFalse();
    }

    /// <summary>Verifies that a handler can set the cancellation flag before navigation proceeds.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_Cancel_CanBeSet()
    {
        // Arrange
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null);

        // Act
        eventArgs.Cancel = true;

        // Assert
        await Assert.That(eventArgs.Cancel).IsTrue();
    }

    /// <summary>Verifies that the event raised before navigation can also be read as ordinary navigation event data.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_ImplementsIViewModelNavigationEventArgs()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs).IsAssignableTo<IViewModelNavigationEventArgs>();
        await Assert.That(eventArgs).IsAssignableTo<EventArgs>();
    }

    /// <summary>Verifies that the event raised before navigation implements the cancellable event interface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_ImplementsIViewModelNavigatingEventArgs()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs).IsAssignableTo<IViewModelNavigatingEventArgs>();
    }

    /// <summary>Verifies that an event raised before navigation accepts missing navigation data.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_AllowsNullParameters()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs.From).IsNull();
        await Assert.That(eventArgs.To).IsNull();
        await Assert.That(eventArgs.View).IsNull();
        await Assert.That(eventArgs.HostName).IsNull();
        await Assert.That(eventArgs.NavigationParameter).IsNull();
    }

    /// <summary>Verifies that an event raised before navigation exposes the original request parameter.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigatingEventArgs_WithParameter_PreservesParameter()
    {
        // Arrange
        var parameter = new { Value = "Test" };

        // Act
        var eventArgs = new ViewModelNavigatingEventArgs(null, null, NavigationType.New, null, null, parameter);

        // Assert
        await Assert.That(eventArgs.NavigationParameter).IsEqualTo(parameter);
    }

    /// <summary>Supplies a reactive view model for navigation event tests.</summary>
    private sealed class TestRxObject : RxObject;

    /// <summary>Supplies a view whose view model can be read or replaced by the test.</summary>
    /// <param name="viewModel">The optional view model to attach initially.</param>
    private sealed class TestView(object? viewModel = null) : IViewFor
    {
        /// <summary>Gets or sets the view model attached to the test view.</summary>
        public object? ViewModel { get; set; } = viewModel;
    }
}
