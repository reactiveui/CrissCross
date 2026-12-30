// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data;
using Avalonia.Media;
using CsCheck;
using Border = Avalonia.Controls.Border;
using Panel = Avalonia.Controls.Panel;
using StackPanel = Avalonia.Controls.StackPanel;
using WrapPanel = Avalonia.Controls.WrapPanel;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>SymbolExtensions</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class SymbolExtensionsPropertyTests
{
    /// <summary>Checks each symbol turns into its character, and swaps to the other style and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolExtensions_SwapAndBack()
    {
        Gen.OneOf(Enum.GetValues<SymbolRegular>()).Sample(
            static symbol => symbol.Swap().Swap() == symbol && symbol.GetString() == CharacterOf((int)symbol),
            threads: 1);
        Gen.OneOf(Enum.GetValues<SymbolFilled>()).Sample(
            static symbol => symbol.Swap().Swap() == symbol && symbol.GetString() == CharacterOf((int)symbol),
            threads: 1);

        await Assert.That(UiAssembly.Assembly).IsEqualTo(typeof(SymbolIcon).Assembly);
    }

    /// <summary>Checks a symbol that both styles name swaps to the one of that name, not to its own number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Swap_GoesToTheSymbolOfTheSameName()
    {
        foreach (var filled in Enum.GetValues<SymbolFilled>())
        {
            var regular = Enum.Parse<SymbolRegular>(filled.ToString());

            await Assert.That(filled.Swap()).IsEqualTo(regular);
            await Assert.That(regular.Swap()).IsEqualTo(filled);
        }
    }

    /// <summary>Gets the text a symbol number should give.</summary>
    /// <param name="number">The number of the symbol.</param>
    /// <returns>The character, or nothing for the empty symbol.</returns>
    private static string CharacterOf(int number) => number == 0 ? string.Empty : char.ConvertFromUtf32(number);
}
