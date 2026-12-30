// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using CsCheck;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the native child window host.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class WindowHostPropertyTests
{
    /// <summary>The longest operation sequence.</summary>
    private const int MaximumSteps = 8;

    /// <summary>Each sample shows real windows, so the count is small.</summary>
    private const int Iterations = 25;

    /// <summary>Generates valid element names.</summary>
    private static readonly Gen<string> Names =
        Gen.Select(Gen.Char["abcXYZ_"], Gen.String[Gen.Char["abcXYZ_019"], 0, 20], static (first, rest) => first + rest);

    /// <summary>The calls a host or WPF can make.</summary>
    private enum Step
    {
        /// <summary>Close the host.</summary>
        Close = 0,

        /// <summary>Dispose the host.</summary>
        Dispose = 1,

        /// <summary>Run the finalizer path of dispose.</summary>
        DisposeUnmanaged = 2,

        /// <summary>Build the child window under a parent.</summary>
        Build = 3,

        /// <summary>Destroy, naming the hosted window.</summary>
        DestroyChild = 4,

        /// <summary>Destroy, naming the parent window.</summary>
        DestroyOther = 5,
    }

    /// <summary>Verifies both constructors show the window under the given name with a handle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_AnyElementName_HostsAShownNamedWindow()
    {
        var checkedInputs = 0;
        Gen.Select(Names, Gen.Bool, Drawn.Of).Sample(
            (name, supply) =>
            {
                checkedInputs++;
                var supplied = supply ? new Window() : null;
                using var host = supply ? new WindowHost<Window>(name, supplied) : new WindowHost<Window>(name);
                var matches = host.Window.Name == name
                    && host.Window.IsVisible
                    && (supplied is null || ReferenceEquals(host.Window, supplied))
                    && !host.WindowHandle.IsInvalid;
                host.Close();
                return matches;
            },
            iter: Iterations,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Verifies the handle stays valid until the first close or dispose, and every later call is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_HandleIsValidUntilReleased()
    {
        var parent = new Window();
        HandleRef parentHandle = new(parent, new WindowInteropHelper(parent).EnsureHandle());
        var checkedInputs = 0;
        Gen.Enum<Step>().Array[1, MaximumSteps].Sample(
            steps =>
            {
                checkedInputs++;
                return FollowsModel(steps, parentHandle);
            },
            iter: Iterations,
            threads: 1);
        parent.Close();

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Runs one sequence against a host.</summary>
    /// <param name="steps">The calls.</param>
    /// <param name="parent">A parent window handle.</param>
    /// <returns>Whether the handle matched the model after every call.</returns>
    private static bool FollowsModel(Step[] steps, HandleRef parent)
    {
        var host = new ExposedWindowHost();
        var window = host.Window;
        var child = new WindowInteropHelper(window).Handle;
        var released = false;
        var agrees = true;
        foreach (var step in steps)
        {
            switch (step)
            {
                case Step.Close:
                {
                    host.Close();
                    released = true;
                    break;
                }

                case Step.Dispose:
                {
                    host.Dispose();
                    released = true;
                    break;
                }

                case Step.DisposeUnmanaged:
                {
                    host.DisposeCore(false);
                    break;
                }

                case Step.Build:
                {
                    agrees &= host.Build(parent).Handle == (released ? IntPtr.Zero : child);
                    break;
                }

                case Step.DestroyChild:
                {
                    host.Destroy(new(window, child));
                    break;
                }

                default:
                {
                    host.Destroy(parent);
                    break;
                }
            }

            agrees &= host.WindowHandle.IsClosed == released && !host.WindowHandle.IsInvalid;
        }

        host.Dispose();
        window.Close();
        return agrees;
    }

    /// <summary>Exposes the protected hosting callbacks.</summary>
    private sealed class ExposedWindowHost : WindowHost<Window>
    {
        /// <summary>Initializes a new instance of the <see cref="ExposedWindowHost"/> class.</summary>
        public ExposedWindowHost()
            : base("Exposed")
        {
        }

        /// <summary>Builds the child window.</summary>
        /// <param name="parent">The parent handle.</param>
        /// <returns>The child handle.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public HandleRef Build(HandleRef parent) => BuildWindowCore(parent);

        /// <summary>Runs the destroy callback.</summary>
        /// <param name="handle">The handle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Destroy(HandleRef handle) => DestroyWindowCore(handle);

        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
