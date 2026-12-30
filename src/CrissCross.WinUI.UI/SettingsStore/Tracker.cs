// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Saves and restores the configured properties of tracked objects.</summary>
/// <param name="store">The store that holds the tracked objects' data.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="Tracker"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("Tracker: {Store}")]
public partial class Tracker(IStore store);
