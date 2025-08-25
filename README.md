# ZymrDashboardMvc (.NET 8 MVC, no SQL)

A clean, professional dashboard built with ASP.NET Core MVC (.NET 8), Bootstrap 5, and Chart.js.
It fetches users from the mock API and renders KPIs and charts. No database/connection string required.

API: https://6874ce63dd06792b9c954fc7.mockapi.io/api/v1/users

## Run (Visual Studio 2022)
1. Open `ZymrDashboardMvc.sln`.
2. Set `ZymrDashboardMvc` as Startup project.
3. Press F5. Default route is `/Dashboard/Index`.

## Structure
- Controllers
  - `DashboardController` (home dashboard)
  - `UsersController` (list with search/sort/pagination)
- Services
  - `IUserService`, `UserService` (HttpClient -> Mock API)
- Views
  - Shared layout, Dashboard/Index, Users/Index
- wwwroot
  - `css/site.css` (light gray UI)
  - `js/dashboard.js` (Chart.js setup)

## Notes
- No SQL Server; everything is fetched from the API.
- If charts show empty, check network access to the API and CORS.
