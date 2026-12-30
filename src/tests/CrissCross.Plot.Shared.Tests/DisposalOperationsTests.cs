// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests for <see cref="DisposalOperations"/>.</summary>
public sealed class DisposalOperationsTests
{
    /// <summary>Checks the resources are released when managed resources are being disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleaseManaged_WhenDisposing_ReleasesTheOwnersResources()
    {
        List<string> owner = [];

        DisposalOperations.ReleaseManaged(owner, true, static released => released.Add("released"));

        await Assert.That(owner).HasSingleItem();
    }

    /// <summary>Checks nothing is released when only unmanaged resources are being disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleaseManaged_WhenNotDisposing_ReleasesNothing()
    {
        List<string> owner = [];

        DisposalOperations.ReleaseManaged(owner, false, static released => released.Add("released"));

        await Assert.That(owner).IsEmpty();
    }

    /// <summary>Checks a resource that is held is disposed, and a missing one is passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_DisposesAResourceThatIsHeld()
    {
        HeldResource held = new();

        DisposalOperations.Release(held);
        DisposalOperations.Release(null);

        await Assert.That(held.IsDisposed).IsTrue();
    }

    /// <summary>Checks a missing argument is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleaseManaged_WithAMissingArgument_Throws()
    {
        await Assert.That(static () => DisposalOperations.ReleaseManaged<List<string>>(null!, true, static _ => { })).Throws<ArgumentNullException>();
        await Assert.That(static () => DisposalOperations.ReleaseManaged(new List<string>(), true, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>A resource that remembers that it was disposed.</summary>
    private sealed class HeldResource : IDisposable
    {
        /// <summary>Gets a value indicating whether the resource was disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc/>
        public void Dispose() => IsDisposed = true;
    }
}
