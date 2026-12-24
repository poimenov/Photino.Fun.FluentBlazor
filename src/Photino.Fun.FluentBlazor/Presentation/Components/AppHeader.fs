[<AutoOpen>]
module Photino.Fun.FluentBlazor.AppHeader

open System
open Microsoft.FluentUI.AspNetCore.Components
open Microsoft.Extensions.Localization
open Microsoft.Extensions.Options
open Fun.Blazor

let appHeader =
    html.inject
        (fun
            (store: IShareStore,
             options: IOptions<AppSettings>,
             themeService: IThemeService,
             los: ILinkOpeningService,
             localizer: IStringLocalizer<SharedResources>) ->

            FluentStack'' {
                Orientation Orientation.Horizontal
                VerticalAlignment VerticalAlignment.Center
                HorizontalGap "4px"
                Width "100%"

                a {
                    onclick (fun _ -> los.OpenUrl "https://www.fluentui-blazor.net/")

                    img {
                        src AppSettings.FavIconFileName
                        style { "height: 40px;cursor: pointer;" }
                        title' $"FluentUI Blazor"
                    }
                }

                FluentText'' {
                    Weight TextWeight.Bold
                    Size TextSize.Size600
                    class' "app-name"
                    title' $"v{typeof<AppSettings>.Assembly.GetName().Version}"

                    AppSettings.ApplicationName
                }

                FluentSpacer''

                adapt {
                    let! theme = store.Theme
                    let! accentColor = store.AccentColor
                    let! cultureName = store.CultureName

                    let colors =
                        [ "Blue", "#036ac4"
                          "Indigo", "#4f6bed"
                          "Teal", "#008272"
                          "Cyan", "#038387"
                          "Purple", "#8764b8"
                          "Pink", "#c239b3"
                          "Green", "#107c10"
                          "Gold", "#986f0b"
                          "Orange", "#ca5010"
                          "Red", "#d13438" ]

                    let colorItems =
                        fragment {
                            for label, accentHex in colors do
                                FluentMenuItem'' {
                                    role MenuItemRole.Radio

                                    checked' (
                                        not (isNull accentColor)
                                        && accentColor.Equals(accentHex, StringComparison.OrdinalIgnoreCase)
                                    )

                                    CheckedChanged(fun isChecked ->
                                        task {
                                            if isChecked.GetValueOrDefault() then
                                                let! isDark = themeService.IsDarkModeAsync()
                                                let mode = if isDark then ThemeMode.Dark else ThemeMode.Light

                                                let newThemeSettings = ThemeSettings(Color = accentHex, Mode = mode)

                                                do! themeService.SetThemeAsync newThemeSettings
                                                store.AccentColor.Publish accentHex
                                        })

                                    FluentIcon'' {
                                        slot' "start"
                                        Value(Icons.Filled.Size20.RectangleLandscape())
                                        style' $"color:{accentHex};"
                                    }

                                    label
                                }
                        }

                    let languageItems =
                        fragment {
                            for languageName, culture in [ "English", "en-US"; "Русский", "ru-RU" ] do
                                FluentMenuItem'' {
                                    role MenuItemRole.Radio
                                    checked' (cultureName = culture)

                                    CheckedChanged(fun isChecked ->
                                        task {
                                            if isChecked.GetValueOrDefault() then
                                                options.Value.CultureName <- culture
                                                options.Value.ApplyCulture()
                                                do! options.Value.SaveAsync()
                                                store.CultureName.Publish culture
                                        })

                                    languageName
                                }
                        }

                    FluentButton'' {
                        Id "SettingsMenuButton"
                        Appearance ButtonAppearance.Transparent
                        IconStart(Icons.Regular.Size20.Settings())
                        title' (string (localizer["Settings"]))
                    }

                    FluentMenu'' {
                        Trigger "SettingsMenuButton"

                        FluentMenuList'' {
                            FluentMenuItem'' {
                                OnClick(fun _ ->
                                    task {
                                        let! themeSettings = themeService.GetThemeSettingsAsync()

                                        let nextMode =
                                            if themeSettings.Mode = ThemeMode.Dark then
                                                ThemeMode.Light
                                            else
                                                ThemeMode.Dark

                                        let newThemeSettings =
                                            ThemeSettings(Color = themeSettings.Color, Mode = nextMode)

                                        store.Theme.Publish nextMode
                                        do! themeService.SetThemeAsync newThemeSettings
                                    })

                                FluentIcon'' {
                                    slot' "start"

                                    Value(
                                        if theme = ThemeMode.Dark then
                                            Icons.Regular.Size20.WeatherSunny() :> Icon
                                        else
                                            Icons.Regular.Size20.WeatherMoon() :> Icon
                                    )
                                }

                                span {
                                    localizer[if theme = ThemeMode.Dark then
                                                  "SwitchToLightMode"
                                              else
                                                  "SwitchToDarkMode"]
                                }
                            }

                            FluentMenuItem'' {
                                class' "scrollable-submenu"
                                MenuItems colorItems

                                FluentIcon'' {
                                    slot' "start"
                                    Value(Icons.Regular.Size20.Color())
                                }

                                localizer["AccentColor"]
                            }

                            FluentMenuItem'' {
                                class' "scrollable-submenu"
                                MenuItems languageItems

                                FluentIcon'' {
                                    slot' "start"
                                    Value(Icons.Regular.Size20.LocalLanguage())
                                }

                                localizer["Language"]
                            }
                        }
                    }
                }
            })
