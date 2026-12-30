// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>A host that has shown some views, and its locator.</summary>
/// <param name="Host">The host.</param>
/// <param name="Locator">The locator of the host.</param>
[System.Diagnostics.DebuggerDisplay("ShownHost: {Host}")]
internal readonly record struct ShownHost(ViewModelRoutedViewHost Host, PageViewLocator Locator);
