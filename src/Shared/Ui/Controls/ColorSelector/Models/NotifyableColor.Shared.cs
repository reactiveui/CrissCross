// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using ReactiveUI;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Exposes stored color components in the units used by the picker. It reports changes to bindings.</summary>
/// <param name="colorStateStorage">The store that supplies the color and receives updates.</param>
/// <remarks>
/// Writing a component that is already set does nothing, so two bindings that follow each other come to rest.
/// Call <see cref="UpdateEverything"/> with the prior state when the underlying store changes outside a picker.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
#if CRISSCROSS_WINUI
[WinRT.GeneratedBindableCustomProperty]
public partial class NotifyableColor(IColorStateStorage colorStateStorage) : ReactiveObject, IRxObject
#else
public class NotifyableColor(IColorStateStorage colorStateStorage) : ReactiveObject, IRxObject
#endif
{
    /// <summary>The scale used to convert normalized color channels to byte channel values.</summary>
    private const double ColorChannelScale = byte.MaxValue;

    /// <summary>The scale used to convert normalized saturation, value, and lightness to percentages.</summary>
    private const double PercentageScale = 100D;

    /// <summary>The report of a change to <see cref="A"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs AlphaChanged = new(nameof(A));

    /// <summary>The report of a change to <see cref="RGB_R"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs RedChanged = new(nameof(RGB_R));

    /// <summary>The report of a change to <see cref="RGB_G"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs GreenChanged = new(nameof(RGB_G));

    /// <summary>The report of a change to <see cref="RGB_B"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs BlueChanged = new(nameof(RGB_B));

    /// <summary>The report of a change to <see cref="HSV_H"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HsvHueChanged = new(nameof(HSV_H));

    /// <summary>The report of a change to <see cref="HSV_S"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HsvSaturationChanged = new(nameof(HSV_S));

    /// <summary>The report of a change to <see cref="HSV_V"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HsvValueChanged = new(nameof(HSV_V));

    /// <summary>The report of a change to <see cref="HSL_H"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HslHueChanged = new(nameof(HSL_H));

    /// <summary>The report of a change to <see cref="HSL_S"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HslSaturationChanged = new(nameof(HSL_S));

    /// <summary>The report of a change to <see cref="HSL_L"/>, made once because a drag reports it often.</summary>
    private static readonly PropertyChangedEventArgs HslLightnessChanged = new(nameof(HSL_L));

    /// <summary>The disposables and display name.</summary>
    private RxObjectState _rxState = RxObjectOperations.CreateState();

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _rxState.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _rxState, value);
    }

    /// <summary>Gets a value indicating whether the instance is disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _rxState);

    /// <summary>Gets or sets opacity without changing the color itself.</summary>
    /// <value>Opacity from 0 (transparent) to 255 (opaque).</value>
    public double A
    {
        get => colorStateStorage.ColorState.A * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.A, value / ColorChannelScale))
            {
                return;
            }

            state.A = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the red intensity in the backing store.</summary>
    /// <value>Red intensity from 0 to 255.</value>
    public double RGB_R
    {
        get => colorStateStorage.ColorState.RGB_R * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.RGB_R, value / ColorChannelScale))
            {
                return;
            }

            state.RGB_R = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the green intensity in the backing store.</summary>
    /// <value>Green intensity from 0 to 255.</value>
    public double RGB_G
    {
        get => colorStateStorage.ColorState.RGB_G * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.RGB_G, value / ColorChannelScale))
            {
                return;
            }

            state.RGB_G = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the blue intensity in the backing store.</summary>
    /// <value>Blue intensity from 0 to 255.</value>
    public double RGB_B
    {
        get => colorStateStorage.ColorState.RGB_B * ColorChannelScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.RGB_B, value / ColorChannelScale))
            {
                return;
            }

            state.RGB_B = value / ColorChannelScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets hue in the hue, saturation, and value (HSV) model.</summary>
    /// <value>The hue angle in degrees.</value>
    public double HSV_H
    {
        get => colorStateStorage.ColorState.HSV_H;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSV_H, value))
            {
                return;
            }

            state.HSV_H = value;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSV saturation in the backing store.</summary>
    /// <value>Saturation as a percentage from 0 to 100.</value>
    public double HSV_S
    {
        get => colorStateStorage.ColorState.HSV_S * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSV_S, value / PercentageScale))
            {
                return;
            }

            state.HSV_S = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSV brightness in the backing store.</summary>
    /// <value>Brightness as a percentage from 0 to 100.</value>
    public double HSV_V
    {
        get => colorStateStorage.ColorState.HSV_V * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSV_V, value / PercentageScale))
            {
                return;
            }

            state.HSV_V = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets hue in the hue, saturation, and lightness (HSL) model.</summary>
    /// <value>The hue angle in degrees.</value>
    public double HSL_H
    {
        get => colorStateStorage.ColorState.HSL_H;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSL_H, value))
            {
                return;
            }

            state.HSL_H = value;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSL saturation in the backing store.</summary>
    /// <value>Saturation as a percentage from 0 to 100.</value>
    public double HSL_S
    {
        get => colorStateStorage.ColorState.HSL_S * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSL_S, value / PercentageScale))
            {
                return;
            }

            state.HSL_S = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets or sets the HSL lightness in the backing store.</summary>
    /// <value>Lightness from 0% (black) to 100% (white).</value>
    public double HSL_L
    {
        get => colorStateStorage.ColorState.HSL_L * PercentageScale;
        set
        {
            var state = colorStateStorage.ColorState;
            if (DoubleComparison.AreClose(state.HSL_L, value / PercentageScale))
            {
                return;
            }

            state.HSL_L = value / PercentageScale;
            colorStateStorage.ColorState = state;
        }
    }

    /// <summary>Gets the subscriptions that are released with this instance.</summary>
    protected CompositeDisposable Disposables => _rxState.Disposables;

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Notifies bindings about each component that differs from the prior state.</summary>
    /// <param name="oldValue">The state before the change. The method compares it with the state's current stored components.</param>
    public void UpdateEverything(ColorState oldValue)
    {
        var currentValue = colorStateStorage.ColorState;
        RaiseIfChanged(currentValue.A, oldValue.A, AlphaChanged);
        RaiseIfChanged(currentValue.RGB_R, oldValue.RGB_R, RedChanged);
        RaiseIfChanged(currentValue.RGB_G, oldValue.RGB_G, GreenChanged);
        RaiseIfChanged(currentValue.RGB_B, oldValue.RGB_B, BlueChanged);
        RaiseIfChanged(currentValue.HSV_H, oldValue.HSV_H, HsvHueChanged);
        RaiseIfChanged(currentValue.HSV_S, oldValue.HSV_S, HsvSaturationChanged);
        RaiseIfChanged(currentValue.HSV_V, oldValue.HSV_V, HsvValueChanged);
        RaiseIfChanged(currentValue.HSL_H, oldValue.HSL_H, HslHueChanged);
        RaiseIfChanged(currentValue.HSL_S, oldValue.HSL_S, HslSaturationChanged);
        RaiseIfChanged(currentValue.HSL_L, oldValue.HSL_L, HslLightnessChanged);
    }

#if !CRISSCROSS_WINUI
    /// <summary>Sets the opacity and the red, green and blue components in one write, so the store reports one change.</summary>
    /// <param name="a">The opacity from 0 to 255.</param>
    /// <param name="r">The red intensity from 0 to 255.</param>
    /// <param name="g">The green intensity from 0 to 255.</param>
    /// <param name="b">The blue intensity from 0 to 255.</param>
    internal void SetArgb(byte a, byte r, byte g, byte b)
    {
        var state = colorStateStorage.ColorState;
        state.SetARGB(a / ColorChannelScale, r / ColorChannelScale, g / ColorChannelScale, b / ColorChannelScale);
        colorStateStorage.ColorState = state;
    }
#endif

    /// <summary>Releases the subscriptions.</summary>
    /// <param name="disposing">True to release managed resources.</param>
    protected virtual void Dispose(bool disposing) => RxObjectOperations.Dispose(in _rxState, disposing);

    /// <summary>Raises a property change unless both component readings are close enough to match.</summary>
    /// <param name="currentValue">The component reading from the current state.</param>
    /// <param name="oldValue">The corresponding component reading before the change.</param>
    /// <param name="changed">The report for the binding property.</param>
    private void RaiseIfChanged(double currentValue, double oldValue, PropertyChangedEventArgs changed)
    {
        if (DoubleComparison.AreClose(currentValue, oldValue))
        {
            return;
        }

        ((IReactiveObject)this).RaisePropertyChanged(changed);
    }
}
