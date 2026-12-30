// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A legend item with the place it asks for.</summary>
/// <param name="Item">The item.</param>
/// <param name="Index">The place asked for.</param>
/// <param name="Order">The order among the items added by hand.</param>
internal readonly record struct IndexedLegendItem(LegendItem Item, int Index, int Order);
