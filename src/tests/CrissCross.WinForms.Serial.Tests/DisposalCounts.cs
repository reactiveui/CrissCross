// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The history length around the disposal of a host.</summary>
/// <param name="AfterFinalizerPath">The length after unmanaged resources alone are released.</param>
/// <param name="Count">The length after disposal.</param>
[System.Diagnostics.DebuggerDisplay("DisposalCounts: {AfterFinalizerPath}")]
internal readonly record struct DisposalCounts(int AfterFinalizerPath, int Count);
