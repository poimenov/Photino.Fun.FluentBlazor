[<AutoOpen>]
module Photino.Fun.FluentBlazor.FetchDataPage

open System
open System.Linq
open Microsoft.Extensions.Localization
open Microsoft.FluentUI.AspNetCore.Components
open FSharp.Data.Adaptive
open Fun.Blazor

let fetchDataPage =
    html.inject
        (fun
            (store: IShareStore,
             hook: IComponentHook,
             weather: IWeatherDataService,
             notification: INotificationService,
             localizer: IStringLocalizer<SharedResources>) ->

            let forecasts =
                cval (Enumerable.Empty<WeatherForecastProvider.WeatherForecast>().AsQueryable())

            let message = cval Option<string>.None

            hook.AddFirstAfterRenderTask(fun () ->
                task {
                    let! result = weather.GetWeatherDataAsync()

                    match result with
                    | Ok data -> forecasts.Publish(data.AsQueryable())
                    | Error ex ->
                        message.Publish(Some ex.Message)

                        notification.ShowErrorToastAsync(string localizer["Error"], ex.Message)
                        |> ignore
                })

            adapt {
                let! weatherData = forecasts
                let! errorMessage = message
                let! _cultureName = store.CultureName

                fragment {
                    SectionContent'' {
                        SectionName "Title"
                        localizer["WeatherHeader"]
                    }

                    p { localizer["WeatherText"] }

                    if not (weatherData.Any()) && errorMessage.IsNone then
                        FluentProgressRing''
                    elif errorMessage.IsSome then
                        div { errorMessage.Value }
                    else
                        FluentDataGrid'' {
                            Items weatherData

                            PropertyColumn'' {
                                Title(string localizer["Date"])

                                Property(fun (x: WeatherForecastProvider.WeatherForecast) ->
                                    x.Date.ToString "dd MMM yyyy")
                            }

                            PropertyColumn'' {
                                Title(string localizer["TempC"])
                                Property(fun (x: WeatherForecastProvider.WeatherForecast) -> x.TemperatureC)
                            }

                            PropertyColumn'' {
                                Title(string localizer["TempF"])

                                Property(fun (x: WeatherForecastProvider.WeatherForecast) ->
                                    Math.Round(float x.TemperatureC * (9.0 / 5.0) + 32.0, 2))
                            }

                            PropertyColumn'' {
                                Title(string localizer["Summary"])
                                Property(fun (x: WeatherForecastProvider.WeatherForecast) -> x.Summary)
                            }
                        }
                }
            })
