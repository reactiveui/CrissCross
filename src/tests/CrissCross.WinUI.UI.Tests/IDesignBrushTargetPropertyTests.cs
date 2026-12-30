// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the contract of <c>IDesignBrushTarget</c>.</summary>
public sealed class IDesignBrushTargetPropertyTests
{
    /// <summary>A target of its own is given each design brush, and only in the designer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyDesignBrush_IsGivenTheBrushInTheDesigner() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BrushTarget(),
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            static (target, input) =>
            {
                var (background, painted, designer) = input;
                Brush? brush = painted ? new SolidColorBrush() : null;
                target.Applied.Clear();
                if (background)
                {
                    Design.ShowBackground(target, brush, designer);
                }
                else
                {
                    Design.ShowForeground(target, brush, designer);
                }

                var name = background ? nameof(Control.Background) : nameof(Control.Foreground);
                return designer
                    ? target.Applied.Count == 1 && target.Applied[0].Property == name && ReferenceEquals(target.Applied[0].Brush, brush)
                    : target.Applied.Count == 0;
            })).IsTrue();

    /// <summary>A target that records its brushes.</summary>
    private sealed class BrushTarget : ContentControl, IDesignBrushTarget
    {
        /// <summary>Gets the brushes.</summary>
        internal List<AppliedBrush> Applied { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void ApplyDesignBrush(string property, Brush? brush) => Applied.Add(new(property, brush));
    }

    /// <summary>A brush that was applied.</summary>
    /// <param name="Property">The name of the property.</param>
    /// <param name="Brush">The brush.</param>
    private sealed record AppliedBrush(string Property, Brush? Brush);
}
