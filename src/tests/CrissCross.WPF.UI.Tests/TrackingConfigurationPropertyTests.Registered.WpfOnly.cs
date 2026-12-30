// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Storage;
using static CrissCross.Reactive.WPF.UI.Tests.TrackingConfigurationPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Storage;
using static CrissCross.WPF.UI.Tests.TrackingConfigurationPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how a type with registered accessors is tracked, and a type with nothing to track.</summary>
public sealed class TrackingConfigurationPropertyTests
{
    /// <summary>The default of the saved height.</summary>
    private const int DefaultHeight = 7;

    /// <summary>Verifies a registered type is saved, restored and released through its accessors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RegisteredAccessors_SaveAndRestoreTheType()
    {
        TrackedTypeRegistry.Register(
            typeof(RegisteredModel),
            new(
                static target => ((RegisteredModel)target).Key,
                [
                    TrackedPropertyAccessor.Create<RegisteredModel, int>("Width", static model => model.Width, static (model, value) => model.Width = value),
                    TrackedPropertyAccessor.Create<RegisteredModel, int>("Height", static model => model.Height, static (model, value) => model.Height = value, DefaultHeight),
                ],
                [new("Changed", static (target, handler) => ((RegisteredModel)target).Listen(handler))],
                [new("Closed", static (target, handler) => ((RegisteredModel)target).ListenForClose(handler))]));
        var folder = Directory.CreateTempSubdirectory(FolderPrefix);
        try
        {
            Gen.Select(Gen.Int, Gen.Int, Drawn.Of).Sample(
                (width, height) =>
                {
                    Tracker tracker = new(new JsonFileStore(folder.FullName));

                    // Tracking restores what an earlier run stored, so each run has its own identifier.
                    var key = Guid.NewGuid().ToString("N");
                    RegisteredModel saved = new() { Key = key };
                    tracker.Track(saved);
                    saved.Width = width;
                    saved.Height = height;
                    saved.RaiseChanged();
                    saved.RaiseClosed();
                    var released = saved.Listeners == 0;
                    RegisteredModel restored = new() { Key = key };
                    tracker.Track(restored);
                    tracker.Apply(restored);
                    var kept = restored.Width == width && restored.Height == height;
                    tracker.ApplyDefaults(restored);
                    return released && kept && restored.Height == DefaultHeight && restored.Width == width;
                },
                iter: 10,
                threads: 1);
        }
        finally
        {
            folder.Delete(true);
        }

        await Task.CompletedTask;
    }

    /// <summary>Verifies a property that cannot be read does not stop the others being restored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnreadableProperty_DoesNotStopTheOthers()
    {
        var folder = Directory.CreateTempSubdirectory(FolderPrefix);
        try
        {
            Tracker tracker = new(new JsonFileStore(folder.FullName));
            var configuration = tracker.Configure(typeof(RegisteredModel));
            configuration.TrackedProperties.Clear();
            configuration.TrackedProperties["Broken"] = new(static _ => throw new InvalidOperationException(), static (_, _) => { }, 1);
            RegisteredModel model = new() { Key = "broken" };

            await Assert.That(() => tracker.Apply(model)).ThrowsNothing();
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Runs an action when disposed.</summary>
    /// <param name="release">The action.</param>
    internal sealed class Release(Action release) : IDisposable
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => release();
    }

    /// <summary>A model tracked through registered accessors.</summary>
    [DebuggerDisplay("RegisteredModel: {Key}")]
    private sealed class RegisteredModel
    {
        /// <summary>The handler that saves.</summary>
        private Action? _changed;

        /// <summary>The handler that stops tracking.</summary>
        private Action? _closed;

        /// <summary>Gets or sets the tracking identifier.</summary>
        internal string Key { get; set; } = string.Empty;

        /// <summary>Gets or sets a saved width.</summary>
        internal int Width { get; set; }

        /// <summary>Gets or sets a saved height, which has a default.</summary>
        internal int Height { get; set; }

        /// <summary>Gets how many handlers are attached.</summary>
        internal int Listeners => (_changed is null ? 0 : 1) + (_closed is null ? 0 : 1);

        /// <summary>Raises the save event.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseChanged() => _changed?.Invoke();

        /// <summary>Raises the close event.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseClosed() => _closed?.Invoke();

        /// <summary>Listens to the save event.</summary>
        /// <param name="handler">The handler.</param>
        /// <returns>Releases the handler.</returns>
        internal Release Listen(Action handler)
        {
            _changed = handler;
            return new(() => _changed = null);
        }

        /// <summary>Listens to the close event.</summary>
        /// <param name="handler">The handler.</param>
        /// <returns>Releases the handler.</returns>
        internal Release ListenForClose(Action handler)
        {
            _closed = handler;
            return new(() => _closed = null);
        }
    }
}
