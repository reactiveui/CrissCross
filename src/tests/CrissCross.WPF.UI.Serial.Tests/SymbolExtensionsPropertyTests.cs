// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SymbolExtensions</c>.</summary>
public sealed partial class SymbolExtensionsPropertyTests
{
    /// <summary>Verifies the text of a symbol is the single character at its number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetString_IsTheCharacterAtTheSymbolsNumber()
    {
        Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(static (regular, filled) =>
            Reads(regular.GetString(), (int)regular)
            && Reads(filled.GetString(), (int)filled));
        await Task.CompletedTask;
    }

    /// <summary>Verifies swapping to the other style keeps the name whenever that style has it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Swap_KeepsTheName()
    {
        Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(static (regular, filled) =>
            (!Enum.IsDefined(typeof(SymbolFilled), regular.ToString()) || regular.Swap().ToString() == regular.ToString())
            && (!Enum.IsDefined(typeof(SymbolRegular), filled.ToString()) || filled.Swap().ToString() == filled.ToString()));
        await Task.CompletedTask;
    }
}
