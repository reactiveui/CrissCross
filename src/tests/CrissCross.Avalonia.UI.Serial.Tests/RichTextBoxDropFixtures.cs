// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box drop tests share.</summary>
internal static class RichTextBoxDropFixtures
{
    /// <summary>The text that is dropped.</summary>
    internal const string Dropped = "dropped";

    /// <summary>The longest time to wait for the editor to read a file.</summary>
    internal static readonly TimeSpan ReadTimeout = TimeSpan.FromMinutes(1);

    /// <summary>A point on the editor.</summary>
    internal static readonly Point Target = new(20, 20);

    /// <summary>Drags items over the editor and drops them.</summary>
    /// <param name="host">The window with the editor.</param>
    /// <param name="items">The items.</param>
    /// <remarks>The editor may still be reading files afterwards.</remarks>
    internal static void Drop(ControlHost host, params DataTransferItem[] items)
    {
        var data = new DataTransfer();
        foreach (var item in items)
        {
            data.Add(item);
        }

        foreach (var type in new[] { RawDragEventType.DragEnter, RawDragEventType.DragOver, RawDragEventType.Drop })
        {
            host.Window.DragDrop(Target, type, data, DragDropEffects.Copy);
        }
    }

    /// <summary>A temporary folder with files to drop.</summary>
    internal sealed class DropFolder : IDisposable
    {
        /// <summary>The path of the folder.</summary>
        private readonly string _path = Directory.CreateTempSubdirectory("crisscross-drop-").FullName;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Pump.DeleteFolder(_path);

        /// <summary>Adds a file with the dropped text.</summary>
        /// <param name="host">The window that opens the file.</param>
        /// <param name="name">The name of the file.</param>
        /// <returns>The item to drop.</returns>
        internal async Task<DataTransferItem> AddFileAsync(ControlHost host, string name)
        {
            var path = Path.Combine(_path, name);
            await File.WriteAllTextAsync(path, Dropped);
            return DataTransferItem.CreateFile((await host.Window.StorageProvider.TryGetFileFromPathAsync(path))!);
        }

        /// <summary>Adds a folder.</summary>
        /// <param name="host">The window that opens the folder.</param>
        /// <param name="name">The name of the folder.</param>
        /// <returns>The item to drop.</returns>
        internal async Task<DataTransferItem> AddFolderAsync(ControlHost host, string name)
        {
            var path = Directory.CreateDirectory(Path.Combine(_path, name)).FullName;
            return DataTransferItem.CreateFile((await host.Window.StorageProvider.TryGetFolderFromPathAsync(path))!);
        }
    }
}
