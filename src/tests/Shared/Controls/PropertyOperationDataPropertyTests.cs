// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the data passed to the property callbacks.</summary>
public sealed class PropertyOperationDataPropertyTests
{
    /// <summary>The longest generated name.</summary>
    private const int LongestName = 10;

    /// <summary>Verifies a callback can change the value and cancel the operation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_CanBeChangedByACallback()
    {
        Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, LongestName], Gen.Int, Gen.Bool, Drawn.Of).Sample(static (name, value, cancel) =>
        {
            var data = new PropertyOperationData(name, value);
            var same = new PropertyOperationData(name, value);
            var equal = data == same && data.Equals((object)same) && data.GetHashCode() == same.GetHashCode();
            var (property, read) = data;
            var initialised = new PropertyOperationData(name, value) { Value = name, Cancel = cancel };
            data.ReplaceValue(name);
            if (cancel)
            {
                data.CancelOperation();
            }

            var copy = data with { };
            return equal && property == name && Equals(read, value) && data.Property == name
                && Equals(data.Value, name) && data.Cancel == cancel && initialised == data && copy == data && data != same
                && data.ToString().Length > 0;
        });
        await Task.CompletedTask;
    }
}
