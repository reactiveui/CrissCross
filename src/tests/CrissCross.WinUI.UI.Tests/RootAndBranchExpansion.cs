// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Whether a root and its removed branch are expanded.</summary>
/// <param name="Root">The root.</param>
/// <param name="Branch">The branch.</param>
[System.Diagnostics.DebuggerDisplay("RootAndBranchExpansion: {ToString(),nq}")]
internal readonly record struct RootAndBranchExpansion(bool Root, bool Branch);
