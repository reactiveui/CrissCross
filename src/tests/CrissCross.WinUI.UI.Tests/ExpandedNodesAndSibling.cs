// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Which nodes of a tree and the sibling of its branch are expanded.</summary>
/// <param name="Root">The root.</param>
/// <param name="Branch">The branch.</param>
/// <param name="Leaf">The leaf.</param>
/// <param name="Sibling">The sibling.</param>
[System.Diagnostics.DebuggerDisplay("ExpandedNodesAndSibling: {ToString(),nq}")]
internal readonly record struct ExpandedNodesAndSibling(bool Root, bool Branch, bool Leaf, bool Sibling);
