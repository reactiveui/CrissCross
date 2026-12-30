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

/// <summary>Checks <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Applying the template and disposing can be repeated, and keep the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndDispose_CanBeRepeated() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(UiValues.Text, Gen.Bool.Array[1, 6], Drawn.Of),
            static (_, input) =>
            {
                var (content, steps) = input;
                var item = new LifetimeProbe { Content = content };
                foreach (var apply in steps)
                {
                    if (apply)
                    {
                        item.Apply();
                    }
                    else
                    {
                        item.Dispose();
                    }
                }

                item.Dispose();
                return Equals(item.Content, content);
            })).IsTrue();

    /// <summary>Applies the template.</summary>
    private sealed class LifetimeProbe : NavigationViewItem
    {
        /// <summary>Applies the template again.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Apply() => OnApplyTemplate();
    }
}
