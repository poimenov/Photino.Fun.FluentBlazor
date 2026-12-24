[<AutoOpen>]
module Photino.Fun.FluentBlazor.CounerPage

open Microsoft.FluentUI.AspNetCore.Components
open Microsoft.Extensions.Localization
open Fun.Blazor

let counterPage =
    html.inject
        (fun (store: IShareStore, notification: INotificationService, localizer: IStringLocalizer<SharedResources>) ->
            fragment {
                adapt {
                    let! count = store.Count
                    let! _cultureName = store.CultureName

                    SectionContent'' {
                        SectionName "Title"
                        localizer["Counter"]
                    }

                    p {
                        localizer["CurrentCount"]
                        count
                    }

                    FluentButton'' {
                        Appearance ButtonAppearance.Primary

                        OnClick(fun _ ->
                            store.Count.Publish((+) 1)
                            let currCount = string localizer["CurrentCount"]
                            let success = string localizer["Success"]

                            notification.ShowSuccessToastAsync(success, $"{currCount} {store.Count.Value}")
                            |> ignore)

                        localizer["ClickMe"]
                    }
                }
            })
