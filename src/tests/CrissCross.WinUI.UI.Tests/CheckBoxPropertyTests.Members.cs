// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CheckBox = CrissCross.Reactive.WinUI.UI.Controls.CheckBox;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CheckBox = CrissCross.WinUI.UI.Controls.CheckBox;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>CheckBox</c>.</summary>
public sealed class CheckBoxPropertyTests
{
    /// <summary>A box without content narrows its minimum width, and content gives the width back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_NarrowsOnlyWhileThereIsNoContent() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CheckBox(),
            Gen.OneOf(null, string.Empty, "a", "text").Array[1, 6],
            static (_, contents) =>
            {
                var box = new CheckBox { Content = "start" };
                foreach (var content in contents)
                {
                    box.Content = content;
                    var narrowed = box.ReadLocalValue(NativeControl.MinWidthProperty) != DependencyProperty.UnsetValue;
                    if (narrowed != string.IsNullOrEmpty(content))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
