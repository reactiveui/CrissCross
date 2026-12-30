// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="TemplateButtonSource"/>.</summary>
public sealed class TemplateButtonSourcePropertyTests
{
    /// <summary>The number of names each property is given.</summary>
    private const int Samples = 2000;

    /// <summary>The primary button's name, as the dialog templates write it.</summary>
    private const string PrimaryName = "PART_PrimaryButton";

    /// <summary>The secondary button's name, as the dialog templates write it.</summary>
    private const string SecondaryName = "PART_SecondaryButton";

    /// <summary>The close button's name, as the dialog templates write it.</summary>
    private const string CloseName = "PART_CloseButton";

    /// <summary>The names that are generated as they are: the three buttons, and no name.</summary>
    private static readonly string?[] FixedNames = [PrimaryName, SecondaryName, CloseName, null];

    /// <summary>A part name: one of the three buttons, no name, or any other text.</summary>
    private static readonly Gen<string?> PartName = Gen.Select(Gen.Int[0, FixedNames.Length], Gen.String, Drawn.Of)
        .Select(static (choice, text) => choice < FixedNames.Length ? FixedNames[choice] : text);

    /// <summary>Checks a part name gives the value passed for its button, and every other name gives nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_GivesTheValuePassedForTheNamedButton()
    {
        Gen.Select(PartName, Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Sample(
            static (name, primary, secondary, close) =>
            {
                int? expected = name switch
                {
                    PrimaryName => primary,
                    SecondaryName => secondary,
                    CloseName => close,
                    _ => null,
                };

                return TemplateButtonSource.Find(name, primary, secondary, close) == expected;
            },
            iter: Samples);

        await Assert.That(TemplateButtonSource.Find(PrimaryName, MessageBoxButton.Primary, MessageBoxButton.Secondary, MessageBoxButton.Close))
            .IsEqualTo(MessageBoxButton.Primary);
    }

    /// <summary>Checks a source that is not a control of the owner's template never gives a button, whatever its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_GivesNothingForASourceOutsideTheTemplate()
    {
        var owner = new object();
        PartName.Sample(
            name => TemplateButtonSource.Find((object?)name, owner, MessageBoxButton.Primary, MessageBoxButton.Secondary, MessageBoxButton.Close) is null,
            iter: Samples);

        await Assert.That(TemplateButtonSource.Find(null, owner, MessageBoxButton.Primary, MessageBoxButton.Secondary, MessageBoxButton.Close)).IsNull();
    }
}
