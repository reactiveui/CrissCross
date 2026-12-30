// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Host = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using Host = CrissCross.Avalonia.ViewModelRoutedViewHost;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="NavigationUserControlOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class NavigationUserControlOperationsPropertyTests
{
    /// <summary>Whatever is assigned, the control keeps its host and the host holds the latest content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateHost_MoveContentIntoHost_AndHandleContentChanged_KeepTheLatestContent() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, 6].Array[1, 5].Sample(
            static contents =>
            {
                var control = new UserControl { Name = contents[0] };
                var state = default(NavigationUserControlState);
                using var host = NavigationUserControlOperations.CreateHost(control, ref state, null);
                NavigationUserControlOperations.MoveContentIntoHost(control, host, ref state);
                foreach (var content in contents)
                {
                    control.Content = content;
                    NavigationUserControlOperations.HandleContentChanged(control, host, ref state, content);
                }

                return ReferenceEquals(control.Content, host)
                    && (string?)host.Content == contents[^1]
                    && host.HostName == contents[0];
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>A name given before there is a host is kept, and a blank one falls back to the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetHostName_Configure_AndRelease_UseTheNameOrTheControl() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const(" "), Gen.String[Gen.Char['a', 'z'], 1, 6]).Sample(
            static name =>
            {
                // Registering a named control names the host after it, so the control is named only when nothing is asked.
                using var control = new NavigationControl { Name = string.IsNullOrWhiteSpace(name) ? "control" : null };
                var state = default(NavigationUserControlState);
                NavigationUserControlOperations.SetHostName(control, null, ref state, name);
                var host = NavigationUserControlOperations.CreateHost(control, ref state, null);
                NavigationUserControlOperations.Configure(control, host, ref state);
                var isRight = host.HostName == (string.IsNullOrWhiteSpace(name) ? "control" : name);
                NavigationUserControlOperations.Release(control, host);
                return isRight && !ReferenceEquals(control.Content, host);
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>A disposal that keeps managed resources still counts as the first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BeginDispose_ReleasesAtMostOnce() =>
        await Assert.That(static () => Gen.Bool.Array[1, 6].Sample(
            static calls =>
            {
                var disposed = 0;
                var released = 0;
                foreach (var disposing in calls)
                {
                    released += NavigationUserControlOperations.BeginDispose(ref disposed, disposing) ? 1 : 0;
                }

                return released == (calls[0] ? 1 : 0);
            })).ThrowsNothing();
}
