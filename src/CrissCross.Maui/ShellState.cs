// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui;
#else
namespace CrissCross.Maui;
#endif

/// <summary>What changes while a navigation shell moves the platform stack.</summary>
/// <param name="IsHostNavigating">Whether the shell is moving the platform stack itself.</param>
internal readonly record struct ShellState(bool IsHostNavigating);
