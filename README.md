# Azure File Mailing Client

A robust, background-service application designed to synchronize local files with Azure Blob Storage. It provides a seamless way to "mail" files by uploading them to a central container with metadata-based routing, which is then picked up by the downloader on the recipient's machine.

## Features

- **Dual-Engine Synchronization**: 
  - **Upload Engine**: Monitors local folders for new files (marked with Archive attribute) and uploads them to Azure.
  - **Download Engine**: Polls Azure containers for blobs destined for local mailboxes and downloads them automatically.
- **Metadata-Based Routing**: Uses Azure Blob metadata (`MAILINFO`) to determine which clients should receive specific files.
- **Automatic Archiving**: Once successfully uploaded, files are automatically moved to an `ARCBAK` directory and renamed with a timestamp for audit trails.
- **Background Operation**: Minimizes to the system tray on startup, ensuring non-intrusive operation.
- **Reliability**: 
  - Implementation of `Try-Catch` recovery in polling loops to handle intermittent network issues.
  - Lease-based locking for safe concurrent access to blobs.
- **Centralized Configuration**: Easily configure connection strings, containers, upload tasks, and local mailboxes.

## Technical Stack

- **Platform**: .NET Framework 4.8.1
- **Language**: Visual Basic .NET
- **Cloud Service**: Azure Blob Storage
- **Dependencies**: 
  - `WindowsAzure.Storage`
  - `Newtonsoft.Json`
  - `Microsoft.Azure.KeyVault.Core`

## Setup & Configuration

1. **Build**: Compile the project using MSBuild or Visual Studio (Release configuration recommended).
2. **Launch**: Run `AzureFileMailingClient.exe`. The app starts minimized in the system tray.
3. **Configure**:
   - Right-click the tray icon and select **Client Configuration**.
   - Set the **Azure Connection String** and **Container Name**.
   - Define local **Mailboxes** (where incoming files will be saved).
   - Go to **Mailing > Configure Uploads** to set up monitored folders and recipient lists.

## Development & Refactoring Notes

The following enhancements have been implemented to ensure production readiness:
- **Bug Fixes**: Resolved critical off-by-one errors in binary settings serialization.
- **Resilience**: Polling engines now handle exceptions gracefully without crashing the background thread.
- **Branding**: Updated display names and headers to reflect current ownership (**Park View Pharmacy Ltd.**).

## License

Copyright © 2026 Park View Pharmacy Ltd. All rights reserved.
