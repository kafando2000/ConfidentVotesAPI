# REST API for elections management
## The API is aimed at managing elections, either for small ones or, in a future implementation, for  nationwide election management. 

In this project, the following functionalities have been implemented:
  * Complete database schema and integration with ASP.NET Core EF and PostgreSQL.
  * User Authentication and authorization implementation (Role-Based Access Control And Claim-Based Authorization).
  * Controllers for routing endpoints and CRUD operations for elections, options, voters, and votes.
  * Custom middleware for headers.
  * GlobalValidator middleware for custom exception handling.
  * Swagger UI test using OpenAPI standard.

<!-- ![Swagger UI of the API](assets/swagger.png) -->

## How to install and run ConfidentVoteAPI
 1. Install .NET 10 SDK
 2. Install PostgreSQL and create a login  

    ```bash
    dotnet user-secrets set "ConnectionStrings:PsqlDatabase" "Host=localhost;Port=your_db_port;Database=your_db;Username=yours;Password=your_password;"
    ```
 3. Clone the repo with: <br>
    For HTTPS users: <br>

    ```bash
    git clone https://github.com/kafando2000/ConfidentVotesAPI.git
    ``` 
    <br>
    For SSH users: <br>

    ```bash
    git clone git@github.com:kafando2000/ConfidentVotesAPI.git
    ```
    
     <br>
 4. Run the project: <br>
      If willing to generate an api client when running: <br>

      ```bash 
      dotnet watch run --generateapiclient true 
      ```
       <br>
      if not :

      ```bash 
      dotnet watch run
      ```
      <br>
       can use ConfidentVotesAPI.http file (located at the root of the project folder) to test 

## Next Step
 1. Implement a clean client (User Interface) for Election creation and Management.
 2. Enhance Users Anonymity during voting by using HMAC Hashing for their special ID.
 3. Deploy the client on Azure.
