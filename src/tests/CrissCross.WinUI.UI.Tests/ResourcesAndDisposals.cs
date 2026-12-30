// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The resources an object owns and the times it is disposed.</summary>
/// <param name="Resources">The number of resources.</param>
/// <param name="Disposals">The number of disposals.</param>
internal readonly record struct ResourcesAndDisposals(int Resources, int Disposals);
