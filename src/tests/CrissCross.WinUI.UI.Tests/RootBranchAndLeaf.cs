// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>CreateTree</c> and the tests like it compare: root, branch and leaf.</summary>
/// <param name="Root">The root.</param>
/// <param name="Branch">The branch.</param>
/// <param name="Leaf">The leaf.</param>
[System.Diagnostics.DebuggerDisplay("RootBranchAndLeaf: {ToString(),nq}")]
internal readonly record struct RootBranchAndLeaf(TestTreeItem Root, TestTreeItem Branch, TestTreeItem Leaf);
