# Post-exam comparison

This branch was prepared after the user reported submitting the exam. It must not be presented as the original submission.

## Changes relative to main

- Integrated Cortex.Mediator for DispenseStartedEvent handling inside the existing database transaction.
- Aligned the MySQL EF Core dependencies with the instructor's Learning Center project.
- Added physical naming conventions and retained explicit mapping of the owned calibration interval.
- Added XML documentation and OpenAPI response metadata.
- Added localized invalid-request and unexpected-error responses.
- Kept the existing GET, POST, five seed records, audit attributes, ACL, Result, aggregates and assemblers.

## Manual verification

1. Restore NuGet packages and run dotnet build.
2. Configure an empty Repsol MySQL database and start the application.
3. GET stations: confirm five initial rows, dynamic availability and no audit attributes.
4. POST using a free, operational station: expect 201 and the rounded total.
5. GET again: confirm ActiveDispenseId is populated. Repeating a POST for that occupied station should return 400.
6. Send zero volume, invalid price, a future timestamp or an invalid status: expect 400.
7. Send invalid data with Accept-Language: es-PE and en-US: confirm localized messages.

## Limits

No .NET SDK or MySQL instance was available to execute this revision. Package compatibility, schema creation, and HTTP responses remain unverified. The event handler ignores repeated delivery of the same dispense GUID; the HTTP request itself does not include an idempotency key, so independent retries are not deduplicated by request identity. The enum values are an interpretation because the supplied pages do not enumerate them. Pages 1 and 6 were not supplied. The original Shared is retained as reference; the API uses an adapted implementation.
