// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.Serialization;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>View Model Navigating Event Args.</summary>
[System.Diagnostics.DebuggerDisplay("ViewModelNavigatingEventArgs: {Cancel}")]
[DataContract]
public class ViewModelNavigatingEventArgs : EventArgs, IViewModelNavigatingEventArgs
{
    /// <summary>Initializes a new instance of the <see cref="ViewModelNavigatingEventArgs"/> class.</summary>
    /// <param name="from">From.</param>
    /// <param name="to">To.</param>
    /// <param name="navType">Type of the nav.</param>
    /// <param name="view">The view.</param>
    /// <param name="hostName">The host name.</param>
    public ViewModelNavigatingEventArgs(
        IRxObject? from,
        IRxObject? to,
        NavigationType navType,
        IViewFor? view,
        string? hostName)
        : this(from, to, navType, view, hostName, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ViewModelNavigatingEventArgs"/> class.</summary>
    /// <param name="from">From.</param>
    /// <param name="to">To.</param>
    /// <param name="navType">Type of the nav.</param>
    /// <param name="view">The view.</param>
    /// <param name="hostName">The host name.</param>
    /// <param name="parameter">The parameter.</param>
    public ViewModelNavigatingEventArgs(
        IRxObject? from,
        IRxObject? to,
        NavigationType navType,
        IViewFor? view,
        string? hostName,
        object? parameter)
    {
        From = from;
        To = to;
        NavigationType = navType;
        View = view;
        HostName = hostName;
        NavigationParameter = parameter;
    }

    /// <summary>Gets or sets whether navigation is canceled.</summary>
    /// <value><c>true</c> if cancel; otherwise, <c>false</c>.</value>
    [DataMember]
    public bool Cancel { get; set; }

    /// <summary>Gets where navigation starts.</summary>
    /// <value>From.</value>
    [DataMember]
    public IRxObject? From { get; protected set; }

    /// <summary>Gets or sets the name of the host.</summary>
    /// <value>
    /// The name of the host.
    /// </value>
    [DataMember]
    public string? HostName { get; set; }

    /// <summary>Gets the navigation parameter.</summary>
    /// <value>The navigation parameter.</value>
    [DataMember]
    public object? NavigationParameter { get; protected set; }

    /// <summary>Gets the type of the navigation.</summary>
    /// <value>The type of the navigation.</value>
    [DataMember]
    public NavigationType NavigationType { get; protected set; }

    /// <summary>Gets where navigation ends.</summary>
    /// <value>To.</value>
    [DataMember]
    public IRxObject? To { get; protected set; }

    /// <summary>Gets or sets the view.</summary>
    /// <value>The view.</value>
    [DataMember]
    public IViewFor? View { get; set; }

    /// <summary>Gets or sets the engine that published these arguments, or <see langword="null"/> for arguments made elsewhere.</summary>
    internal RoutedNavigationEngine? Publisher { get; set; }

    /// <summary>Gets or sets the request these arguments carry, while <see cref="Publisher"/> has not taken it.</summary>
    internal RoutedNavigationEngine.ClaimState Claim { get; set; }
}
