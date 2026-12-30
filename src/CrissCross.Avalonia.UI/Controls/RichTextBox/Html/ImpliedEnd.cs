// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A start tag that ends elements which are still open.</summary>
/// <param name="Name">The element that starts.</param>
/// <param name="Closes">The open elements that it ends.</param>
/// <param name="Within">The elements beyond which it does not look.</param>
internal readonly record struct ImpliedEnd(string Name, string[] Closes, string[] Within);
