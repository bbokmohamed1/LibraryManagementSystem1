
# Library Core API

## Namespace

All core types are defined under:

`Library.Core`

Core operations are defined under:

`Library.Core.Operations`

## Data Types

### BookStatus

```fsharp
type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime
```

### Book

```fsharp
type Book =
    {
        Id: int
        Title: string
        Author: string
        Genre: string
        Status: BookStatus
    }
```

### Library

```fsharp
type Library = Map<int, Book>
```

### LibraryError

```fsharp
type LibraryError =
    | EmptyField of fieldName: string
    | BookNotFound of id: int
    | AlreadyBorrowed of id: int
    | NotBorrowed of id: int
```

## Available Operations

### empty

```fsharp
val empty: Library
```

Creates an empty library collection.

### nextId

```fsharp
val nextId: Library -> int
```

Returns the next available ID based on the maximum existing book ID.

### addBook

```fsharp
val addBook:
    title:string ->
    author:string ->
    genre:string ->
    library:Library ->
    Result<Library * Book, LibraryError>
```

Adds a new book after validating its fields.

Behavior:
- Trims surrounding whitespace.
- Rejects null, empty, or whitespace-only fields.
- Generates the ID internally.
- Sets the initial status to `Available`.
- Allows duplicate book titles.
- Returns a new immutable library and the created book on success.
- Returns `EmptyField` when validation fails.

### sampleLibrary

```fsharp
val sampleLibrary: Library
```

Provides eight sample books, including two borrowed books.

## Usage Example

```fsharp
open Library.Core
open Library.Core.Operations

let library = empty

let result =
    addBook "Clean Code" "Robert C. Martin" "Programming" library

match result with
| Ok (updatedLibrary, book) ->
    printfn "Added book with ID: %d" book.Id
| Error (EmptyField fieldName) ->
    printfn "Required field is empty: %s" fieldName
| Error error ->
    printfn "Operation failed: %A" error
```

## Error Handling

Operations return `Result` values instead of modifying the original library or throwing validation exceptions.

The UI should handle both `Ok` and `Error` cases.

## Integration Notes

- The UI must use `Library.Core.Operations.addBook`.
- The UI must not generate book IDs.
- The UI must keep the latest returned Library value.
- Core does not depend on Windows Forms.
- Library operations use immutable data structures.

## Build and Test

Run from the solution directory:

```powershell
dotnet build LibraryManagement.sln
dotnet test LibraryManagement.sln
```
