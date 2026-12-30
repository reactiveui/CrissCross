// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Names the owner that registers a host, and looks hosts up by name.</summary>
/// <param name="Name">The host name.</param>
internal sealed record HostOwner(string? Name) : ISetNavigation, IUseHostedNavigation
{
    /// <summary>Reports whether a host is registered. Looking it up clears its history.</summary>
    /// <param name="hostName">The host name.</param>
    /// <returns>Whether navigation can find the host.</returns>
    internal static bool IsRegistered(string hostName)
    {
        try
        {
            new HostOwner(hostName).ClearHistory(hostName);
            return true;
        }
        catch (Exception exception) when (exception is KeyNotFoundException or InvalidOperationException)
        {
            // With no host registered at all, the lookup reports that instead of the missing name.
            return false;
        }
    }
}
