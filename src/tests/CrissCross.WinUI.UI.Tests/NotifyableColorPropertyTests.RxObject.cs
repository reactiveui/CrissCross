// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Subject = CrissCross.Reactive.WinUI.UI.NotifyableColor;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using Subject = CrissCross.WinUI.UI.NotifyableColor;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reactive object members of <c>NotifyableColor</c>.</summary>
public sealed partial class NotifyableColorPropertyTests
{
    /// <summary>The display name is kept and announced once for each change, and the name is that of the type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayNameAndName_FollowTheObject() =>
        await Assert.That(RxObjectChecks.KeepsTheDisplayName(static () => new RxProbe())).IsTrue();

    /// <summary>Disposing once or more disposes everything the object owns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeAndIsDisposedAndDisposables_ReleaseWhatIsOwned() =>
        await Assert.That(RxObjectChecks.ReleasesWhatItOwns(static () => new RxProbe(), static probe => probe.Owned, static probe => probe.IsDisposed)).IsTrue();

    /// <summary>The navigation notices do nothing until a type overrides them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhenNavigatedFromAndWhenNavigatedToAndWhenNavigating_DoNothing() =>
        await Assert.That(RxObjectChecks.IgnoresNavigation(static () => new RxProbe(), static probe => probe.IsDisposed)).IsTrue();

    /// <summary>Reaches the protected members.</summary>
    private sealed class RxProbe() : Subject(new PickerStorage())
    {
        /// <summary>Gets what the object disposes with itself.</summary>
        internal CompositeDisposable Owned => Disposables;
    }

    /// <summary>Holds a colour state for the model.</summary>
    private sealed class PickerStorage : IColorStateStorage
    {
        /// <inheritdoc/>
        public ColorState ColorState { get; set; }
    }
}
