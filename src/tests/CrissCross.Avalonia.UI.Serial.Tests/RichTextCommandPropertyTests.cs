// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextCommand</c>.</summary>
public sealed class RichTextCommandPropertyTests
{
    /// <summary>Checks a command runs only when it can, and a refused change is not an error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Command_RunsOnlyWhenItCan()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (hasRule, isAllowed, isRefused) =>
            {
                var runs = 0;
                var command = new RichTextCommand(
                    _ =>
                    {
                        runs++;
                        if (isRefused)
                        {
                            throw new InvalidDataException();
                        }
                    },
                    hasRule ? _ => isAllowed : null);
                var can = !hasRule || isAllowed;
                command.Execute(null);
                return command.CanExecute(null) == can && runs == (can ? 1 : 0);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new RichTextCommand(null!)).Throws<ArgumentNullException>();
    }
}
