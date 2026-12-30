// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>PrimaryAccentAndSecondaryAccentAndTertiaryAccentAndSystemAccentBrushMatchTheResources</c> and the tests like it compare: key, accent and brush.</summary>
/// <param name="Key">The key.</param>
/// <param name="Accent">The accent.</param>
/// <param name="Brush">The brush.</param>
[System.Diagnostics.DebuggerDisplay("KeyAccentAndBrush: {ToString(),nq}")]
internal readonly record struct KeyAccentAndBrush(string Key, Color Accent, Brush Brush);
