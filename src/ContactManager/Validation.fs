module Validation

open System
open System.Text.RegularExpressions


let validateName (name: string) : Result<string, string> =
    let n = name.Trim()
    if String.IsNullOrWhiteSpace n then Error "Name is required"
    elif n.Length > 50 then Error "Name must be 50 characters or fewer"
    else Ok n

let validatePhone (phone: string) : Result<string, string> =
    let p = phone.Trim()
    let digits = if p.StartsWith "+" then p.Substring 1 else p
    if String.IsNullOrWhiteSpace p then Error "Phone is required"
    elif digits = "" || not (digits |> Seq.forall Char.IsDigit) then
        Error "Phone must contain digits only (optional leading +)"
    elif digits.Length < 7 || digits.Length > 15 then
        Error "Phone must be between 7 and 15 digits"
    else Ok p

let private emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$"

let validateEmail (email: string) : Result<string, string> =
    let e = email.Trim()
    if String.IsNullOrWhiteSpace e then Error "Email is required"
    elif not (Regex.IsMatch(e, emailPattern)) then Error "Invalid email format"
    else Ok e

let validate (name: string) (phone: string) (email: string) : Result<string * string * string, string> =
    match validateName name with
    | Error msg -> Error msg
    | Ok n ->
        match validatePhone phone with
        | Error msg -> Error msg
        | Ok p ->
            match validateEmail email with
            | Error msg -> Error msg
            | Ok e -> Ok (n, p, e)