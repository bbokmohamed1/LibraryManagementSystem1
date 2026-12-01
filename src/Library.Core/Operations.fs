
namespace Library.Core

open System

module Operations =

    /// Creates an empty library.
    let empty : Library = Map.empty

    /// Returns the next available book ID.
    let nextId (library: Library) : int =
        library
        |> Map.toSeq
        |> Seq.map fst
        |> Seq.fold max 0
        |> (+) 1

    let private validateField (fieldName: string) (value: string) =
        let normalized = if isNull value then "" else value.Trim()

        if String.IsNullOrWhiteSpace normalized then
            Error (EmptyField fieldName)
        else
            Ok normalized

    /// Adds a new book after validating its fields.
    let addBook (title: string) (author: string) (genre: string) (library: Library)
        : Result<Library * Book, LibraryError> =

        match validateField "Title" title with
        | Error error -> Error error
        | Ok validTitle ->
            match validateField "Author" author with
            | Error error -> Error error
            | Ok validAuthor ->
                match validateField "Genre" genre with
                | Error error -> Error error
                | Ok validGenre ->
                    let book =
                        {
                            Id = nextId library
                            Title = validTitle
                            Author = validAuthor
                            Genre = validGenre
                            Status = Available
                        }

                    let updatedLibrary = Map.add book.Id book library
                    Ok (updatedLibrary, book)

    /// Provides sample books for testing and demonstration.
    let sampleLibrary : Library =
        [
            {
                Id = 1
                Title = "Clean Code"
                Author = "Robert C. Martin"
                Genre = "Software Engineering"
                Status = Available
            }
            {
                Id = 2
                Title = "The Pragmatic Programmer"
                Author = "Andrew Hunt"
                Genre = "Software Engineering"
                Status = Available
            }
            {
                Id = 3
                Title = "Introduction to Algorithms"
                Author = "Thomas H. Cormen"
                Genre = "Computer Science"
                Status = Borrowed(DateTime(2026, 11, 20))
            }
            {
                Id = 4
                Title = "Artificial Intelligence"
                Author = "Stuart Russell"
                Genre = "Artificial Intelligence"
                Status = Available
            }
            {
                Id = 5
                Title = "Design Patterns"
                Author = "Erich Gamma"
                Genre = "Software Engineering"
                Status = Available
            }
            {
                Id = 6
                Title = "The C Programming Language"
                Author = "Brian Kernighan"
                Genre = "Programming"
                Status = Borrowed(DateTime(2026, 11, 25))
            }
            {
                Id = 7
                Title = "Python Crash Course"
                Author = "Eric Matthes"
                Genre = "Programming"
                Status = Available
            }
            {
                Id = 8
                Title = "Database System Concepts"
                Author = "Abraham Silberschatz"
                Genre = "Databases"
                Status = Available
            }
        ]
        |> List.map (fun book -> book.Id, book)
        |> Map.ofList
