module Models                       

type Contact =
    { Id: int
      Name: string
      Phone: string
      Email: string }

type ContactBook = Map<int, Contact>

let emptyBook : ContactBook = Map.empty

let nextId (book: ContactBook) : int =
    match book |> Map.toList with
    | [] -> 1
    | items -> (items |> List.map fst |> List.max) + 1