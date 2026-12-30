// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.Tests;
#else
using CrissCross.WinUI.Tests;
#endif

// Every test of the serial assembly needs the WinUI application; the tests that run on its thread say so themselves.
[assembly: TestExecutor<WinUiApplicationTestExecutor>]
