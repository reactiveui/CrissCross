// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>One call to a host and whether a navigation clears the history.</summary>
/// <param name="Step">The call.</param>
/// <param name="Reset">Whether the history is cleared.</param>
[System.Diagnostics.DebuggerDisplay("HostCall: {Step}")]
internal readonly record struct HostCall(ViewModelRoutedViewHostPropertyTests.Step Step, bool Reset);
