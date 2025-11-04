1. Project Description

This is a .NET MAUI Blazor app that fetches data from a public API, saves the data into a local SQLite database, and then displays it in the UI. The purpose of this project is to show the full data flow: API → SQLite → UI.

2. API Used

JSONPlaceholder Posts API
https://jsonplaceholder.typicode.com/posts

.This API returns sample post data in JSON format.

3. How the App Works

.User clicks the Fetch & Save Data button

.The app calls the API and gets a list of posts

.The posts are saved into SQLite

.The app reads the posts back from the database

.The posts are displayed on the screen

4. Main Concepts Used

.HttpClient for API request

.JSON deserialization into C# model

.SQLite database

.Repository Pattern

.Dependency Injection in MauiProgram.cs

.Blazor UI page to show the data


5. Important Files
Folder	File
Models	Post.cs
Services	ApiService.cs / IApiService.cs
Data	SqlitePostRepository.cs / IPostRepository.cs
Pages	Posts.razor


6. Usage

.Run the app

.Go to the Posts page

.Click Fetch & Save Data

.The posts will load from the local SQLite database