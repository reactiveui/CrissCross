// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using ReactiveUI;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>The behaviour of an <see cref="IRxObject"/>, for classes that forward their members here.</summary>
public static class RxObjectOperations
{
    /// <summary>Creates the state of a new object: no display name and an empty set of resources.</summary>
    /// <returns>The state.</returns>
    public static RxObjectState CreateState() => new([], null);

    /// <summary>Gets the name that identifies a view model.</summary>
    /// <param name="owner">The view model.</param>
    /// <returns>The full name of the runtime type.</returns>
    public static string? GetName(object owner)
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        return owner.GetType().FullName;
    }

    /// <summary>Stores a new display name, raising the owner's change notifications around the change.</summary>
    /// <param name="owner">The object that raises the <c>DisplayName</c> notifications.</param>
    /// <param name="state">The state to update. It is updated between the two notifications.</param>
    /// <param name="value">The new display name.</param>
    /// <remarks>Nothing is raised when the name does not change.</remarks>
    public static void SetDisplayName(IReactiveObject owner, ref RxObjectState state, string? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        if (string.Equals(state.DisplayName, value, StringComparison.Ordinal))
        {
            return;
        }

        owner.RaisePropertyChanging(nameof(IRxObject.DisplayName));
        state = state with { DisplayName = value };
        owner.RaisePropertyChanged(nameof(IRxObject.DisplayName));
    }

    /// <summary>Gets whether the object's resources have been released.</summary>
    /// <param name="state">The object's state.</param>
    /// <returns>Whether the object is disposed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsDisposed(in RxObjectState state) => state.Disposables.IsDisposed;

    /// <summary>Releases the object's resources once.</summary>
    /// <param name="state">The object's state.</param>
    /// <param name="disposing">Pass true to release managed resources. Nothing happens when false.</param>
    public static void Dispose(in RxObjectState state, bool disposing)
    {
        if (!disposing || state.Disposables.IsDisposed)
        {
            return;
        }

        state.Disposables.Dispose();
    }
}
