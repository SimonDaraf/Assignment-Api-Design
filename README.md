# Holomovies - REST API

# Links 
- [Production url](https://cscloud6-189.lnu.se/holomovies/api/v1/)
- [Dccumentation url](https://cscloud6-189.lnu.se/holomovies/api/v1/docs/)

## Description
The holomovies api allows users to browse movies, actors and movie ratings. Authenticated users can also create, update and delete movies.
The api also provides useful links with supported responses that can be used to further traverse to endpoints of interest.

## Technologies Used
* [ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-8.0&tabs=visual-studio)
* [SQLite](https://www.sqlite.org/)
* [Postman](https://learning.postman.com/docs/collections/running-collections/building-workflows/#home)
* [Swagger](https://swagger.io/)

## Installation Instructions
Note before running anything here locally. The seed file included will execute if no database file is found. Depending on the computer this can take upwards of 30 minutes to complete. I would recommend running any tests on the api in production and not locally.

   - **Steps:**
     - **1:** Clone the Repository
     - **2:** Launch the project using VisualStudio (.sln).
     - **3:** Add ***JWT::SECRET="{YOUR SECRET HERE}"*** to any form of environment by following [this documentation](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-9.0&tabs=windows). Would recommend "Secret Manager" for development.

   - **Testing with Postman:**
     - **1:** Import the environment file located in /Postman. Do this by navigating to *Environments* and clicking the three dots, and then import. If testing localy change the "base_url" to your url.
     - **2:** To import the collection click on the "Import" button in the top-left corner. Select "Upload Files" and select the collection file located in /Postman.
     - **3:** Select the imported environment in the collection. There should be a dropdown in the top-right.
     - **4:** Run the collection.

     - **Testing with Newman**
      - **1:** Install newman using `npm install -g newman`
      - **2:** Download the collection and environment files from /Postman (The base_url here should be the production url. Needs to be changed if running locally).
      - **3:** Run the collection using `newman run my-collection.json -e my-environment.json`