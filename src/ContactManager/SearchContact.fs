module SearchContact

open System
open Models

let matchesName (query: string) (contact: Contact) : bool =
    contact.Name.Contains(query, StringComparison.OrdinalIgnoreCase)

let searchByName (query: string) (contacts: ContactBook) : Contact list =
    let trimmedQuery =
        if isNull query then "" else query.Trim()

    let allContacts =
        contacts
        |> Map.toList
        |> List.map snd

    if String.IsNullOrEmpty trimmedQuery then
        allContacts
    else
        allContacts
        |> List.filter (matchesName trimmedQuery)
