// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>
    /// Verifies a derived keypad fails to build but can still hold itself, call the protected members and dispose.
    /// The base constructor cannot load its layout for another class, after it has already told the class about itself.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProtectedMembers_AcceptAnySenderAndAnUnmanagedDispose()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            DerivedPad.Captured = null;
            var refused = false;
            using var owner = new NumericPushButton();
            try
            {
                using DerivedPad built = new(owner);
                built.Close();
            }
            catch (Exception exception) when (exception.Message.Contains("resource identified by the URI", StringComparison.Ordinal))
            {
                refused = true;
            }

            if (DerivedPad.Captured is not { } pad)
            {
                return false;
            }

            Gen.String.Sample(pad.Press, iter: 20, threads: 1);
            pad.DisposeUnmanagedOnly();
            pad.Dispose();
            pad.Close();
            DerivedPad.Captured = null;
            return refused;
        }
    }

    /// <summary>A keypad that keeps hold of itself while its base class is still being built.</summary>
    private sealed class DerivedPad : NumberPad
    {
        /// <summary>Initializes a new instance of the <see cref="DerivedPad"/> class.</summary>
        /// <param name="owner">The owner of the keypad.</param>
        internal DerivedPad(INumberPadButton owner)
            : base(owner)
        {
        }

        /// <summary>Gets or sets the keypad that last reported a property change.</summary>
        internal static DerivedPad? Captured { get; set; }

        /// <summary>Calls the protected key handler.</summary>
        /// <param name="sender">What to pass as the key.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press(object sender) => DigitPress(sender, new());

        /// <summary>Disposes as a finalizer would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DisposeUnmanagedOnly() => Dispose(false);

        /// <inheritdoc/>
        protected override void OnInitialized(EventArgs e)
        {
            Captured = this;
            base.OnInitialized(e);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            Captured = this;
            base.OnPropertyChanged(e);
        }
    }
}
