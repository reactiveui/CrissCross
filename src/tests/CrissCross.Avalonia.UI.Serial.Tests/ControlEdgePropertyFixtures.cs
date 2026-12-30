// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the control edge tests share.</summary>
internal static class ControlEdgePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 40;

    /// <summary>The disposals asked of one control.</summary>
    internal const int Asks = 3;

    /// <summary>The allowed rounding.</summary>
    internal const double Tolerance = 0.0001;

    /// <summary>The largest offset of a control from its root.</summary>
    internal const int Farthest = 200;

    /// <summary>Calls a colour picker's template handler.</summary>
    /// <param name="picker">The picker.</param>
    /// <param name="args">The template, or nothing.</param>
    [System.Runtime.CompilerServices.UnsafeAccessor(System.Runtime.CompilerServices.UnsafeAccessorKind.Method, Name = "OnApplyTemplate")]
    internal static extern void ApplyTemplate(ColorPicker picker, global::Avalonia.Controls.Primitives.TemplateAppliedEventArgs? args);

    /// <summary>A navigation control whose disposal can be asked for either way.</summary>
    internal sealed class Releasing : NavigationControl
    {
        /// <summary>Gets how many times disposal was asked for.</summary>
        internal int Releases { get; private set; }

        /// <summary>Asks for disposal.</summary>
        /// <param name="disposing">Whether managed state is released.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            Releases++;
            base.Dispose(disposing);
        }
    }

    /// <summary>A command which counts its runs.</summary>
    /// <param name="allows">Whether it may run.</param>
    internal sealed class Counting(bool allows) : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <summary>Gets the number of runs.</summary>
        internal int Runs { get; private set; }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => allows;

        /// <inheritdoc/>
        public void Execute(object? parameter) => Runs++;
    }
}
