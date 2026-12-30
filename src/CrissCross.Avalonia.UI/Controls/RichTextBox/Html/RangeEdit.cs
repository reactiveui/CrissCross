// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A change to the list of drawn characters.</summary>
/// <param name="First">The first range that changes.</param>
/// <param name="Removed">The number of ranges removed.</param>
/// <param name="Added">The number of ranges added.</param>
internal readonly record struct RangeEdit(int First, int Removed, int Added);
