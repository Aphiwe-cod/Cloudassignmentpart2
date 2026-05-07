# Code Attributions

This document lists the sources and attributions for code snippets and concepts used in the EventEaseApp project.

## 1. Azure Blob Storage Integration
- **Source:** Microsoft Learn Documentation
- **URL:** https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
- **Description:** The `BlobService.cs` implementation for uploading images to Azure Blob Storage was adapted from the official Microsoft quickstart guide for Azure Blob Storage with .NET.

## 2. ASP.NET Core MVC File Uploads
- **Source:** Microsoft Learn Documentation
- **URL:** https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
- **Description:** The approach to handling `IFormFile` in the `VenuesController` and `EventsController` for image uploads was based on the official ASP.NET Core documentation for file uploads.

## 3. Entity Framework Core Relationships and Queries
- **Source:** Microsoft Learn Documentation
- **URL:** https://learn.microsoft.com/en-us/ef/core/querying/related-data/
- **Description:** The use of `.Include()` in the `BookingsController` to eagerly load related `Event` and `Venue` data was guided by the EF Core documentation on loading related data.

## 4. Sorting, Filtering, and Paging in ASP.NET Core MVC
- **Source:** Microsoft Learn Documentation (Contoso University Tutorial)
- **URL:** https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/sort-filter-page
- **Description:** The implementation of search, date filtering, and column sorting in the `BookingsController` `Index` action and corresponding view was heavily inspired by the Contoso University tutorial series.

## 5. Bootstrap 5 Styling
- **Source:** Bootstrap Documentation
- **URL:** https://getbootstrap.com/docs/5.0/getting-started/introduction/
- **Description:** The UI styling, including the dashboard cards, navigation bar, and alert messages, utilizes Bootstrap 5 classes as per the official documentation.
