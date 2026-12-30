// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows.Resources;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.UriLoaderPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>UriLoader</c> keeps downloads in its cache.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>What already sits under the cache name.</summary>
    public enum Target
    {
        /// <summary>Nothing has the name.</summary>
        Absent = 0,

        /// <summary>A folder, which no download can replace.</summary>
        Folder = 1,

        /// <summary>A file within the limit that another load is reading.</summary>
        HeldFile = 2,

        /// <summary>A file over the limit that another load is reading.</summary>
        HeldLargeFile = 3,
    }

    /// <summary>A download takes its cache name unless the name is taken by something that cannot serve instead.</summary>
    /// <param name="taken">What already has the name.</param>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    [Arguments(Target.Absent)]
    [Arguments(Target.Folder)]
    [Arguments(Target.HeldFile)]
    [Arguments(Target.HeldLargeFile)]
    public async Task PublishCacheFile_FailsOnlyWhenNothingCanServe(Target taken)
    {
        var folder = Directory.CreateTempSubdirectory("crisscross-publish-");
        var source = Path.Combine(folder.FullName, "part");
        var target = Path.Combine(folder.FullName, "cached");
        await Write(source, [1]);
        if (taken == Target.Folder)
        {
            _ = Directory.CreateDirectory(target);
        }
        else if (taken != Target.Absent)
        {
            await Write(target, new byte[taken == Target.HeldFile ? Limit : Limit + 1]);
        }

        var failed = false;
        try
        {
            // A reader that does not share deletion stops the file being replaced.
            await using var held = taken is Target.HeldFile or Target.HeldLargeFile
                ? new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read)
                : null;
            UriLoader.PublishCacheFile(source, target, Limit);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            failed = true;
        }
        finally
        {
            folder.Delete(true);
        }

        await Assert.That(failed).IsEqualTo(taken is Target.Folder or Target.HeldLargeFile);
    }

    /// <summary>A mistake that is not about the file being in use is not taken for another load.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task PublishCacheFile_PassesOnOtherFailures() =>
        await Assert.That(static () => UriLoader.PublishCacheFile(string.Empty, "cached", Limit)).Throws<ArgumentException>();

    /// <summary>A resource the site of origin cannot supply is reported as a missing file.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task StreamOf_GivesTheStreamOrSaysTheFileIsMissing()
    {
        await using var content = new MemoryStream();

        await Assert.That(UriLoader.StreamOf(new(content, "image/gif"))).IsSameReferenceAs(content);
        await Assert.That(static () => UriLoader.StreamOf(null)).Throws<FileNotFoundException>();
    }
}
