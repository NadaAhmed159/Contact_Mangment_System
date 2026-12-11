module Validation

open System
open System.Globalization
open System.Net.Mail
open System.Text.RegularExpressions

let private normalizeOptionalText (value: string) : string option =
    if String.IsNullOrWhiteSpace(value) then
        None
    else
        Some(Regex.Replace(value.Trim(), @"\s+", " "))

let private isNameLetter (character: char) =
    Char.IsLetter(character)
    || Char.GetUnicodeCategory(character) = UnicodeCategory.NonSpacingMark

let validateName (name: string) : Result<string, string> =
    match normalizeOptionalText name with
    | None -> Error "Name is required."
    | Some normalizedName ->
        let letterCount =
            normalizedName
            |> Seq.filter isNameLetter
            |> Seq.length

        let isPunctuation character =
            character = '-'
            || character = '\''
            || character = '\u2019'
            || character = '.'

        let allowedCharacters =
            normalizedName
            |> Seq.forall (fun character ->
                isNameLetter character
                || Char.IsWhiteSpace(character)
                || isPunctuation character)

        let hasAdjacentPunctuation =
            normalizedName
            |> Seq.pairwise
            |> Seq.exists (fun (previous, current) ->
                isPunctuation previous && isPunctuation current)

        let startsOrEndsWithPunctuation =
            isPunctuation normalizedName.[0]
            || isPunctuation normalizedName.[normalizedName.Length - 1]

        if normalizedName.Length > 100 then
            Error "Name must be 100 characters or fewer."
        elif not allowedCharacters || letterCount < 2 then
            Error "Name must contain at least two letters and cannot contain numbers or unsupported symbols."
        elif hasAdjacentPunctuation || startsOrEndsWithPunctuation then
            Error "Punctuation must appear between parts of the name."
        else
            Ok normalizedName

let normalizePhone (phone: string) : string =
    if String.IsNullOrWhiteSpace(phone) then
        ""
    else
        phone
        |> Seq.filter Char.IsDigit
        |> Seq.toArray
        |> String

let normalizedPhoneKey (phone: string) : string =
    let digits = normalizePhone phone

    if digits.Length = 11 && digits.StartsWith("01", StringComparison.Ordinal) then
        "20" + digits.Substring(1)
    elif digits.Length = 12 && digits.StartsWith("20", StringComparison.Ordinal) then
        digits
    else
        digits

let private hasRepeatedDigits (digits: string) =
    digits.Length > 0 && digits |> Seq.forall ((=) digits.[0])

let validatePhone (phone: string) : Result<string, string> =
    match normalizeOptionalText phone with
    | None -> Error "Phone number is required."
    | Some normalizedPhone ->
        let allowedCharacters =
            normalizedPhone
            |> Seq.forall (fun character ->
                Char.IsDigit(character)
                || Char.IsWhiteSpace(character)
                || character = '+'
                || character = '('
                || character = ')'
                || character = '-'
                || character = '.')

        let compactPhone = Regex.Replace(normalizedPhone, @"[\s().-]", "")
        let internationalPrefix =
            compactPhone.StartsWith("+", StringComparison.Ordinal)
            || compactPhone.StartsWith("00", StringComparison.Ordinal)

        let canonicalPhone =
            if compactPhone.StartsWith("00", StringComparison.Ordinal) then
                "+" + compactPhone.Substring(2)
            else
                compactPhone

        let digits = normalizePhone canonicalPhone
        let hasValidPlus =
            canonicalPhone.IndexOf('+') = -1
            || (canonicalPhone.StartsWith("+", StringComparison.Ordinal)
                && canonicalPhone.LastIndexOf('+') = 0)

        let egyptianLocalMobile =
            digits.Length = 11
            && Regex.IsMatch(digits, @"^01[0125][0-9]{8}$")

        let egyptianInternationalMobile =
            digits.Length = 12
            && Regex.IsMatch(digits, @"^201[0125][0-9]{8}$")

        let egyptianLocalLandline =
            digits.Length >= 8
            && digits.Length <= 10
            && digits.StartsWith("0", StringComparison.Ordinal)
            && not (digits.StartsWith("01", StringComparison.Ordinal))

        let validInternationalNumber =
            internationalPrefix
            && digits.Length >= 7
            && digits.Length <= 15
            && (not (digits.StartsWith("201", StringComparison.Ordinal))
                || egyptianInternationalMobile)

        let validNumber =
            egyptianLocalMobile
            || egyptianInternationalMobile
            || egyptianLocalLandline
            || validInternationalNumber

        if not allowedCharacters || not hasValidPlus then
            Error "Phone number contains unsupported characters or an invalid country-code prefix."
        elif not validNumber || hasRepeatedDigits digits then
            Error "Enter a valid Egyptian mobile/landline number or an international number with 7 to 15 digits."
        else
            Ok canonicalPhone

let validateEmail (email: string) : Result<string, string> =
    match normalizeOptionalText email with
    | None -> Ok ""
    | Some normalizedEmail ->
        if normalizedEmail.Length > 254 then
            Error "Email address must be 254 characters or fewer."
        elif normalizedEmail |> Seq.exists Char.IsWhiteSpace then
            Error "Email address cannot contain whitespace."
        else
            try
                let address = MailAddress(normalizedEmail)
                let localPart = address.User
                let domain = address.Host
                let domainLabels = domain.Split('.')

                let validLocalPart =
                    localPart.Length > 0
                    && localPart.Length <= 64
                    && not (localPart.StartsWith(".", StringComparison.Ordinal))
                    && not (localPart.EndsWith(".", StringComparison.Ordinal))
                    && not (localPart.Contains(".."))

                let validDomain =
                    domainLabels.Length >= 2
                    && domainLabels
                       |> Array.forall (fun label ->
                           label.Length > 0
                           && label.Length <= 63
                           && not (label.StartsWith("-", StringComparison.Ordinal))
                           && not (label.EndsWith("-", StringComparison.Ordinal)))
                    && domainLabels.[domainLabels.Length - 1].Length >= 2

                if address.Address.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)
                   && validLocalPart
                   && validDomain
                then
                    Ok address.Address
                else
                    Error "Email address format is invalid."
            with
            | :? FormatException ->
                Error "Email address format is invalid."

let validate (name: string) (phone: string) (email: string) : Result<string * string * string, string> =
    match validateName name with
    | Error error -> Error error
    | Ok validName ->
        match validatePhone phone with
        | Error error -> Error error
        | Ok validPhone ->
            match validateEmail email with
            | Error error -> Error error
            | Ok validEmail -> Ok(validName, validPhone, validEmail)
