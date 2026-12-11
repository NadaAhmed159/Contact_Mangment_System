module Storage

open System
open System.IO
open System.Text.Json
open Models

let private storageDirectory =
    Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."))

let private storagePath = Path.Combine(storageDirectory, "contacts.json")

let private legacyStoragePath =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactManager",
        "contacts.json"
    )

let private jsonOptions = JsonSerializerOptions(WriteIndented = true)

let loadContacts () : Result<ContactBook, string> =
    let sourcePath =
        if File.Exists(storagePath) then
            Some storagePath
        elif File.Exists(legacyStoragePath) then
            Some legacyStoragePath
        else
            None

    match sourcePath with
    | None ->
        Ok emptyBook
    | Some path ->
        try
            let contacts =
                File.ReadAllText(path)
                |> fun json -> JsonSerializer.Deserialize<Contact array>(json, jsonOptions)

            if isNull contacts then
                Error "The contacts file is empty or does not contain a JSON array."
            elif contacts |> Array.exists (fun contact -> isNull (box contact)) then
                Error "The contacts file contains an empty contact entry."
            elif contacts |> Array.exists (fun contact -> contact.Id <= 0) then
                Error "The contacts file contains an invalid contact ID."
            elif contacts |> Array.map (fun contact -> contact.Id) |> Array.distinct |> Array.length <> contacts.Length then
                Error "The contacts file contains duplicate contact IDs."
            else
                let contactBook =
                    contacts
                    |> Array.map (fun contact -> contact.Id, contact)
                    |> Map.ofArray

                if path = legacyStoragePath then
                    Directory.CreateDirectory(storageDirectory) |> ignore
                    File.Copy(legacyStoragePath, storagePath, false)

                Ok contactBook
        with
        | :? JsonException as error ->
            Error $"Could not parse contacts.json: {error.Message}"
        | :? IOException as error ->
            Error $"Could not read or migrate contacts.json: {error.Message}"
        | :? UnauthorizedAccessException as error ->
            Error $"Access to contacts.json was denied: {error.Message}"

let saveContacts (contacts: ContactBook) : Result<unit, string> =
    try
        Directory.CreateDirectory(storageDirectory) |> ignore

        let contactArray =
            contacts
            |> Map.toArray
            |> Array.map snd

        let json = JsonSerializer.Serialize(contactArray, jsonOptions)
        File.WriteAllText(storagePath, json)
        Ok()
    with
    | :? IOException as error ->
        Error $"Could not save contacts.json: {error.Message}"
    | :? UnauthorizedAccessException as error ->
        Error $"Access to contacts.json was denied: {error.Message}"
