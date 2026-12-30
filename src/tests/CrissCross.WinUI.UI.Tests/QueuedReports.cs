// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Whether each report was queued.</summary>
/// <param name="WithoutValue">A report without a value.</param>
/// <param name="WithoutHandler">A report without a handler.</param>
/// <param name="Click">A click.</param>
[System.Diagnostics.DebuggerDisplay("QueuedReports: {ToString(),nq}")]
internal readonly record struct QueuedReports(bool WithoutValue, bool WithoutHandler, bool Click);
