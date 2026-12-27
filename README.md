# ASP.NET MVC Authentication
Simple login with dashboard. (No database, JWT-based).

### Bonus:
- This project also demonstrates form-based submission of data.
- Includes CSRF-Token

### Prerequisites:
- .NET Framework

### Setup:
1. After cloning the project, create a file named `appsettings.Development.json` that contains:
    ```json
    {
        "Logging": {
            "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
            }
        },
        "DefaultCredential": {
            "FirstName": "[YOUR-SAMPLE-FIRSTNAME]",
            "LastName": "[YOUR-SAMPLE-LASTNAME]",
            "Username": "[YOUR-SAMPLE-USERNAME]",
            "Email": "[YOUR-SAMPLE-EMAIL]",
            "Password": "[YOUR-SAMPLE-PASSWORD]"
        }
    }
    ```
2. Run your project via `dotnet watch run` if you want live changes with your codes or simply just `dotnet run` for fast and simple development. 
3. Enjoy!