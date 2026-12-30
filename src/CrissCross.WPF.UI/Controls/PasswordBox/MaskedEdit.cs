// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Applies an edit of masked text to the password behind it.</summary>
internal static class MaskedEdit
{
    /// <summary>Works out the password after text has been typed, pasted, replaced or deleted.</summary>
    /// <param name="password">The password before the edit.</param>
    /// <param name="text">The edited text: mask characters around any new input.</param>
    /// <param name="editEnd">The position in the edited text where the new input ends.</param>
    /// <param name="maskCharacter">The character that stands for each kept password character.</param>
    /// <returns>The new password.</returns>
    internal static string Apply(string password, string text, int editEnd, char maskCharacter)
    {
        var end = Math.Max(0, Math.Min(editEnd, text.Length));

        // A longer text means at least that many characters were put in, even when they look like the mask.
        var latestStart = Math.Max(0, end - Math.Max(0, text.Length - password.Length));
        var start = 0;
        while (start < latestStart && start < password.Length && text[start] == maskCharacter)
        {
            start++;
        }

        var kept = Math.Min(text.Length - end, password.Length - start);
        return new StringBuilder(start + (end - start) + kept)
            .Append(password, 0, start)
            .Append(text, start, end - start)
            .Append(password, password.Length - kept, kept)
            .ToString();
    }
}
