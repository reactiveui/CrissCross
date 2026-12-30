// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>TextBlock</c>.</summary>
public sealed partial class TextBlockPropertyTests
{
    /// <summary>The block keeps the runs it is given, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Inlines_KeepTheRuns() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TextBlock(),
            Gen.String[Gen.Char.AlphaNumeric, 0, 6].Array[0, 6],
            static (block, texts) =>
            {
                block.Inlines.Clear();
                foreach (var text in texts)
                {
                    block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = text });
                }

                if (block.Inlines.Count != texts.Length)
                {
                    return false;
                }

                for (var i = 0; i < texts.Length; i++)
                {
                    if (((Microsoft.UI.Xaml.Documents.Run)block.Inlines[i]).Text != texts[i])
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
