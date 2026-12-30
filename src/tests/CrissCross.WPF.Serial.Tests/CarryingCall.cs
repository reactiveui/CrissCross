// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>A navigation that carries a contract and a parameter.</summary>
/// <param name="Step">The call.</param>
/// <param name="Reset">Whether the history is cleared.</param>
/// <param name="Contract">The view contract.</param>
/// <param name="Parameter">The navigation parameter.</param>
[System.Diagnostics.DebuggerDisplay("CarryingCall: {Step}")]
internal readonly record struct CarryingCall(ViewModelRoutedViewHostPropertyTests.Step Step, bool Reset, string? Contract, object? Parameter);
