# Troubleshooting

Find the symptom, then try the fix.

| Symptom | Fix |
| --- | --- |
| WPF controls render partly dark and partly light | Ensure both `ControlsDictionary` and the selected `ThemesDictionary` are merged once at app startup. Avoid mixing external theme dictionaries after CrissCross resources unless intentional. |
| WPF resource cannot find a CrissCross style | Confirm `xmlns:ui="https://github.com/reactivemarbles/CrissCross.ui"` and `ControlsDictionary` are loaded before views are created. |
| Avalonia control templates are missing | Confirm `StyleInclude Source="avares://CrissCross.Avalonia.UI/Themes/Index.axaml"` is present after the base Avalonia theme. |
| MAUI static resource is missing | Call `Resources.UseCrissCrossMauiUiResources()` or merge `<styles:CrissCrossMauiUi />` in application resources. |
| Reactive command reports wrong parameter type | Bind commands with the parameter type the `ReactiveCommand<TInput,TOutput>` expects. Use `ReactiveCommand<RxVoid, RxVoid>` for parameterless buttons, or pass a strongly typed command parameter. |
| WebView2 fails at startup | Install the Microsoft Edge WebView2 runtime. For `NavigationWebView`, call `EnsureCoreWebView2Async()`; for `WebView2Wpf`, create a `CoreWebView2Environment` and pass it to `EnsureCoreWebView2Async(environment)` before script calls. |
| Navigation resolves no view | Register the view with the ReactiveUI view locator or the `NavigationRegistry`, and ensure the view implements the expected `IViewFor<TViewModel>` contract where required. |
