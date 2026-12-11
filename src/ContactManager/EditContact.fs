module EditContact

open Models

let editContact
    (existingContacts: ContactBook)
    (id: int)
    (name: string)
    (phone: string)
    (email: string)
    : Result<ContactBook, string> =

    match Map.tryFind id existingContacts with
    | None -> Error "Contact not found."
    | Some existingContact ->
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
                        |> Map.exists (fun existingId contact ->
                            existingId <> id
                            && Validation.normalizedPhoneKey contact.Phone = phoneKey)

                    if isDuplicate then
                        Error "A contact with this phone number already exists."
                    else
                        let updatedContact =
                            { existingContact with
                                Name = validName
                                Phone = validPhone
                                Email = validEmail }

                        Ok(Map.add id updatedContact existingContacts)