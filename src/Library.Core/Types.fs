
namespace Library.Core

open System

/// Represents the current borrowing state of a book.
type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime

/// Represents a book in the library.
type Book =
    {
        Id: int
        Title: string
        Author: string
        Genre: string
        Status: BookStatus
    }

/// Represents the library collection, indexed by book ID.
type Library = Map<int, Book>

/// Represents errors that can occur during library operations.
type LibraryError =
    | EmptyField of fieldName: string
    | BookNotFound of id: int
    | AlreadyBorrowed of id: int
    | NotBorrowed of id: int
