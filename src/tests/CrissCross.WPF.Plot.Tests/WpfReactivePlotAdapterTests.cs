// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the contracts of the WPF reactive plot adapter.</summary>
public sealed class WpfReactivePlotAdapterTests
{
    /// <summary>The source project that every plot package compiles in.</summary>
    private const string PlotProjectName = "CrissCross.Plot.Shared";

    /// <summary>Verifies WPF adapters document retention and clear state reset contracts.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfAdapters_DocumentRetentionAndClearStateResetContracts()
    {
        var adapter = RepositoryFiles.ReadSource(PlotProjectName, "ReactivePlotAdapter.cs");
        var dataLogger = RepositoryFiles.ReadSource(PlotProjectName, "Controls", "DataLoggerUI.cs");
        var signal = RepositoryFiles.ReadSource(PlotProjectName, "Controls", "SignalUI.cs");

        await Assert.That(adapter).Contains("PrepareSnapshotUpdate");
        await Assert.That(adapter).Contains("update.MaxPoints ?? int.MaxValue");
        await Assert.That(adapter).Contains("signal.ClearData");
        await Assert.That(dataLogger).Contains("RxObjectOperations.Dispose(in _state, disposing)");
        await Assert.That(signal).Contains("public void ClearData()");
    }
}
