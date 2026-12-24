[<AutoOpen>]
module Photino.Fun.FluentBlazor.AppSettings

open System
open System.Globalization
open System.IO
open System.Threading
open System.Text.Json

type public AppSettings() =
    static let mutable activeCulture = CultureInfo.GetCultureInfo "en-US"
    let saveSemaphore = new SemaphoreSlim(1, 1)
    static member ApplicationName = "Photino.Fun.FluentBlazor"
    static member FavIconFileName = "favicon.ico"
    static member LogConfigFileName = "log4net.config"
    static member AppConfigFileName = "appsettings.json"
    static member WwwRootFolderName = "wwwroot"
    static member AssemblyFolderPath = AppContext.BaseDirectory
    member val TimeOut: int = 10000 with get, set

    static member AppDataPath =
        Path.Combine(
            Environment.GetFolderPath Environment.SpecialFolder.LocalApplicationData,
            AppSettings.ApplicationName
        )

    static member LogConfigPath =
        Path.Combine(AppContext.BaseDirectory, AppSettings.LogConfigFileName)

    static member WwwRootFolderPath =
        Path.Combine(AppContext.BaseDirectory, AppSettings.WwwRootFolderName)

    member val WindowWidth: int = 1024 with get, set
    member val WindowHeight: int = 768 with get, set
    member val CultureName: string = "en-US" with get, set

    static member ActiveCulture = activeCulture

    static member SetActiveCulture(cultureName: string) =
        activeCulture <- CultureInfo.GetCultureInfo cultureName

    member this.ApplyCulture() =
        let culture = CultureInfo.GetCultureInfo this.CultureName
        AppSettings.SetActiveCulture this.CultureName
        CultureInfo.DefaultThreadCurrentCulture <- culture
        CultureInfo.DefaultThreadCurrentUICulture <- culture
        CultureInfo.CurrentCulture <- culture
        CultureInfo.CurrentUICulture <- culture

    member this.SaveAsync() =
        task {
            do! saveSemaphore.WaitAsync()

            try
                let filePath =
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppSettings.AppConfigFileName)

                let options = JsonSerializerOptions(WriteIndented = true)
                let jsonString = JsonSerializer.Serialize(this, options)
                do! File.WriteAllTextAsync(filePath, jsonString)
            finally
                saveSemaphore.Release() |> ignore
        }
