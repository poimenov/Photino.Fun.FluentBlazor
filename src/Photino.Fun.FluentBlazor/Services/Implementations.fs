[<AutoOpen>]
module Photino.Fun.FluentBlazor.Services

open System
open System.Diagnostics
open System.IO
open Microsoft.Extensions.Logging
open System.Globalization
open Microsoft.Extensions.Localization
open Photino.Blazor
open FSharp.Data
open Microsoft.Extensions.Options
open System.Net.Http

type ProcessLauncherService() =
    interface IProcessLauncherService with
        member _.Start startInfo =
            use proc = Process.Start startInfo
            ()

type LinkOpeningService(logger: ILogger<LinkOpeningService>, processLauncher: IProcessLauncherService) =

    let tryResolveTarget (input: string) =
        if Path.IsPathFullyQualified input then
            Some(Path.GetFullPath input)
        else
            match Uri.TryCreate(input, UriKind.Absolute) with
            | true, uri when
                (uri.Scheme = Uri.UriSchemeHttp || uri.Scheme = Uri.UriSchemeHttps)
                && String.IsNullOrEmpty uri.UserInfo
                ->
                Some uri.AbsoluteUri
            | _ -> None

    interface ILinkOpeningService with
        member _.OpenUrl url =
            if String.IsNullOrWhiteSpace url || url <> url.Trim() then
                logger.LogWarning "Refusing to open an invalid or unsupported URL"
            else
                match tryResolveTarget url with
                | Some target ->
                    try
                        let startInfo = ProcessStartInfo(FileName = target, UseShellExecute = true)
                        processLauncher.Start startInfo
                    with ex ->
                        Debug.WriteLine ex
                        logger.LogError(ex, "Error while opening url = {url}", url)
                | None -> logger.LogWarning "Refusing to open an invalid or unsupported URL"

type WeatherDataService(logger: ILogger<WeatherDataService>, options: IOptions<AppSettings>, httpClient: HttpClient) =

    let path = $"sample-data/weather.json"

    interface IWeatherDataService with
        member _.GetWeatherDataAsync() : Async<Result<WeatherForecastProvider.WeatherForecast array, Exception>> =
            async {
                try
                    let! json = httpClient.GetStringAsync path |> Async.AwaitTask
                    return Ok(WeatherForecastProvider.ParseList json)
                with ex ->
                    Debug.WriteLine ex
                    let message = $"Error retrieving service data from the: {path}"
                    logger.LogError(ex, message)
                    return Error(Exception message)
            }

type SharedResources() = class end

type CultureAwareStringLocalizer<'T>(inner: IStringLocalizer, cultureProvider: unit -> CultureInfo) =
    let withCulture action =
        let currentCulture = CultureInfo.CurrentCulture
        let currentUICulture = CultureInfo.CurrentUICulture
        let culture = cultureProvider ()

        try
            CultureInfo.CurrentCulture <- culture
            CultureInfo.CurrentUICulture <- culture
            action ()
        finally
            CultureInfo.CurrentCulture <- currentCulture
            CultureInfo.CurrentUICulture <- currentUICulture

    interface IStringLocalizer with
        member _.Item
            with get (name: string) = withCulture (fun () -> inner.[name])

        member _.Item
            with get (name: string, arguments: obj array) = withCulture (fun () -> inner.[name, arguments])

        member _.GetAllStrings(includeParentCultures: bool) =
            withCulture (fun () -> inner.GetAllStrings includeParentCultures |> Seq.toArray :> seq<_>)

    interface IStringLocalizer<'T>
