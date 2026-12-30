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

/// <summary>Checks <c>SplitButton</c>.</summary>
public sealed partial class SplitButtonPropertyTests
{
    /// <summary>Disposing can be repeated and keeps the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_CanBeRepeated() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(UiValues.Text, Gen.Int[1, 4], Drawn.Of),
            static (_, input) =>
            {
                var (content, times) = input;
                var button = new SplitButton { Content = content };
                for (var i = 0; i < times; i++)
                {
                    button.Dispose();
                }

                return Equals(button.Content, content);
            })).IsTrue();
}
