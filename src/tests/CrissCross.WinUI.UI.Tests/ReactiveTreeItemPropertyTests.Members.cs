// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ReactiveTreeItem</c>.</summary>
public sealed partial class ReactiveTreeItemPropertyTests
{
    /// <summary>Expanding or collapsing a path reaches the node and all of its ancestors, and no descendant.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpandPathAndCollapsePathAndRemoveChild_FollowTheAncestors() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[1, 5], Gen.Int[0, 4], Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (depth, pick, expand) = input;
                var chain = new TestTreeItem[depth];
                for (var index = 0; index < depth; index++)
                {
                    chain[index] = new("node") { IsExpanded = !expand };
                    if (index > 0)
                    {
                        chain[index - 1].AddChild(chain[index]);
                    }
                }

                var at = pick % depth;
                if (expand)
                {
                    chain[at].ExpandPath();
                }
                else
                {
                    chain[at].CollapsePath();
                }

                for (var index = 0; index < depth; index++)
                {
                    if (chain[index].IsExpanded != (index <= at ? expand : !expand))
                    {
                        return false;
                    }
                }

                chain[at].RemoveChild();
                chain[at].RemoveChild();
                return at == 0 || !chain[at - 1].Children.Contains(chain[at]);
            })).IsTrue();
}
