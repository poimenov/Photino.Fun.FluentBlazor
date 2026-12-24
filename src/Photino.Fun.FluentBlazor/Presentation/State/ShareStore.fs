[<AutoOpen>]
module Photino.Fun.FluentBlazor.ShareStore

open Fun.Blazor
open Microsoft.FluentUI.AspNetCore.Components

type IShareStore with
    member store.Count = store.CreateCVal(nameof store.Count, 0)
    member store.IsMenuOpen = store.CreateCVal(nameof store.IsMenuOpen, true)
    member store.Theme = store.CreateCVal(nameof store.Theme, ThemeMode.Light)
    member store.AccentColor = store.CreateCVal(nameof store.AccentColor, "#036ac4")
    member store.CultureName = store.CreateCVal(nameof store.CultureName, "en-US")
