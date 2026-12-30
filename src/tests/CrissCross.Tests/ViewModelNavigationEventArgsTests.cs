// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ViewModelNavigationEventArgs"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class ViewModelNavigationEventArgsTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that navigation event data retains the supplied route, view models, view and parameter.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_Constructor_SetsProperties()
    {
        // Arrange
        var from = new TestRxObject();
        var to = new TestRxObject();
        const NavigationType navType = NavigationType.New;
        var view = new TestView();
        const string hostName = "TestHost";
        var parameter = new object();

        // Act
        var eventArgs = new ViewModelNavigationEventArgs(from, to, navType, view, hostName, parameter);

        // Assert
        await Assert.That(eventArgs.From).IsEqualTo(from);
        await Assert.That(eventArgs.To).IsEqualTo(to);
        await Assert.That(eventArgs.NavigationType).IsEqualTo(navType);
        await Assert.That(eventArgs.View).IsEqualTo(view);
        await Assert.That(eventArgs.HostName).IsEqualTo(hostName);
        await Assert.That(eventArgs.NavigationParameter).IsEqualTo(parameter);
    }

    /// <summary>Verifies that navigation event data accepts missing views, view models and host information.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_Constructor_AllowsNullValues()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs.From).IsNull();
        await Assert.That(eventArgs.To).IsNull();
        await Assert.That(eventArgs.View).IsNull();
        await Assert.That(eventArgs.HostName).IsNull();
        await Assert.That(eventArgs.NavigationParameter).IsNull();
    }

    /// <summary>Verifies that the host name can change after the event data is created.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_HostName_CanBeModified()
    {
        // Arrange
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, null, "Original");

        // Act
        eventArgs.HostName = "Modified";

        // Assert
        await Assert.That(eventArgs.HostName).IsEqualTo("Modified");
    }

    /// <summary>Verifies that the view can change after the event data is created.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_View_CanBeModified()
    {
        // Arrange
        var view1 = new TestView();
        var view2 = new TestView();
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, view1, null);

        // Act
        eventArgs.View = view2;

        // Assert
        await Assert.That(eventArgs.View).IsEqualTo(view2);
    }

    /// <summary>Verifies that navigation to a new destination reports the new-navigation kind.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_NavigationType_New_IsSet()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs.NavigationType).IsEqualTo(NavigationType.New);
    }

    /// <summary>Verifies that returning to a previous destination reports the back-navigation kind.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_NavigationType_Back_IsSet()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.Back, null, null);

        // Assert
        await Assert.That(eventArgs.NavigationType).IsEqualTo(NavigationType.Back);
    }

    /// <summary>Verifies that reloading a destination reports the refresh-navigation kind.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_NavigationType_Refresh_IsSet()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.Refresh, null, null);

        // Assert
        await Assert.That(eventArgs.NavigationType).IsEqualTo(NavigationType.Refresh);
    }

    /// <summary>Verifies that completed navigation event data implements its public interface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationEventArgs_ImplementsIViewModelNavigationEventArgs()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs).IsAssignableTo<IViewModelNavigationEventArgs>();
    }

    /// <summary>Verifies that base navigation event data can be used through its public interface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModelNavigationBaseEventArgs_ImplementsIViewModelNavigationBaseEventArgs()
    {
        // Arrange & Act
        var eventArgs = new ViewModelNavigationEventArgs(null, null, NavigationType.New, null, null);

        // Assert
        await Assert.That(eventArgs).IsAssignableTo<IViewModelNavigationBaseEventArgs>();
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
