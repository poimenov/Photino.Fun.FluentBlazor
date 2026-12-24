[<AutoOpen>]
module Photino.Fun.FluentBlazor.NavMenu

open Microsoft.AspNetCore.Components.Routing
open Microsoft.FluentUI.AspNetCore.Components
open Microsoft.Extensions.Localization
open Fun.Blazor

let navmenus =
    html.injectWithNoKey (fun (store: IShareStore, localizer: IStringLocalizer<SharedResources>) ->
        adaptiview () {
            let! isMenuOpen = store.IsMenuOpen
            let! _cultureName = store.CultureName

            div {
                class' (
                    if isMenuOpen then
                        "navigation-pane expanded"
                    else
                        "navigation-pane collapsed"
                )

                button {
                    type' "button"
                    class' "nav-collapse-toggle"

                    title' (
                        if isMenuOpen then
                            "Collapse navigation"
                        else
                            "Expand navigation"
                    )

                    onclick (fun _ -> store.IsMenuOpen.Publish(not isMenuOpen))

                    FluentIcon'' {
                        Value(Icons.Regular.Size24.Navigation())
                        style' "width:20px;height:20px;"
                    }
                }

                FluentNav'' {
                    Width "100%"
                    BackgroundColor "var(--navigation-item-background)"
                    BackgroundColorHover "var(--navigation-item-hover-background)"

                    FluentNavItem'' {
                        Href "/"
                        Match NavLinkMatch.All
                        IconRest(Icons.Regular.Size20.Home())
                        Tooltip(string (localizer["Home"]))
                        if isMenuOpen then localizer["Home"] else ()
                    }

                    FluentNavItem'' {
                        Href "/counter"
                        Match NavLinkMatch.Prefix
                        IconRest(Icons.Regular.Size20.NumberSymbolSquare())
                        Tooltip(string (localizer["Counter"]))
                        if isMenuOpen then localizer["Counter"] else ()
                    }

                    FluentNavItem'' {
                        Href "/fetchdata"
                        Match NavLinkMatch.Prefix
                        IconRest(Icons.Regular.Size20.Temperature())
                        Tooltip(string (localizer["Weather"]))
                        if isMenuOpen then localizer["Weather"] else ()
                    }
                }
            }
        })
