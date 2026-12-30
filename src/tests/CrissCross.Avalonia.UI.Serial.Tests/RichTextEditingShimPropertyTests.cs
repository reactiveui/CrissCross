// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.FlowDocumentEditPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextEditingShim</c>.</summary>
public sealed class RichTextEditingShimPropertyTests
{
    /// <summary>Checks typing over a range leaves the source and blocks that deleting and inserting one step at a time leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TypedChanges_MatchTheSameChangesMadeOneAtATime()
    {
        Gen.Select(FlowDocumentEditPropertyFixtures.Sources, Edits.Array[1, MostEdits], Drawn.Of).Sample(
            static (source, edits) =>
            {
                var typed = Create(source);
                var stepped = Create(source);
                var changes = 0;
                typed.TextChanged += (_, _) => changes++;
                foreach (var edit in edits)
                {
                    var old = typed.PlainText;
                    var start = Math.Min(edit.Second, old.Length);
                    var wanted = old.Remove(start, Math.Min(edit.Third, old.Length - start)).Insert(start, edit.Fourth);
                    var before = changes;
                    var changed = RichTextEditingShim.ApplyPlainTextChange(typed, wanted);
                    StepByStep(stepped, wanted);
                    if (typed.Text != stepped.Text || Describe(typed) != Describe(stepped) || changes - before != (changed ? 1 : 0))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: Samples);

        await Assert.That(Create("ab").PlainText).IsEqualTo("ab");
    }
}
