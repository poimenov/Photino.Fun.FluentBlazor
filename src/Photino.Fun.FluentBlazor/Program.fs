module Program

open System
open System.Globalization
open System.IO
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Logging
open Microsoft.Extensions.Options
open Microsoft.FluentUI.AspNetCore.Components
open log4net.Config
open Photino.Blazor
open Photino.Fun.FluentBlazor
open Microsoft.Extensions.Localization


[<STAThread>]
[<EntryPoint>]
let main args =
    let DATA_DIRECTORY = "DATA_DIRECTORY"
    AppDomain.CurrentDomain.SetData("DataDirectory", AppSettings.AppDataPath)
    Environment.SetEnvironmentVariable(DATA_DIRECTORY, AppSettings.AppDataPath)
    let builder = PhotinoBlazorAppBuilder.CreateDefault args

    builder.RootComponents.Add<App> "#app"

    let configuration =
        ConfigurationBuilder()
            .SetBasePath(AppSettings.AssemblyFolderPath)
            .AddJsonFile(Path.Combine(AppSettings.AssemblyFolderPath, AppSettings.AppConfigFileName), true, true)
            .Build()

    builder.Services.AddFunBlazorServer() |> ignore
    builder.Services.AddFluentUIComponents() |> ignore

    builder.Services.AddLogging(fun logging -> logging.ClearProviders().AddLog4Net() |> ignore<ILoggingBuilder>)
    |> ignore

    builder.Services.AddLocalization(fun options -> options.ResourcesPath <- "Resources")
    |> ignore

    builder.Services.AddTransient<IStringLocalizer<SharedResources>>(fun serviceProvider ->
        let factory = serviceProvider.GetRequiredService<IStringLocalizerFactory>()
        let localizer = factory.Create typeof<SharedResources>

        CultureAwareStringLocalizer<SharedResources>(localizer, fun () -> AppSettings.ActiveCulture)
        :> IStringLocalizer<SharedResources>)
    |> ignore

    builder.Services.AddSingleton<IConfiguration> configuration |> ignore
    builder.Services.Configure<AppSettings> configuration |> ignore

    builder.Services.AddSingleton<IProcessLauncherService, ProcessLauncherService>()
    |> ignore

    builder.Services.AddSingleton<ILinkOpeningService, LinkOpeningService>()
    |> ignore

    builder.Services.AddSingleton<IWeatherDataService, WeatherDataService>()
    |> ignore

    let application = builder.Build()
    let logger = application.Services.GetRequiredService<ILogger<_>>()
    logger.LogInformation "Starting application"

    let settings = application.Services.GetRequiredService<IOptions<AppSettings>>()
    settings.Value.ApplyCulture()

    let minWindowWidth = 800
    let minWindowHeight = 600

    // customize window
    application.MainWindow
        .RegisterSizeChangedHandler(
            EventHandler<Drawing.Size>(fun _ args ->
                settings.Value.WindowWidth <- args.Width
                settings.Value.WindowHeight <- args.Height
                lock settings.Value (fun () -> settings.Value.SaveAsync() |> Async.AwaitTask |> ignore))
        )
        .SetMinWidth(minWindowWidth)
        .SetMinHeight(minWindowHeight)
        .SetSize(settings.Value.WindowWidth, settings.Value.WindowHeight)
        .SetIconFile(Path.Combine(AppSettings.WwwRootFolderName, AppSettings.FavIconFileName))
        .SetTitle
        AppSettings.ApplicationName
    |> ignore

    AppDomain.CurrentDomain.UnhandledException.Add(fun e ->
        match e.ExceptionObject with
        | :? Exception as ex ->
            application.Services.GetRequiredService<ILogger<_>>().LogError(ex, ex.Message)
            application.MainWindow.ShowMessage(ex.Message, "Error") |> ignore
        | _ ->
            application.Services
                .GetRequiredService<ILogger<_>>()
                .LogError("Non-exception thrown: {0}", e.ExceptionObject))

    application.Run()
    0
