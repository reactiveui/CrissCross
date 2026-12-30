// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Holds what an <see cref="IRxObject"/> keeps. Create it with <see cref="RxObjectOperations.CreateState"/>.</summary>
/// <param name="Disposables">The resources the object disposes with itself.</param>
/// <param name="DisplayName">The optional display name.</param>
[System.Diagnostics.DebuggerDisplay("RxObjectState: {DisplayName}")]
public readonly record struct RxObjectState(CompositeDisposable Disposables, string? DisplayName);
