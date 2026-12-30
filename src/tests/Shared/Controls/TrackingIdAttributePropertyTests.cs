// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration.Attributes;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration.Attributes;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the tracking attributes.</summary>
public sealed class TrackingIdAttributePropertyTests
{
    /// <summary>Verifies the identity attribute keeps its arguments and the markers can be created.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments()
    {
        Gen.Select(Gen.Int, Gen.Bool, Drawn.Of).Sample(static (space, includeType) =>
        {
            var attribute = new TrackingIdAttribute(space, includeType);
            var plain = new TrackingIdAttribute();
            return Equals(attribute.Namespace, space) && attribute.IncludeType == includeType
                && plain.Namespace is null && !plain.IncludeType
                && new TrackableAttribute() is Attribute
                && new PersistOnAttribute() is Attribute
                && new StopTrackingOnAttribute() is Attribute;
        });
        await Task.CompletedTask;
    }
}
