[<AutoOpen>]
module Photino.Fun.FluentBlazor.App

open System
open Microsoft.AspNetCore.Components.Web
open Microsoft.Extensions.Logging
open Microsoft.Extensions.Options
open Microsoft.FluentUI.AspNetCore.Components
open Fun.Blazor
open Fun.Blazor.Router

let routes =
    html.route
        [| routeCi "/counter" counterPage
           routeCi "/fetchdata" fetchDataPage
           routeAny homePage |]

let app =
    html.inject
        (fun
            (hook: IComponentHook,
             store: IShareStore,
             themeService: IThemeService,
             options: IOptions<AppSettings>,
             logger: ILogger<IWeatherDataService>) ->

            hook.AddFirstAfterRenderTask(fun _ ->
                task {
                    try
                        store.CultureName.Publish options.Value.CultureName
                        let! themeSettings = themeService.GetThemeSettingsAsync()

                        if not (isNull (box themeSettings)) then
                            store.Theme.Publish themeSettings.Mode

                            if not (String.IsNullOrWhiteSpace themeSettings.Color) then
                                store.AccentColor.Publish themeSettings.Color
                    with ex ->
                        logger.LogError(ex, "Error initializing theme settings")
                })

            ErrorBoundary'' {
                ErrorContent(fun e ->
                    FluentLabel'' {
                        style' "color: var(--colorPaletteRedForeground1);"
                        string e
                    })

                FluentToastProvider''
                FluentMessageBarProvider''
                FluentDialogProvider''
                FluentTooltipProvider''

                FluentLayout'' {
                    FluentLayoutItem'' {
                        Area LayoutArea.Header
                        appHeader
                    }

                    FluentLayoutItem'' {
                        Area LayoutArea.Navigation
                        navmenus
                    }

                    FluentLayoutItem'' {
                        Area LayoutArea.Content

                        div {
                            class' "content"

                            FluentLabel'' {
                                Size LabelSize.Large
                                SectionOutlet'' { SectionName "Title" }
                            }

                            routes
                        }
                    }

                    FluentLayoutItem'' {
                        Area LayoutArea.Footer
                        appFooter
                    }
                }
            })

type App() =
    inherit FunComponent()

    override _.Render() = app
