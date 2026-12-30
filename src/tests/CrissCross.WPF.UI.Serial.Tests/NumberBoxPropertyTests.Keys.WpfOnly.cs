// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the stepping keys and the formatter the box accepts.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>Verifies the stepping keys move the number only while the box can be edited.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyUp_StepsOnlyWhenEditable()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Key[] keys = [Key.PageUp, Key.PageDown, Key.Up, Key.Down, Key.Enter, Key.Left, Key.A];
            Gen.Select(Gen.Int[0, keys.Length - 1], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (index, readOnly, wrapped) =>
                {
                    var key = keys[index];
                    const int Start = 50;
                    const int Fine = 1;
                    const int Coarse = 10;
                    var box = new KeyedBox { Value = Start, SmallChange = Fine, LargeChange = Coarse, IsReadOnly = readOnly };
                    box.TextWrapping = wrapped ? TextWrapping.Wrap : TextWrapping.NoWrap;
                    box.Release(new(Keyboard.PrimaryDevice, new OffscreenSource(), 0, key) { RoutedEvent = Keyboard.KeyUpEvent });
                    var step = key switch
                    {
                        Key.PageUp => Coarse,
                        Key.PageDown => -Coarse,
                        Key.Up => Fine,
                        Key.Down => -Fine,
                        _ => 0,
                    };
                    return (int)box.Value!.Value == Start + (readOnly ? 0 : step);
                },
                iter: 80,
                threads: 1);
            return true;
        }
    }

    /// <summary>Enter reads the typed number into a box of one line, and is left alone by one that wraps.</summary>
    /// <param name="wraps">Whether the box wraps its text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task OnKeyUp_TakesEnterOnlyOnOneLine(bool wraps)
    {
        const double Start = 1D;
        const double Typed = 7D;
        var box = new KeyedBox { Value = Start, TextWrapping = wraps ? TextWrapping.Wrap : TextWrapping.NoWrap };
        box.Text = "7";
        box.Release(new(Keyboard.PrimaryDevice, new OffscreenSource(), 0, Key.Enter) { RoutedEvent = Keyboard.KeyUpEvent });
        await Assert.That(box.Value!.Value.CompareTo(wraps ? Start : Typed) == 0).IsTrue();
    }

    /// <summary>A number box takes a release of any key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnKeyUp_TakesAReleaseOfAnyKey()
    {
        const double Start = 5D;
        var box = new KeyedNumberBox { Value = Start };
        var released = 0;
        var window = new System.Windows.Window { Content = box };
        window.Show();
        try
        {
            var source = PresentationSource.FromVisual(window)!;
            foreach (var key in Enum.GetValues<Key>())
            {
                if (key is Key.None or Key.DeadCharProcessed)
                {
                    continue;
                }

                box.Release(new(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.KeyUpEvent });
                released++;
            }
        }
        finally
        {
            window.Close();
        }

        await Assert.That(released > 0).IsTrue();
    }

    /// <summary>A box whose key release can be sent directly.</summary>
    [DebuggerDisplay("KeyedBox: {Value}")]
    private sealed class KeyedBox : NumberBox
    {
        /// <summary>Releases a key.</summary>
        /// <param name="e">The key.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(KeyEventArgs e) => OnKeyUp(e);
    }

    /// <summary>Releases keys into the box.</summary>
    private sealed class KeyedNumberBox : NumberBox
    {
        /// <summary>Releases one key.</summary>
        /// <param name="args">The release.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(KeyEventArgs args) => OnKeyUp(args);
    }
}
