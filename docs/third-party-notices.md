# Third-party dependency notices

The following direct dependencies are declared in project manifests. Their package licenses and transitive dependency notices must be rechecked from the package metadata during restore before redistribution; this file is an inventory, not a legal opinion.

## .NET / NuGet
- Microsoft.AspNetCore.Authentication.JwtBearer 10.0.0
- Microsoft.EntityFrameworkCore.SqlServer 10.0.0
- Microsoft.EntityFrameworkCore.Design 10.0.0
- Microsoft.EntityFrameworkCore.InMemory 10.0.0 (test only)
- Microsoft.NET.Test.Sdk 17.14.1
- xUnit 2.9.3 and xunit.runner.visualstudio 3.1.5
- Moq 4.20.72
- Selenium.WebDriver and Selenium.Support 4.27.0

## npm
- React / React DOM 18.3.1
- React Router DOM 6.28.1
- Axios 1.7.9
- Vite 5.4.11 and @vitejs/plugin-react 4.3.4
- Jest / babel-jest / jest-environment-jsdom 29.7.0
- Babel 7.26.x / 7.25.9
- Testing Library React 16.1.0, user-event 14.5.2, jest-dom 6.6.3

No third-party binaries are bundled in this source ZIP. `npm install` and `dotnet restore` obtain packages from their configured registries. Run the relevant package audit/advisory checks on the target environment and preserve the output before release.
