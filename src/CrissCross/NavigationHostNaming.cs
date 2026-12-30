// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Chooses the name a navigation host is registered under.</summary>
public static class NavigationHostNaming
{
    /// <summary>Chooses the name the app set, then the element's name, then a name made for this instance.</summary>
    /// <param name="storedName">The name already set, which wins unless it is blank.</param>
    /// <param name="elementName">The name of the window or control, used unless it is blank.</param>
    /// <param name="ownerKind">The kind of owner, for a made-up name.</param>
    /// <param name="instanceHash">The instance identifier, for a made-up name.</param>
    /// <returns>The host name.</returns>
    public static string Choose(string? storedName, string? elementName, string ownerKind, int instanceHash)
    {
        if (!string.IsNullOrWhiteSpace(storedName))
        {
            return storedName!;
        }

        return !string.IsNullOrWhiteSpace(elementName)
            ? elementName!
            : $"__crisscross_navhost_{ownerKind}_{instanceHash:X8}";
    }

    /// <summary>Settles the host name of an owner and records whether it had to be made up.</summary>
    /// <param name="state">The owner's name state, updated with the chosen name.</param>
    /// <param name="elementName">The name of the window or control.</param>
    /// <param name="ownerKind">The kind of owner, for a made-up name.</param>
    /// <param name="instanceHash">The instance identifier, for a made-up name.</param>
    /// <returns>The host name.</returns>
    public static string Settle(ref NavigationHostNameState state, string? elementName, string ownerKind, int instanceHash)
    {
        var generated = string.IsNullOrWhiteSpace(state.Name) ? string.IsNullOrWhiteSpace(elementName) : state.IsGenerated;
        var name = Choose(state.Name, elementName, ownerKind, instanceHash);
        state = new(name, generated);
        return name;
    }
}
