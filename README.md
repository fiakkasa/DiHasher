# DiHasher

Simple example of an injectable Hashing Service!

## Spinning up the service

- Set your preferences
  ```json
  {
    "HasherConfig": {
      "SecretKey": "secret_key"
    },
    "Logging": {
      "LogLevel": {
        "Default": "Information",
        "Microsoft.AspNetCore": "Warning"
      }
    },
    "AllowedHosts": "*"
  }
  ```
- Run the project: `dotnet run --project ./DiHasher/DiHasher.csproj --urls http://localhost:5008`

## Try it out!

- Example: http://localhost:5008/some_value_to_be_hashed
