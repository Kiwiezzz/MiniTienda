# MiniTienda

**English** | [Español](./README.es.md)

Desktop point-of-sale, inventory management, and invoicing system built with C# and Windows Forms on .NET 8. It is tailored to Venezuelan retail billing rules, supporting dual-currency pricing in US dollars and Venezuelan bolívares, VAT (IVA) exemptions, tax withholding, IGTF calculation, and PDF invoice generation.

## Screenshots

![Home dashboard and exchange rate](./assets/screenshots/dashboard.png)

| Sign-in | Inventory management |
| :---: | :---: |
| ![Sign-in window](./assets/screenshots/login.png) | ![Inventory table](./assets/screenshots/inventory.png) |
| **Point-of-sale cart (VES conversion & withholding)** | **Checkout & PDF invoicing (USD + IVA + IGTF)** |
| ![Point-of-sale cart](./assets/screenshots/pos-cart.png) | ![Checkout and invoicing](./assets/screenshots/invoicing.png) |

## Project background

The first version of this system was developed during the B-2024 semester as a course project for Programming 2 in the Systems Engineering program at Universidad de los Andes (ULA). In 2026, I revisited the codebase with AI assistance to fix currency and session bugs, strengthen input and stock validation, and stabilize the inventory, user management, and invoicing workflows.

## Main features

- Inventory management with manual entry, batch CSV import, stock validation, and reactivation of previously removed items.
- Point-of-sale cart with live conversion between US dollars (USD) and bolívares (VES) using a configurable exchange rate, VAT-exempt items, IGTF (3%) on foreign-currency payments, and VAT withholding (75%) for special taxpayers.
- PDF invoice generation and history viewer linked to each customer's tax ID (Cédula/RIF) and address.
- Role-based access control (administrator and employee), encrypted local user storage (`AES` + `BCrypt` password hashing), and administrator password confirmation for restricted actions.
- Home dashboard with sales summaries and charts.

## Tech stack

- C# and .NET 8 (`net8.0-windows`, Windows Forms)
- Guna.UI2.WinForms and Guna.Charts.WinForms for UI controls and charts
- BCrypt.Net-Next and `System.Security.Cryptography` for authentication and credential storage
- Newtonsoft.Json and structured local file persistence (`CSV` / `DAT`)

## Installation and setup

### Prerequisites

- Windows 10 or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Optional: Visual Studio 2022 or newer with the .NET desktop development workload

### Install steps

1. Clone the repository:
   ```bash
   git clone https://github.com/Kiwiezzz/MiniTienda.git
   cd MiniTienda
   ```

2. Restore dependencies and build the project:
   ```bash
   dotnet restore
   dotnet build -c Release
   ```

3. Run the application:
   ```bash
   dotnet run
   ```
   Alternatively, open `MiniTienda.sln` in Visual Studio and press `F5`.

### Creating the first administrator account

On a clean setup, the local user database starts empty. To register the initial administrator account:

1. On the login window, hold `Ctrl` and type `R`, `O`, `O`, `T` in sequence.
2. Enter username `root` and password `root`, then sign in.
3. Use the initial setup dialog to create your administrator account, then log in with those credentials.

## Credits

The original B-2024 academic submission at Universidad de los Andes was built as a team project with classmates from the Programming 2 course ([original group repository](https://github.com/Ula-projects/MiniTienda)). This repository contains my independent 2026 bug-fix and stabilization update for portfolio purposes.
