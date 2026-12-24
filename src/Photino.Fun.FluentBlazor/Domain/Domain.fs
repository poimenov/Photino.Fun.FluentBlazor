[<AutoOpen>]
module Photino.Fun.FluentBlazor.AppDomain

open System
open FSharp.Data

type WeatherForecastProvider =
    JsonProvider<
        Sample="../../src/Photino.Fun.FluentBlazor/Domain/Samples/WeatherData.json",
        SampleIsList=true,
        RootName="WeatherForecast",
        Encoding="utf-8"
     >
