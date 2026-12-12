module SearchByPhone

open System
open Models

let matchesPhone (query: string) (contact: Contact) : bool =
    let normalizedQuery = Validation.normalizePhone query
    let normalizedPhone = Validation.normalizePhone contact.Phone

    normalizedQuery.Length > 0
    && normalizedPhone.Contains(normalizedQuery, StringComparison.Ordinal)

let searchByPhone (query: string) (contacts: ContactBook) : Contact list =
    let trimmedQuery =
        if isNull query then "" else query.Trim()

    let allContacts =
        contacts
        |> Map.toList
        |> List.map snd

    if String.IsNullOrEmpty trimmedQuery then
        allContacts
    elif Validation.normalizePhone trimmedQuery |> String.IsNullOrEmpty then
        []
    else
        allContacts
        |> List.filter (matchesPhone trimmedQuery)
