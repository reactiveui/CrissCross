// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Windows.Foundation;

namespace CrissCross.Reactive.WinUI.UI.Tests.WinUiLayout;
#else
using Windows.Foundation;

namespace CrissCross.WinUI.UI.Tests.WinUiLayout;
#endif

/// <summary>What <c>Turned</c> and the tests like it compare: place and extent.</summary>
/// <param name="Place">The place.</param>
/// <param name="Extent">The extent.</param>
[System.Diagnostics.DebuggerDisplay("PlaceAndExtent: {ToString(),nq}")]
internal readonly record struct PlaceAndExtent(Point Place, Point Extent);
