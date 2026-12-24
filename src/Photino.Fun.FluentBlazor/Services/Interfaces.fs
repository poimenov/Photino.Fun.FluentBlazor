[<AutoOpen>]
module Photino.Fun.FluentBlazor.Interfaces

open System.Diagnostics
open System

type IProcessLauncherService =
    abstract member Start: ProcessStartInfo -> unit

type ILinkOpeningService =
    abstract member OpenUrl: url: string -> unit

type IWeatherDataService =
    abstract member GetWeatherDataAsync: unit -> Async<Result<WeatherForecastProvider.WeatherForecast array, Exception>>
