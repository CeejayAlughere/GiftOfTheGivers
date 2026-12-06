# Gift of the Givers

I built this ASP.NET Core MVC web app as a software development coursework project. Donors can record a sample donation and download a PDF certificate. Employees can manage volunteer sign-ups and choose which organisation updates appear on the public site.

## Screenshots

**Volunteer management**  
Employees can review each volunteer’s skills and availability, then edit or delete their registration.

![Employee dashboard with five volunteer sign-ups and edit and delete actions](docs/screenshots/employee-volunteer-dashboard.png)

**Publishing an update**  
The employee dashboard shows the sample announcement as published. The same article appears on the donor’s News & Updates page with its category, publication date and a Read More link.

| Employee news dashboard | News listing for a signed-in donor |
| --- | --- |
| [![Employee dashboard showing the published announcement and an Unpublish action](docs/screenshots/employee-news-dashboard.png)](docs/screenshots/employee-news-dashboard.png) | [![News and Updates listing with the published announcement and Read More link](docs/screenshots/news-and-updates.png)](docs/screenshots/news-and-updates.png) |

## A walkthrough of the app

- **Volunteer registration.** A visitor signs up with their skills and availability. The registration appears on the employee dashboard, where staff can edit or delete it. [Employee dashboard view](GiftOfTheGivers/Views/Employee/Index.cshtml)
- **Organisation updates.** An employee can save an article as a draft, review it, then publish it. Visitors can browse published updates and open an article without signing in. [Public updates controller](GiftOfTheGivers/Controllers/UpdatesController.cs)
- **Donations and certificates.** A signed-in donor can view their donation history and download a certificate for a specific donation. Both lookups use the signed-in donor’s account ID. The donation form is a coursework simulation. Use fictional details when trying it. [Donation controller](GiftOfTheGivers/Controllers/DonationController.cs)

## Run locally

Install the .NET 10 SDK and the EF Core 10 command-line tool. If you need the EF tool, run `dotnet tool install --global dotnet-ef --version "10.*"`.

```sh
git clone https://github.com/CeejayAlughere/GiftOfTheGivers.git
cd GiftOfTheGivers/GiftOfTheGivers
dotnet ef database update
dotnet run --launch-profile http
```

The migration command creates the local SQLite database and its tables. Once the app is running, open [localhost:5183](http://localhost:5183). To try the public flow, choose **Volunteer** and submit a sample registration.

## Testing

Run the automated test from the repository root, alongside `GiftOfTheGivers.slnx`.

```sh
dotnet test GiftOfTheGivers.slnx --configuration Release
```

The xUnit test generates a certificate with QuestPDF and checks that the output starts with the PDF header. I also tested two workflows in the browser. I edited a volunteer, refreshed the dashboard to confirm the change, and deleted the entry. For publishing, I checked the news page in a private window while an article was a draft, then published it and opened it as a visitor. [Certificate test](GiftOfTheGivers.Tests/TaxCertificateServiceTests.cs)

## Project structure

| Path | Purpose |
| --- | --- |
| [GiftOfTheGivers](GiftOfTheGivers/) | C# MVC application with Razor views and ASP.NET Core Identity for donor and employee access |
| [Migrations](GiftOfTheGivers/Migrations/) | Entity Framework Core migrations for SQLite |
| [GiftOfTheGivers.Tests](GiftOfTheGivers.Tests/) | xUnit test project |
| [azure-pipelines.yml](azure-pipelines.yml) | Azure DevOps pipeline definition for restore, build, tests, publishing, and deployment to Azure App Service |
