module AddContact

open Models

let addContact
    (existingContacts: ContactBook)
    (name: string)
    (phone: string)
    (email: string)
    : Result<ContactBook, string> =

    match Validation.validateName name with
    | Error error -> Error error
    | Ok validName ->
        match Validation.validatePhone phone with
        | Error error -> Error error
        | Ok validPhone ->
            match Validation.validateEmail email with
            | Error error -> Error error
            | Ok validEmail ->
                let phoneKey = Validation.normalizedPhoneKey validPhone

                let isDuplicate =
                    existingContacts
                    |> Map.exists (fun _ contact ->
                        Validation.normalizedPhoneKey contact.Phone = phoneKey)

                if isDuplicate then
                    Error "A contact with this phone number already exists."
                else
                    let contact =
                        { Id = nextId existingContacts
                          Name = validName
                          Phone = validPhone
                          Email = validEmail }

                    Ok(Map.add contact.Id contact existingContacts)
