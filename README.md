# dotnet_restAPI

- .net C# ASP.NET Core REST API project that reads data from a CSV file, and gives an endpoint to return the data in JSON format.
- It uses the CsvHelper library to parse the CSV file and returns a list of Person objects in JSON format.
- The endpoint supports a parameter to limit the number of results returned.
- If no limit is specified, all results are returned. If a limit is specified, only the specified number of results are returned.
- The application handles errors in the API and returns status codes and error messages in case of invalid requests or unexpected errors.
- The project is made with modular design approach for making it easier to maintain and extend it for future use.

## Tech stack
- C# 
- .NET 10.0 
- ASP.NET Core Web API 
- CsvHelper 34, for parsing CSV files

## Structure
The project is structured in a modular way, with separate folders for Controllers, Models, Repositories, Services, and Data. The main folder structure is:

- **Controllers**: Contains the API controllers.
- **Models**: Contains the data models.
- **Repositories**: Contains the repository classes that handle data access, such as the CsvPersonRepository.
- **Services**: Contains the service classes that handle business logic, such as the PersonService.
- **Data**: Contains the CSV file with the data to be returned by the API.
- **Errors**: Contains the error handling.


## Build and Run
 **Clone it and install dependencies**

   ```bash
   git clone https://github.com/Rosalij/dotnet_restAPI.git
   cd dotnet_restAPI
   dotnet restore
   dotnet build
   dotnet run
   ```

   The API will be available at `http://localhost:5272/api/person`. You can test the endpoint and its error handling using for example Curl:
   ```bash
   curl.exe -i http://localhost:5272/api/person
   curl.exe -i http://localhost:5272/api/person?limit=5
   curl.exe -i http://localhost:5272/api/person?limit=-10
   curl.exe -i http://localhost:5272/api/person?limit=abc
   ```


## CSV file
An example CSV file is located in the `data` folder.
The CSV file is expected tot have a header row  with the following columns: `id`, `name`, `age`, and `email`. 
The data in the CSV file should be separated by semicolons (`;`).
Example structure:	

```
id;name;age;email
1;Alice;28;alice@example.com
2;Bea;12;bea@example.com
3;Ceasar;56;ceasar@example.com
4;David;3;david@example.com
5;Erik;67;erik@example.com
6;Fredrik;27;fredrik@example.com
7;Gustav;32;gustav@example.com
8;Henrik;43;henrik@example.com
9;Ivar;55;ivar@example.com
10;Johan;68;johan@example.com
11;Karl;72;karl@example.com
12;Lennart;89;lennart@example.com
13;Martin;26;martin@example.com
14;Niklas;17;niklas@example.com
15;Olov;40;olov@example.com
  ```

## API Endpoints
### Person

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/person?limit={number}` | Retrieve a limited number of persons | 
|
If no limit is specified ( as in `/api/person`), all persons are returned. 

## Error Handling
| Error Code | Description | 
|------------|-------------|
| 400 | Bad Request - Invalid limit parameter |
| 204 | No Content - The requested source does not contain any data |
| 500 | Internal Server Error - An unexpected error occurred |
| 

## Example of future Improvements
- Move the data filepath to a config file, so it can be changed without editing the code, making the project less hardcoded.
- Add more endpoints for creating, updating, and deleting persons.
- Add authentication and authorization to the API.
- Add testing of the API endpoints and services.