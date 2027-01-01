// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.UIExtensions;
#else
namespace CrissCross.WPF.UI.UIExtensions;
#endif

/// <summary>The color and place of one stop in a preview gradient.</summary>
/// <param name="Color">The color.</param>
/// <param name="Offset">The place, from 0 to 1.</param>
internal readonly record struct PreviewStop(Color Color, double Offset);
