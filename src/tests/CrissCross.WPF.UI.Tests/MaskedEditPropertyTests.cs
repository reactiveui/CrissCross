// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Reactive.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that an edit of masked text changes the password behind it in the same place.</summary>
public sealed class MaskedEditPropertyTests
{
    /// <summary>The mask character.</summary>
    private const char Mask = '*';

    /// <summary>The longest generated password or input.</summary>
    private const int MaxLength = 12;

    /// <summary>Passwords and input that do not contain the mask character.</summary>
    private static readonly Gen<string> Words = Gen.String[Gen.Char['a', 'f'], 0, MaxLength];

    /// <summary>A password, a selected range of it and the text put in its place.</summary>
    private static readonly Gen<Drawn<string, int, int, string>> Edits =
        from password in Words
        from start in Gen.Int[0, password.Length]
        from length in Gen.Int[0, password.Length - start]
        from input in Words
        select Drawn.Of(password, start, length, input);

    /// <summary>Verifies typing, pasting, replacing and deleting all change the selected range and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ReplacesOnlyTheSelectedRange() =>
        await Assert.That(static () => Edits.Sample(static edit =>
        {
            var (password, start, length, input) = edit;
            var text = new string(Mask, start) + input + new string(Mask, password.Length - start - length);
            var expected = password[..start] + input + password[(start + length)..];
            return MaskedEdit.Apply(password, text, start + input.Length, Mask) == expected;
        })).ThrowsNothing();

    /// <summary>Verifies a typed character that looks like the mask is still added where it was typed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_TypedMaskCharacter_IsKept() =>
        await Assert.That(static () => Gen.Select(Words, Gen.Int[0, MaxLength], Drawn.Of).Sample(static (password, position) =>
        {
            var start = Math.Min(position, password.Length);
            var text = new string(Mask, password.Length + 1);
            var expected = password[..start] + Mask + password[start..];
            return MaskedEdit.Apply(password, text, start + 1, Mask) == expected;
        })).ThrowsNothing();

    /// <summary>Verifies a position outside the text is treated as the nearest end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_PositionOutsideTheText_DoesNotThrow()
    {
        const string Before = "abc";

        await Assert.That(MaskedEdit.Apply(Before, "***d", int.MaxValue, Mask)).IsEqualTo("abcd");
        await Assert.That(MaskedEdit.Apply(Before, "**", int.MinValue, Mask)).IsEqualTo("bc");
    }
}
