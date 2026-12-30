// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Guards walks that call themselves, since a stack overflow cannot be caught.</summary>
internal static class BbStack
{
    /// <summary>Determines whether there is stack left to go one level deeper.</summary>
    /// <returns>False when the walk must stop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool HasRoom() => RuntimeHelpers.TryEnsureSufficientExecutionStack();
}
