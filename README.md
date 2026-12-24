# Task Manager

A small Blazor Server app for practicing CI/CD with GitHub Actions and AWS EC2.
Tasks live in memory and are cleared when the page is refreshed.

## Run locally

    dotnet run --project src/TaskManager.Web

## Run the tests

    dotnet test

## Deployment

Every merge to `main` is tested, packaged, and deployed to an EC2 server over SSH.
The server files are in the `server` folder.
