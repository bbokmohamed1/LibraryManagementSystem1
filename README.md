
# Library Management System

Library Management System using F# and Windows Forms.

## Data Model and Design Decisions

### Book Record

The `Book` record represents a book and contains:

- `Id`: A unique integer identifier.
- `Title`: The book title.
- `Author`: The author's name.
- `Genre`: The book category.
- `Status`: The current borrowing state.

### Book Status

The `BookStatus` discriminated union has two cases:

- `Available`: The book is available.
- `Borrowed of DateTime`: The book is borrowed, and its borrowing date is stored.

This ensures that a borrowed book always carries its borrowing date.

### Library Collection

The `Library` type is defined as `Map<int, Book>`.

The Map uses each book's ID as its key, providing a structured way to store and retrieve books by ID.

### Error Handling

The `LibraryError` discriminated union represents possible operation errors:

- `EmptyField`: A required field is empty.
- `BookNotFound`: The requested book does not exist.
- `AlreadyBorrowed`: The book is already borrowed.
- `NotBorrowed`: The book is not currently borrowed.

### Design Principles

- F# records are used to represent structured book data.
- Discriminated unions represent book states and operation errors.
- Immutable Maps are used to manage the library collection.
- `Result` is used to represent successful operations or errors without relying on exceptions.

## Core API Documentation

For the Core namespace, available operations, function signatures,
usage examples, and UI integration instructions, see [CORE_API.md](CORE_API.md).