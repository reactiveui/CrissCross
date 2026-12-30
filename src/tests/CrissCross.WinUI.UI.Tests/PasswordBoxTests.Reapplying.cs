// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a password box with a new template or without a password.</summary>
public sealed partial class PasswordBoxTests
{
    /// <summary>The template name of the input.</summary>
    private const string InputName = "PART_Input";

    /// <summary>A new template gets the password, and the old input no longer changes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnApplyTemplate_NewTemplate_FollowsTheNewInput()
    {
        const string Part = $"<PasswordBox x:Name=\"{InputName}\"/>";
        var box = new PasswordBox { Template = InlineTemplate.Of(Part), Password = "secret" };
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            var old = TestWindow.Find<NativePasswordBox>(box, InputName)!;
            box.Template = InlineTemplate.Of(Part);
            _ = box.ApplyTemplate();
            box.UpdateLayout();
            var input = TestWindow.Find<NativePasswordBox>(box, InputName)!;
            var copied = input.Password;
            old.Password = "stale";
            input.Password = "fresh";
            _ = await TestWindow.WaitUntil(() => box.Password == "fresh");
            seen = $"{ReferenceEquals(old, input)} {copied} {box.Password}";
        });

        await Assert.That(seen).IsEqualTo("False secret fresh");
    }

    /// <summary>A password that is set to null leaves the input and the shown text empty.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Password_SetToNull_EmptiesTheInput()
    {
        var box = new PasswordBox { Password = null! };
        var seen = string.Empty;

        await TestWindow.Show(box, () =>
        {
            var input = TestWindow.Find<NativePasswordBox>(box, InputName)!;
            var first = $"'{input.Password}'";
            box.Password = "secret";
            box.Password = null!;
            seen = $"{first} '{input.Password}' '{box.Text}'";
        });

        await Assert.That(seen).IsEqualTo("'' '' ''");
    }
}
