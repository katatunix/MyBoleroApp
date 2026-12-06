module MyBoleroApp.Components.Image

open System
open Bolero
open Elmish
open Bolero.Html
open MudBlazor
open BudBlazor
open MyBoleroApp

type Data = {
    blobUrl: Js.URL
    sizeInBytes: int64
    loadingTime: TimeSpan
}

type State =
    | Loading
    | Done of Result<Data,exn>

type Model = {
    url: string
    ratio: float option
    state: State
} with
    member this.IsLoading =
        this.state.IsLoading

    member this.Data =
        match this.state with
        | Done (Ok data) -> Some data
        | _ -> None

type Msg =
    | StartLoad of url: string
    | EndLoad of Result<Data,exn>

let private loadCmd jsRuntime httpClient imageUrl =
    Cmd.OfAsync.either
        (fun imageUrl -> async {
            let start = DateTime.Now
            use! response = Http.getStream httpClient imageUrl
            let sizeInBytes = response.Stream.Length
            let! blobUrl = Js.createUrl jsRuntime response.Stream response.ContentType
            return {
                blobUrl = blobUrl
                sizeInBytes = sizeInBytes
                loadingTime = DateTime.Now - start
            }
        })
        imageUrl
        (Ok >> EndLoad)
        (Error >> EndLoad)

let init jsRuntime httpClient url ratio =
    {
        url = url
        ratio = ratio
        state = Loading
    },
    loadCmd jsRuntime httpClient url

let private dispose = function
    | Ok data -> (data.blobUrl: IDisposable).Dispose()
    | _ -> ()

let update jsRuntime httpClient msg model =
    match msg, model.state with
    | StartLoad _, Loading ->
        model, Cmd.none

    | StartLoad url, Done result ->
        dispose result
        { model with url = url; state = Loading },
        loadCmd jsRuntime httpClient url

    | EndLoad result, Loading ->
        { model with state = Done result }, Cmd.none

    | EndLoad result, Done _ ->
        dispose result
        model, Cmd.none

type private Component() =
    inherit ElmishComponent<Model,Msg>()

    override _.ShouldRender(oldModel, newModel) =
        oldModel.state <> newModel.state

    override _.View model _dispatch =
        let commonAttr =
            match model.ratio with
            | Some ratio ->
                attr.style $"height: auto; aspect-ratio: {ratio}"
            | None ->
                attr.empty()

        match model.state with
        | Loading ->
            comp<MudSkeleton> {
                attr.SkeletonType SkeletonType.Rectangle
                commonAttr
            }

        | Done (Ok data) ->
            comp<MudImage> {
                attr.Src data.blobUrl.Value
                commonAttr
            }

        | Done (Error _ex) ->
            comp<MudPaper> {
                attr.Square true
                attr.Class "mud-error"
                commonAttr
            }

let render model dispatch =
    ecomp<Component, Model, Msg> model dispatch { attr.empty() }
