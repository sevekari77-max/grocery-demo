Grocery Demo API

This project is a simple ASP.NET Core Web API that manages grocery products and customer orders.

It was built for the demo assignment and follows a layered architecture with Controllers, Services, Repositories, and Models.

The system allows:

viewing all products

placing an order

validating stock

reducing stock after purchase

creating an order record

executing everything inside a single database transaction

⚙️ Tech Stack

.NET 8

ASP.NET Core Web API

Entity Framework Core

SQLite database

Swagger / OpenAPI

GitHub for version control

📁 Project Structure
GroceryApi/
│
├── Controllers/
│   ├── ProductsController.cs
│   └── OrdersController.cs
│
├── Services/
│   └── OrderService.cs
│
├── Repositories/
│   ├── ProductRepository.cs
│   └── OrderRepository.cs
│
├── Models/
│   ├── Product.cs
│   └── Order.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Exceptions/
│   ├── NotFoundException.cs
│   └── BadRequestException.cs
│
├── Program.cs
├── GroceryApi.csproj
└── README.md

📦 Database Schema
Product

Id

Name

Price

Stock

Order

Id

ProductId

Quantity

TotalPrice

CreatedAt

🔌 API Endpoints

Only the following two endpoints exist, as required by the assignment.

✅ GET /products

Returns all available grocery products.

Example response:

[
  {
    "id": 1,
    "name": "Apple",
    "price": 1.5,
    "stock": 10
  },
  {
    "id": 2,
    "name": "Banana",
    "price": 1,
    "stock": 5
  }
]

✅ POST /orders

Creates an order and reduces stock.

Request body:

{
  "productId": 2,
  "quantity": 1
}


Success response:

{
  "message": "Order placed successfully"
}


If the product does not exist → 404
If stock is insufficient → 400

🧠 Business Logic

All order logic lives in the Service layer:

checks product existence

validates stock

reduces inventory

creates order

saves changes

commits the database transaction

Controllers only handle HTTP requests and responses.

Repositories only handle database access.

🔁 Transactions

Orders are executed inside a single database transaction using Entity Framework Core and SQLite.

If anything fails:

stock is not changed

order is not created

This guarantees consistency.

▶️ How To Run
1️⃣ Clone repository
git clone https://github.com/YOUR_USERNAME/grocery-demo.git
cd grocery-demo

2️⃣ Restore packages
dotnet restore

3️⃣ Run the API
dotnet run GroceryApi.csproj

4️⃣ Open Swagger
http://localhost:5000/swagger