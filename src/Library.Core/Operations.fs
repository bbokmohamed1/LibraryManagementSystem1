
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

    // ------------- A2 ---------------

    /// Returns all books sorted by title.
    let allBooks (library: Library) : Book list =
        library
        |> Map.values
        |> Seq.toList
        |> List.sortBy (fun book -> book.Title)

    /// Checks whether a book title matches the search query.
    let private matchesTitle (query: string) (book: Book) : bool =
        String.IsNullOrEmpty query ||
        book.Title.Contains(
            query,
            StringComparison.OrdinalIgnoreCase
        )

    /// Searches books by title.
    /// Search is trimmed, case-insensitive and supports partial matches.
    /// An empty query returns all books.
    let searchByTitle (query: string) (library: Library) : Book list =
        let normalizedQuery =
            if isNull query then ""
            else query.Trim()

        allBooks library
        |> List.filter (matchesTitle normalizedQuery)

    /// Returns only available books.
    let availableBooks (library: Library) : Book list =
        allBooks library
        |> List.filter (fun book ->
            match book.Status with
            | Available -> true
            | Borrowed _ -> false
        )

    /// Returns only borrowed books.
    let borrowedBooks (library: Library) : Book list =
        allBooks library
        |> List.filter (fun book ->
            match book.Status with
            | Borrowed _ -> true
            | Available -> false
        )

    /// Returns a text label for the book status.
    let statusLabel (book: Book) : string =
        match book.Status with
        | Available -> "Available"
        | Borrowed borrowDate ->
            sprintf "Borrowed on %s" (borrowDate.ToString("yyyy-MM-dd"))

    /// Returns total, available and borrowed books counts in a single pass.
    let libraryStats (library: Library) : int * int * int =
        library
        |> Map.fold (fun (total, available, borrowed) _ book ->
            match book.Status with
            | Available ->
                (total + 1, available + 1, borrowed)
            | Borrowed _ ->
                (total + 1, available, borrowed + 1)
        ) (0, 0, 0)




           // ------------- A3 ---------------
    
    /// Borrows an available book and stores the borrow date inside the Borrowed case.
    /// Errors: BookNotFound if the id does not exist, AlreadyBorrowed if it is already borrowed.
    /// On any Error the original library is untouched (nothing is modified in place).
    let borrowBook (id: int) (date: DateTime) (library: Library)
        : Result<Library, LibraryError> =

        match Map.tryFind id library with
        | None ->
            Error (BookNotFound id)
        | Some book ->
            match book.Status with
            | Borrowed _ ->
                Error (AlreadyBorrowed id)
            | Available ->
                let updatedBook = { book with Status = Borrowed date }
                Ok (Map.add id updatedBook library)

    /// Returns a borrowed book; the borrow date is discarded (status becomes Available).
    /// Errors: BookNotFound if the id does not exist, NotBorrowed if the book is already available.
    let returnBook (id: int) (library: Library)
        : Result<Library, LibraryError> =

        match Map.tryFind id library with
        | None ->
            Error (BookNotFound id)
        | Some book ->
            match book.Status with
            | Available ->
                Error (NotBorrowed id)
            | Borrowed _ ->
                let updatedBook = { book with Status = Available }
                Ok (Map.add id updatedBook library)
