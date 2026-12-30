// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the registration of a window for UI Automation refuses and reports as documented.</summary>
[SupportedOSPlatform("windows")]
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextWindowsAutomationPropertyTests
{
    /// <summary>The number of windows sampled.</summary>
    private const int Samples = 20;

    /// <summary>Checks a window with no Win32 handle is refused, and each loss of a registration is reported for its window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registration_RefusesAndReports()
    {
        Gen.Int[1, 4].Sample(
            static count =>
            {
                using Listener listener = new();
                var windows = new Window[count];
                for (var index = 0; index < count; index++)
                {
                    windows[index] = new();
                    if (!IsRefused(windows[index]))
                    {
                        return false;
                    }

                    RichTextWindowsAutomation.ReportUnavailable(windows[index]);
                }

                Dispatcher.UIThread.RunJobs();
                return listener.Heard.SequenceEqual(windows)
                    && listener.Reason.Contains(nameof(global::Avalonia.Controls.NativeControlHost), StringComparison.Ordinal);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(IsRefused(new())).IsTrue();
    }

    /// <summary>Determines whether enabling a headless window is refused.</summary>
    /// <param name="window">The window.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsRefused(Window window)
    {
        try
        {
            using var registration = RichTextWindowsAutomation.Enable(window);
            return registration is null;
        }
        catch (PlatformNotSupportedException)
        {
            return true;
        }
    }

    /// <summary>Records each report of a lost registration while it lives.</summary>
    [System.Diagnostics.DebuggerDisplay("Listener: {Heard.Count}")]
    private sealed class Listener : IDisposable
    {
        /// <summary>The windows reported.</summary>
        private readonly List<Window> _heard = [];

        /// <summary>The reason last given.</summary>
        private string _reason = string.Empty;

        /// <summary>Initializes a new instance of the <see cref="Listener"/> class.</summary>
        public Listener() => RichTextWindowsAutomation.RegistrationUnavailable += Hear;

        /// <summary>Gets the windows reported.</summary>
        internal List<Window> Heard => _heard;

        /// <summary>Gets the reason last given.</summary>
        internal string Reason => _reason;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => RichTextWindowsAutomation.RegistrationUnavailable -= Hear;

        /// <summary>Records one report.</summary>
        /// <param name="sender">The window.</param>
        /// <param name="e">The report.</param>
        private void Hear(object? sender, RichTextWindowsAutomationUnavailableEventArgs e)
        {
            _heard.Add(e.Window);
            _reason = e.Reason;
        }
    }
}
