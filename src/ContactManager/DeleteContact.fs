module DeleteContact

open Models

let delete (id: int) (contacts: ContactBook) : Result<ContactBook, string> =
    match Map.tryFind id contacts with
    | None -> Error "Contact not found."
    | Some _ -> Ok(Map.remove id contacts)
