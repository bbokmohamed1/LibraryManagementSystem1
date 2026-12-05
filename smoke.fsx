// smoke.fsx - console demo of the whole Library.Core (no UI needed)
// ضعه في الـ root بتاع الريبو (جنب LibraryManagement.sln) وشغله بـ:  dotnet fsi smoke.fsx

#load "src/Library.Core/Types.fs"
#load "src/Library.Core/Operations.fs"

open System
open Library.Core
open Library.Core.Operations

let printBooks (title: string) (books: Book list) =
    printfn "\n== %s (%d) ==" title books.Length
    for b in books do
        printfn "  #%d %-30s %-22s %s" b.Id b.Title b.Author (statusLabel b)

let describeError error =
    match error with
    | EmptyField name -> sprintf "Field '%s' is empty" name
    | BookNotFound id -> sprintf "Book %d not found" id
    | AlreadyBorrowed id -> sprintf "Book %d is already borrowed" id
    | NotBorrowed id -> sprintf "Book %d is not borrowed" id

/// Runs an operation (Library -> Result<Library,_>); on Error prints the message and keeps the old library.
let apply (label: string) (operation: Library -> Result<Library, LibraryError>) (library: Library) =
    match operation library with
    | Ok updated ->
        printfn "[OK]    %s" label
        updated
    | Error error ->
        printfn "[ERROR] %s -> %s" label (describeError error)
        library

let lib0 = sampleLibrary
printBooks "All books" (allBooks lib0)

// Add
let lib1 =
    match addBook "Real World Haskell" "Bryan O'Sullivan" "Programming" lib0 with
    | Ok (updated, book) ->
        printfn "[OK]    Added '%s' with Id %d" book.Title book.Id
        updated
    | Error error -> printfn "[ERROR] %s" (describeError error); lib0

// Search
printBooks "Search 'code'" (searchByTitle "code" lib1)

// Borrow / return scenarios
let lib2 = lib1 |> apply "Borrow #1" (borrowBook 1 DateTime.Today)
let lib3 = lib2 |> apply "Borrow #1 again (must fail)" (borrowBook 1 DateTime.Today)
let lib4 = lib3 |> apply "Borrow #999 (must fail)" (borrowBook 999 DateTime.Today)
let lib5 = lib4 |> apply "Return #1" (returnBook 1)
let lib6 = lib5 |> apply "Return #1 again (must fail)" (returnBook 1)
let lib7 = lib6 |> apply "Borrow #1 once more" (borrowBook 1 DateTime.Today)

printBooks "Available" (availableBooks lib7)
printBooks "Borrowed" (borrowedBooks lib7)

let total, available, borrowed = libraryStats lib7
printfn "\nStats: total=%d available=%d borrowed=%d" total available borrowed

// Immutability proof: the original sample library never changed
printfn "Original sample library still has %d borrowed books" (borrowedBooks sampleLibrary).Length
