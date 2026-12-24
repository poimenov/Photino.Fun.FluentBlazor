[<AutoOpen>]
module Photino.Fun.FluentBlazor.HomePage

open Microsoft.Extensions.Localization
open Fun.Blazor

let homePage =
    html.inject (fun (store: IShareStore, localizer: IStringLocalizer<SharedResources>) ->
        fragment {
            adapt {
                let! _cultureName = store.CultureName

                SectionContent'' {
                    SectionName "Title"
                    localizer["Home"]
                }

                p { localizer["HomeText"] }
            }
        })
