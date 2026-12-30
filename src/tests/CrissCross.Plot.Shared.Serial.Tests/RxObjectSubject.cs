// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive;
#endif

namespace CrissCross.Plot.Shared.Tests;

/// <summary>A chart class under test, and how to ask whether it has been disposed.</summary>
/// <param name="Instance">The instance.</param>
/// <param name="IsDisposed">Reads the disposed flag of the instance.</param>
internal readonly record struct RxObjectSubject(IRxObject Instance, Func<bool> IsDisposed);
