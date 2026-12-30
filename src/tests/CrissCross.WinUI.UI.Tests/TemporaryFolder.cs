// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A folder that one test writes to, deleted when it is released.</summary>
[System.Diagnostics.DebuggerDisplay("{Path}")]
internal sealed class TemporaryFolder : IDisposable
{
    /// <summary>Gets the folder. It does not exist at first.</summary>
    internal string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"crisscross-winui-{Guid.NewGuid():N}");

    /// <inheritdoc />
    public void Dispose()
    {
        if (!Directory.Exists(Path))
        {
            return;
        }

        Directory.Delete(Path, recursive: true);
    }
}
