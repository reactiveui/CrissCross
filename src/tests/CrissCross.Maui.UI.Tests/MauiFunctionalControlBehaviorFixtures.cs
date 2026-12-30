// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui functional control behavior tests share.</summary>
internal static class MauiFunctionalControlBehaviorFixtures
{
    /// <summary>Provides the number of default EmptyState layout rows.</summary>
    internal const int EmptyStateDefaultRows = 4;

    /// <summary>Provides the number of validation message rows used by the validation summary test.</summary>
    internal const int ValidationMessageCount = 2;

    /// <summary>Provides the number of rendered step rows used by the stepper test.</summary>
    internal const int RenderedStepRowCount = 4;

    /// <summary>Provides the first step key.</summary>
    internal const string DetailsStepKey = "details";

    /// <summary>Provides the current step key.</summary>
    internal const string ReviewStepKey = "review";

    /// <summary>Provides the empty state title text.</summary>
    internal const string EmptyStateTitle = "No pumps configured";

    /// <summary>Provides the next step key.</summary>
    internal const string SubmitStepKey = "submit";

    /// <summary>Captures command execution and the most recent command parameter.</summary>
    internal sealed class CaptureCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets the most recent command parameter.</summary>
        public object? LastParameter { get; private set; }

        /// <summary>Gets a value indicating whether the command has executed.</summary>
        public bool WasExecuted { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
            LastParameter = parameter;
            WasExecuted = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
