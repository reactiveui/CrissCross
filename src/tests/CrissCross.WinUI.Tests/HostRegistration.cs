// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Supplies a registration identity without UI inheritance.</summary>
/// <param name="Name">The route name.</param>
internal sealed record HostRegistration(string Name) : ISetNavigation, IUseHostedNavigation
{
    /// <summary>Determines whether a host answers to a name. Use it only on hosts without an earlier entry.</summary>
    /// <param name="hostName">The route name.</param>
    /// <returns>Whether a host is registered under the name.</returns>
    internal static bool IsRegistered(string hostName)
    {
        try
        {
            _ = new HostRegistration(hostName).NavigateBack(hostName);
            return true;
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            // Thrown instead when no host at all is registered.
            return false;
        }
    }
}
