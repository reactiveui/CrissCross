// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>MaskedEdit</c>.</summary>
public sealed class MaskedEditTests
{
    /// <summary>Typing and deleting in masked text changes the password at the same place.</summary>
    /// <param name="shown">The masked text after the edit.</param>
    /// <param name="end">Where the edit ended.</param>
    /// <param name="expected">The password after the edit.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("***d", 4, "abcd")]
    [Arguments("**", 2, "ab")]
    [Arguments("*x**", 2, "axbc")]
    public async Task Apply_EditsTheHiddenText(string shown, int end, string expected)
    {
        const string Hidden = "abc";

        await Assert.That(MaskedEdit.Apply(Hidden, shown, end, '*')).IsEqualTo(expected);
    }
}
