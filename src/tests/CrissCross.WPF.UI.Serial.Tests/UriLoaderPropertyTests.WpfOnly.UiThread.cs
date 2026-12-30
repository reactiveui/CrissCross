// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>UriLoader</c> that need WPF.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>Verifies an application resource address gives the resource, and a missing one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfAResource_GivesItsBytes()
    {
        const int Signature = 4;
        const string root = $"pack://application:,,,/{LibraryName.Value};component/Resources/Fonts/";
        await using var font = await Open(new($"{root}FluentSystemIcons-Regular.ttf"));
        await Assert.That(font.Length > Signature && await Fails(new($"{root}Absent.ttf"))).IsTrue();
    }

    /// <summary>Verifies a site of origin address reads beside the application.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfTheSiteOfOrigin_ReadsBesideTheApplication()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var name = $"{Path.GetRandomFileName()}.bin";
            var path = Path.Combine(AppContext.BaseDirectory, name);
            byte[] content = [1, 2, 3];
            await Write(path, content);
            try
            {
                var found = Holds(await Open(new($"pack://siteoforigin:,,,/{name}")), content);
                return found && await Fails(new($"pack://siteoforigin:,,,/{Path.GetRandomFileName()}.bin"));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
