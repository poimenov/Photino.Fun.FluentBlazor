[<AutoOpen>]
module Photino.Fun.FluentBlazor.AppFooter

open Fun.Blazor
open Microsoft.FluentUI.AspNetCore.Components

let appFooter =
    html.inject (fun (los: ILinkOpeningService) ->
        div {
            style' "display: flex"

            FluentLink'' {
                IconEnd(Icons.Regular.Size16.ArrowExit())
                OnClick(fun _ -> los.OpenUrl "https://slaveoftime.github.io/Fun.Blazor.Docs/")

                "Fun.Blazor"
            }

            FluentSpacer''

            FluentLink'' {
                IconEnd(Icons.Regular.Size16.ArrowExit())
                OnClick(fun _ -> los.OpenUrl "https://www.tryphotino.io")

                "Photino"
            }
        })
