Mini Grocery Ordering System

This project is a simple ASP.NET Core Web API that allows:

viewing available grocery products

placing orders

automatically reducing stock

rejecting orders when stock is insufficient

It was built as part of a technical demo task to demonstrate backend architecture, business-logic separation, and clean API design.

Tech Stack

ASP.NET Core Web API (.NET 8)

Entity Framework Core (InMemory provider)

Swagger / OpenAPI

Dependency Injection

Repository + Service pattern

Project Structure
Controllers/
  ├─ ProductsController.cs
  └─ OrdersController.cs

Services/
  └─ OrderService.cs

Repositories/
  ├─ ProductRepository.cs
  └─ OrderRepository.cs

Models/
  ├─ Product.cs
  └─ Order.cs

Data/
  └─ AppDbContext.cs

Exceptions/
  ├─ NotFoundException.cs
  └─ BadRequestException.cs

Program.cs
GroceryApi.csproj
README.md

API Endpoints

Only two endpoints are exposed, as required.

GET /products

Returns all available products.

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

POST /orders

Places an order.

Request body:

{
  "productId": 1,
  "quantity": 2
}


Responses:

200 OK – order placed successfully

404 Not Found – product does not exist

400 Bad Request – insufficient stock

Business Logic Flow

All business rules are handled inside the Service layer.

Order process:

Controller receives request

Service validates product exists

Service checks stock

Service reduces stock

Order entity is created

Changes are saved

Errors are thrown as domain exceptions

Global middleware converts them to HTTP responses

Error Handling

Custom exceptions are used:

NotFoundException

BadRequestException

A global exception-handling middleware in Program.cs converts them into proper HTTP responses.

Running the Project

From the project root:

dotnet run GroceryApi.csproj


Open Swagger:

http://localhost:5000/swagger
