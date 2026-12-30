// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Tests <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>Verifies a post that fails because the control has gone is dropped.</summary>
    /// <param name="disposed">Whether the control is disposed, rather than left without a handle.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task PostUnlessGone_ControlGone_DropsTheFailure(bool disposed)
    {
        var control = new Control();
        if (disposed)
        {
            _ = control.Handle;
            control.Dispose();
        }

        var failure = Failure(control);
        if (!disposed)
        {
            control.Dispose();
        }

        await Assert.That(failure).IsNull();
    }

    /// <summary>Verifies a post that fails while the control still has its handle reaches the caller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PostUnlessGone_ControlAlive_Throws()
    {
        using var control = new Control();
        _ = control.Handle;

        var failure = Failure(control);

        await Assert.That(failure).IsNotNull();
    }

    /// <summary>Makes a post that fails, and reports what reaches the caller.</summary>
    /// <param name="control">The control that owns the thread.</param>
    /// <returns>The exception, or null when it was dropped.</returns>
    private static InvalidOperationException? Failure(Control control)
    {
        try
        {
            ViewModelRoutedViewHost.PostUnlessGone(control, static () => throw new InvalidOperationException("The post failed."));
            return null;
        }
        catch (InvalidOperationException exception)
        {
            return exception;
        }
    }
}
