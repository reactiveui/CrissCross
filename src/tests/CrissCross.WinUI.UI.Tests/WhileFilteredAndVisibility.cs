// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>FilterHidesTheOtherItems</c> and the tests like it compare: while filtered and visibility.</summary>
/// <param name="WhileFiltered">The while filtered.</param>
/// <param name="Visibility">The visibility.</param>
[System.Diagnostics.DebuggerDisplay("WhileFilteredAndVisibility: {ToString(),nq}")]
internal readonly record struct WhileFilteredAndVisibility(Visibility WhileFiltered, Visibility Visibility);
