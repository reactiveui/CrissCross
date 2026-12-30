// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Title hook of <c>TreeGridHeader</c>.</summary>
public sealed partial class TreeGridHeaderPropertyTests
{
    /// <summary>The hook hears every change of the title.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTitleChanged_HearsEveryChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 6].Sample(
                static changes =>
                {
                    ProbedHeader header = new();
                    for (var i = 0; i < changes; i++)
                    {
                        header.Title = new('a', i + 1);
                    }

                    return header.Heard == changes;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A header that counts what its hook hears.</summary>
    private sealed class ProbedHeader : TreeGridHeader
    {
        /// <summary>Gets the number of changes heard.</summary>
        internal int Heard { get; private set; }

        /// <inheritdoc />
        protected override void OnTitleChanged()
        {
            Heard++;
            base.OnTitleChanged();
        }
    }
}
