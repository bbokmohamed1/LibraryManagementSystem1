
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
