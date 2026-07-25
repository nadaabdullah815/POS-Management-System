# 🛒 Point of Sale (POS) System

[![.NET](https://img.shields.io/badge/.NET-9-blueviolet)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![C#](https://img.shields.io/badge/C%23-12-green)](https://learn.microsoft.com/en-us/dotnet/csharp/)

A robust Point of Sale (POS) system designed to streamline retail operations. This desktop application, built with Windows Forms, provides essential features for managing sales, inventory, and customer data efficiently.

## 📜 Project Description

This project is a comprehensive POS system that simplifies daily retail tasks. It addresses the need for a reliable and easy-to-use tool for small to medium-sized businesses to manage their sales, track inventory, and generate reports. The target users are cashiers, store managers, and business owners who require a straightforward solution for their daily operations.

## ✨ Features

- **User Authentication**: Secure login for cashiers and administrators with role-based access.
- **Product Management**: Add, update, and delete products with details like name, price, and category.
- **Category Management**: Organize products into categories for easy navigation.
- **Order Processing**: Create and manage customer orders with a simple and intuitive interface.
- **Invoicing**: Generate and view invoices for each order.
- **Payment Processing**: Supports cash and credit card payments using a flexible payment strategy pattern.
- **Reporting**:
  - **Monthly Reports**: Track sales and revenue on a monthly basis.
  - **Customer Reports**: Generate reports on customer purchase history.

## 🛠️ Tech Stack

- **Backend**: C#, .NET 9
- **Frontend**: Windows Forms
- **Database**: File-based storage using JSON for simplicity and portability.
- **Authentication**: Custom role-based authentication (Admin, Cashier).

## 🏛️ Project Architecture

The project follows a layered architecture to ensure separation of concerns and maintainability.

- **Presentation Layer (Views)**: Consists of Windows Forms (`UC_` prefixed files) for user interaction.
- **Application Layer (Services)**: Contains the business logic and orchestrates the data flow between the presentation and data access layers.
- **Data Access Layer (Repositories)**: Manages data persistence using a file-based approach with JSON.
- **Domain Layer (Models)**: Represents the core entities of the application (e.g., `User`, `Product`, `Order`).

### Design Patterns

- **Repository Pattern**: Decouples the business logic from the data access layer, abstracting the data source.
- **Singleton Pattern**: A `ServiceFactory` is used to ensure a single instance of each service is used throughout the application.
- **Strategy Pattern**: Implemented for payment processing (`IPaymentProcessor` with `CashPayment` and `CreditCardPayment` strategies) to allow for different payment methods to be used interchangeably.

## 🗃️ Database

The application uses a file-based database where each entity is stored in a separate JSON file (e.g., `users.json`, `products.json`). This approach was chosen for its simplicity and ease of setup, requiring no external database server.

### Main Entities

- **User**: Stores user credentials and roles (`Admin`, `Cashier`).
- **Product**: Contains product information, including name, price, and category.
- **Category**: Represents product categories.
- **Order**: Holds order details, including a list of `OrderItem`s.
- **Invoice**: Stores invoice information generated from an order.

## 📡 API Documentation

As a desktop application, this project does not expose RESTful API endpoints. Instead, the **Service Layer** acts as the primary interface for the UI to interact with the application's business logic and data.

- `UserService`: Manages user authentication and user-related operations.
- `ProductService`: Handles product management.
- `CategoryService`: Manages product categories.
- `OrderService`: Processes new orders.
- `CheckoutService`: Handles the final payment and invoice generation.
- `InvoiceService`: Retrieves invoice data.
- `ReportService`: Creates monthly and customer-specific reports.

## 🚀 Installation

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)

### Steps

1.  **Clone the repository:**
    ```bash
    git clone https://github.com/Mohamad8Alkhatib/Adavanced-programming-project.git
    cd Adavanced-programming-project
    ```

2.  **Open in Visual Studio:**
    Open the `Adavanced programming project.sln` solution file in Visual Studio.

3.  **Run the project:**
    Press `F5` or click the "Start" button to build and run the application. The necessary data files (`.json`) will be created automatically in the build directory if they don't exist.

## ⚙️ Configuration

This project requires no external configuration files like `appsettings.json`. All settings are self-contained within the application.

## 📸 Screenshots

<!-- TODO: Add screenshots of the application to showcase the UI -->
*   **Login Form**
    *   [Insert Login Form Screenshot Here]
*   **Main Order Screen**
    *   [Insert Main Order Screen Screenshot Here]
*   **Product Management**
    *   [Insert Product Management Screenshot Here]
*   **Reporting**
    *   [Insert Reports Screenshot Here]

## 🔮 Future Improvements

- **Database Migration**: Upgrade from the file-based system to a robust relational database like SQL Server or PostgreSQL for improved scalability, data integrity, and performance.
- **Web API Layer**: Introduce a RESTful API to enable web or mobile clients, transforming the application into a multi-platform solution.
- **Enhanced UI/UX**: Modernize the Windows Forms UI or rebuild the frontend using a more current technology like MAUI or a web framework.
- **Real Payment Integration**: Integrate with a third-party payment gateway such as Stripe or PayPal.
- **Unit & Integration Testing**: Implement a comprehensive test suite to ensure code quality and reliability.

## 🤝 Contributing

Contributions are welcome! If you have ideas for improvements or find a bug, please feel free to open an issue or submit a pull request.

## 📄 License

This project is licensed under the MIT License. See the `LICENSE` file for more details.

## 👨‍💻 Author

- **Mohamad Alkhatib**
- **GitHub**: [@Mohamad8Alkhatib](https://github.com/Mohamad8Alkhatib)