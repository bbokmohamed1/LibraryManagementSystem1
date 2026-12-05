
module Tests

open System
open Xunit
open Library.Core
open Library.Core.Operations

[<Fact>]
let ``Empty library contains no books`` () =
    Assert.Empty(empty)

[<Fact>]
let ``Add book creates a book with correct values`` () =
    let result = addBook "Clean Code" "Robert Martin" "Programming" empty

    match result with
    | Ok (updatedLibrary, book) ->
        Assert.Equal(1, book.Id)
        Assert.Equal("Clean Code", book.Title)
        Assert.Equal("Robert Martin", book.Author)
        Assert.Equal("Programming", book.Genre)
        Assert.Equal(Available, book.Status)
        Assert.Single(updatedLibrary) |> ignore
    | Error _ ->
        Assert.Fail("Book should have been added successfully")

[<Theory>]
[<InlineData("", "Author", "Genre", "Title")>]
[<InlineData("Title", "", "Genre", "Author")>]
[<InlineData("Title", "Author", "", "Genre")>]
[<InlineData("   ", "Author", "Genre", "Title")>]
let ``Add book rejects empty fields`` title author genre expectedField =
    let result = addBook title author genre empty

    match result with
    | Error (EmptyField fieldName) ->
        Assert.Equal(expectedField, fieldName)
    | _ ->
        Assert.Fail("Expected an EmptyField error")

[<Fact>]
let ``Add book trims surrounding spaces`` () =
    let result = addBook "  Clean Code  " " Robert Martin " " Programming " empty

    match result with
    | Ok (_, book) ->
        Assert.Equal("Clean Code", book.Title)
        Assert.Equal("Robert Martin", book.Author)
        Assert.Equal("Programming", book.Genre)
    | Error _ ->
        Assert.Fail("Expected successful book creation")

[<Fact>]
let ``Adding a book does not modify the original library`` () =
    let originalLibrary = empty
    let result = addBook "Clean Code" "Robert Martin" "Programming" originalLibrary

    Assert.Empty(originalLibrary)

    match result with
    | Ok (updatedLibrary, _) ->
        Assert.Single(updatedLibrary) |> ignore
    | Error _ ->
        Assert.Fail("Expected successful book creation")

[<Fact>]
let ``New books receive unique sequential IDs`` () =
    let firstResult = addBook "Book One" "Author One" "Genre" empty

    match firstResult with
    | Ok (firstLibrary, firstBook) ->
        let secondResult = addBook "Book Two" "Author Two" "Genre" firstLibrary

        match secondResult with
        | Ok (_, secondBook) ->
            Assert.Equal(1, firstBook.Id)
            Assert.Equal(2, secondBook.Id)
        | Error _ ->
            Assert.Fail("Second book should have been added")
    | Error _ ->
        Assert.Fail("First book should have been added")

[<Fact>]
let ``Sample library contains eight books and two borrowed books`` () =
    Assert.Equal(8, sampleLibrary.Count)

    let borrowedCount =
        sampleLibrary
        |> Map.toSeq
        |> Seq.map snd
        |> Seq.filter (fun book ->
            match book.Status with
            | Borrowed _ -> true
            | Available -> false)
        |> Seq.length

    Assert.Equal(2, borrowedCount)

[<Theory>]
[<InlineData(0)>]
[<InlineData(1)>]
[<InlineData(2)>]
let ``Add book rejects null fields`` fieldIndex =
    let title = if fieldIndex = 0 then null else "Title"
    let author = if fieldIndex = 1 then null else "Author"
    let genre = if fieldIndex = 2 then null else "Genre"

    let expectedField =
        match fieldIndex with
        | 0 -> "Title"
        | 1 -> "Author"
        | _ -> "Genre"

    match addBook title author genre empty with
    | Error (EmptyField fieldName) ->
        Assert.Equal(expectedField, fieldName)
    | _ ->
        Assert.Fail("Expected an EmptyField error")

[<Fact>]
let ``Add book to sample library creates ID nine`` () =
    match addBook "New Book" "New Author" "Programming" sampleLibrary with
    | Ok (updatedLibrary, book) ->
        Assert.Equal(9, book.Id)
        Assert.Equal(9, updatedLibrary.Count)
        Assert.Equal(8, sampleLibrary.Count)
    | Error _ ->
        Assert.Fail("Expected successful book creation")

[<Fact>]
let ``Duplicate book titles are allowed`` () =
    match addBook "Clean Code" "Another Author" "Programming" sampleLibrary with
    | Ok (updatedLibrary, book) ->
        Assert.Equal(9, book.Id)
        Assert.Equal(9, updatedLibrary.Count)

        let matchingTitles =
            updatedLibrary
            |> Map.toSeq
            |> Seq.map snd
            |> Seq.filter (fun existingBook -> existingBook.Title = "Clean Code")
            |> Seq.length

        Assert.Equal(2, matchingTitles)
    | Error _ ->
        Assert.Fail("Duplicate titles should be allowed")

// ------------ A2 ------------

[<Fact>]
let ``All books returns books sorted by title`` () =
    let books = allBooks sampleLibrary

    let titles = books |> List.map (fun book -> book.Title)

    Assert.Equal(
        ["Artificial Intelligence";
         "Clean Code";
         "Database System Concepts";
         "Design Patterns";
         "Introduction to Algorithms";
         "Python Crash Course";
         "The C Programming Language";
         "The Pragmatic Programmer"],
        titles
    )

[<Fact>]
let ``Search by title finds exact title`` () =
    let result = searchByTitle "Clean Code" sampleLibrary

    Assert.Single(result) |> ignore
    Assert.Equal("Clean Code", result.Head.Title)

[<Fact>]
let ``Search by title supports partial matches`` () =
    let result = searchByTitle "Code" sampleLibrary

    Assert.Single(result) |> ignore
    Assert.Equal("Clean Code", result.Head.Title)

[<Fact>]
let ``Search by title is case insensitive`` () =
    let result = searchByTitle "clean code" sampleLibrary

    Assert.Single(result) |> ignore
    Assert.Equal("Clean Code", result.Head.Title)

[<Fact>]
let ``Search by title trims surrounding spaces`` () =
    let result = searchByTitle "  Clean Code  " sampleLibrary

    Assert.Single(result) |> ignore
    Assert.Equal("Clean Code", result.Head.Title)

[<Fact>]
let ``Search by title returns empty list when no match exists`` () =
    let result = searchByTitle "Unknown Book" sampleLibrary

    Assert.Empty(result)

[<Fact>]
let ``Empty search returns all books`` () =
    let result = searchByTitle "" sampleLibrary

    Assert.Equal(sampleLibrary.Count, result.Length)

[<Fact>]
let ``Null search returns all books`` () =
    let result = searchByTitle null sampleLibrary

    Assert.Equal(sampleLibrary.Count, result.Length)

[<Fact>]
let ``Search supports special characters`` () =
    let library =
        match addBook "C++ Primer" "Stanley Lippman" "Programming" empty with
        | Ok (updatedLibrary, _) -> updatedLibrary
        | Error _ -> failwith "Book should have been added"

    let result = searchByTitle "C++" library

    Assert.Single(result) |> ignore
    Assert.Equal("C++ Primer", result.Head.Title)

[<Fact>]
let ``Available books returns only available books`` () =
    let result = availableBooks sampleLibrary

    Assert.Equal(6, result.Length)

    Assert.All(result, fun book ->
        Assert.Equal(Available, book.Status)
    )

[<Fact>]
let ``Borrowed books returns only borrowed books`` () =
    let result = borrowedBooks sampleLibrary

    Assert.Equal(2, result.Length)

    Assert.All(result, fun book ->
        match book.Status with
        | Borrowed _ -> ()
        | Available -> Assert.Fail("Expected borrowed book")
    )

[<Fact>]
let ``Status label returns Available`` () =
    let book = Map.find 1 sampleLibrary

    Assert.Equal("Available", statusLabel book)

[<Fact>]
let ``Status label returns Borrowed with date`` () =
    let book = Map.find 3 sampleLibrary

    Assert.Equal("Borrowed on 2026-11-20", statusLabel book)

[<Fact>]
let ``Available and borrowed lists update when book status changes`` () =
    let book = Map.find 1 sampleLibrary

    let borrowedLibrary =
        Map.add 1 { book with Status = Borrowed(DateTime(2026, 12, 1)) } sampleLibrary

    Assert.Equal(5, availableBooks borrowedLibrary |> List.length)
    Assert.Equal(3, borrowedBooks borrowedLibrary |> List.length)

    let borrowedBook = Map.find 1 borrowedLibrary

    let returnedLibrary =
        Map.add 1 { borrowedBook with Status = Available } borrowedLibrary

    Assert.Equal(6, availableBooks returnedLibrary |> List.length)
    Assert.Equal(2, borrowedBooks returnedLibrary |> List.length)

[<Fact>]
let ``Library stats returns correct counts`` () =
    let total, available, borrowed = libraryStats sampleLibrary

    Assert.Equal(8, total)
    Assert.Equal(6, available)
    Assert.Equal(2, borrowed)

[<Fact>]
let ``Library stats works with empty library`` () =
    let total, available, borrowed = libraryStats empty

    Assert.Equal(0, total)
    Assert.Equal(0, available)
    Assert.Equal(0, borrowed)

[<Fact>]
let ``Queries do not modify the original library`` () =
    let originalCount = sampleLibrary.Count

    allBooks sampleLibrary |> ignore
    searchByTitle "Code" sampleLibrary |> ignore
    availableBooks sampleLibrary |> ignore
    borrowedBooks sampleLibrary |> ignore
    libraryStats sampleLibrary |> ignore

    Assert.Equal(originalCount, sampleLibrary.Count)
