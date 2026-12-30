// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules;

/// <summary>Holds the trail rules of the breadcrumb bars.</summary>
internal static class BreadcrumbTrail
{
    /// <summary>The message thrown when a bar navigates before it has a host name.</summary>
    internal const string MissingHostNameMessage =
        "Host name is not set. Call SetupNavigation and pass the Host Name of the Navigation host.";

    /// <summary>Gets the host name a bar navigates in.</summary>
    /// <param name="hostName">The host name given to the bar.</param>
    /// <returns>The host name.</returns>
    /// <exception cref="InvalidOperationException">No host name is set.</exception>
    internal static string RequireHostName(string? hostName) =>
        hostName is { Length: > 0 } ? hostName : throw new InvalidOperationException(MissingHostNameMessage);

    /// <summary>Finds the crumb of a type. The item collections of the platforms share no list interface.</summary>
    /// <typeparam name="TItems">The item collection.</typeparam>
    /// <param name="items">The crumbs.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="typeAt">Reads the navigation type at an index, or null when the item is not a crumb.</param>
    /// <param name="type">The navigation type.</param>
    /// <returns>The index of the first crumb of the type, or -1.</returns>
    internal static int IndexOf<TItems>(TItems items, int count, Func<TItems, int, Type?> typeAt, Type type)
    {
        for (var index = 0; index < count; index++)
        {
            if (typeAt(items, index) == type)
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Removes the crumbs after a crumb, the last one first.</summary>
    /// <typeparam name="TItems">The item collection.</typeparam>
    /// <param name="items">The crumbs.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="index">The index of the last crumb to keep.</param>
    /// <param name="removeAt">Removes the item at an index.</param>
    internal static void RemoveAfter<TItems>(TItems items, int count, int index, Action<TItems, int> removeAt)
    {
        for (var i = count - 1; i > index; i--)
        {
            removeAt(items, i);
        }
    }

    /// <summary>Shows a type in the trail: cuts the trail back to its crumb, or adds one when there is none.</summary>
    /// <typeparam name="TItems">The item collection.</typeparam>
    /// <param name="items">The crumbs.</param>
    /// <param name="count">The number of items.</param>
    /// <param name="type">The navigation type.</param>
    /// <param name="content">The content of a new crumb, or null to use the type name.</param>
    /// <param name="typeAt">Reads the navigation type at an index, or null when the item is not a crumb.</param>
    /// <param name="removeAt">Removes the item at an index.</param>
    /// <param name="add">Adds a crumb with a type and content.</param>
    internal static void Show<TItems>(
        TItems items,
        int count,
        Type type,
        string? content,
        Func<TItems, int, Type?> typeAt,
        Action<TItems, int> removeAt,
        Action<TItems, Type, string> add)
    {
        var index = IndexOf(items, count, typeAt, type);
        if (index < 0)
        {
            add(items, type, content ?? type.Name);
            return;
        }

        RemoveAfter(items, count, index, removeAt);
    }

    /// <summary>Puts a type in the trail of a bar, then opens its view in the bar's host.</summary>
    /// <typeparam name="TBar">The bar type.</typeparam>
    /// <param name="bar">The bar.</param>
    /// <param name="hostName">The host name given to the bar.</param>
    /// <param name="type">The view model type.</param>
    /// <param name="options">The contract and parameter of the request. Its host name is filled in.</param>
    /// <param name="content">The content of a new crumb, or null to use the type name.</param>
    /// <param name="show">Puts the type in the trail.</param>
    /// <param name="open">Opens the view.</param>
    /// <exception cref="InvalidOperationException">No host name is set.</exception>
    /// <exception cref="ArgumentNullException">The type is null.</exception>
    internal static void Open<TBar>(
        TBar bar,
        string? hostName,
        Type type,
        NavigationRequestOptions options,
        string? content,
        Action<TBar, Type, string?> show,
        Action<TBar, Type, NavigationRequestOptions> open)
    {
        var host = RequireHostName(hostName);
        ArgumentExceptionHelper.ThrowIfNull(type);
        show(bar, type, content);
        open(bar, type, new() { HostName = host, Contract = options.Contract, Parameter = options.Parameter });
    }

    /// <summary>Puts the type of a request in the trail of a bar, then sends the request to the bar's host.</summary>
    /// <typeparam name="TBar">The bar type.</typeparam>
    /// <typeparam name="TKey">The navigation key.</typeparam>
    /// <param name="bar">The bar.</param>
    /// <param name="hostName">The host name given to the bar.</param>
    /// <param name="request">The request.</param>
    /// <param name="content">The content of a new crumb, or null to use the type name.</param>
    /// <param name="show">Puts the type in the trail.</param>
    /// <param name="open">Sends the request.</param>
    /// <exception cref="InvalidOperationException">No host name is set.</exception>
    /// <exception cref="ArgumentNullException">The request is null.</exception>
    internal static void OpenRequest<TBar, TKey>(
        TBar bar,
        string? hostName,
        NavigationKeyRequest<TKey> request,
        string? content,
        Action<TBar, Type, string?> show,
        Action<TBar, NavigationKeyRequest<TKey>> open)
        where TKey : class
    {
        var host = RequireHostName(hostName);
        ArgumentExceptionHelper.ThrowIfNull(request);
        show(bar, request.Key, content);
        open(bar, ForHost(request, host));
    }

    /// <summary>Goes back in the host of a bar and cuts the trail to the view model then shown.</summary>
    /// <typeparam name="TBar">The bar type.</typeparam>
    /// <param name="bar">The bar.</param>
    /// <param name="hostName">The host name given to the bar.</param>
    /// <param name="count">The number of crumbs.</param>
    /// <param name="parameter">The value passed back.</param>
    /// <param name="back">Goes back in the host.</param>
    /// <param name="show">Puts a type in the trail.</param>
    /// <returns>The view model gone back to, or null when the trail is empty or the host cannot go back.</returns>
    /// <exception cref="InvalidOperationException">No host name is set.</exception>
    internal static IRxObject? Back<TBar>(
        TBar bar,
        string? hostName,
        int count,
        object? parameter,
        Func<TBar, string, object?, IRxObject?> back,
        Action<TBar, Type, string?> show)
    {
        var host = RequireHostName(hostName);
        if (count == 0)
        {
            return null;
        }

        var viewModel = back(bar, host, parameter);
        if (viewModel is not null)
        {
            show(bar, viewModel.GetType(), viewModel.DisplayName);
        }

        return viewModel;
    }

    /// <summary>Copies a request, aimed at a host, so that the caller's request is not changed.</summary>
    /// <typeparam name="TKey">The navigation key.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="hostName">The host name.</param>
    /// <returns>The copy.</returns>
    internal static NavigationKeyRequest<TKey> ForHost<TKey>(NavigationKeyRequest<TKey> request, string hostName)
        where TKey : class
    {
        var options = request.Options;
        NavigationRequestOptions aimed = new() { HostName = hostName, Contract = options.Contract, Parameter = options.Parameter, CancellationToken = options.CancellationToken };
        return new() { Options = aimed };
    }
}
