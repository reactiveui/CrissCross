// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>The host name a window or control has settled on.</summary>
/// <param name="Name">The name, or <see langword="null"/> before one is chosen.</param>
/// <param name="IsGenerated">Whether the name was made up because neither the app nor the element gave one.</param>
[System.Diagnostics.DebuggerDisplay("NavigationHostNameState: {Name}")]
public readonly record struct NavigationHostNameState(string? Name, bool IsGenerated);
