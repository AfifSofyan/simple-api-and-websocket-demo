# C# Requirements Assignment

This repository contains two small applications built with **C# (.NET 8)** that can be deployed on **Linux (WSL/Ubuntu)**:

1. **REST API** – basic CRUD endpoints using ASP.NET Core Web API  
2. **WebSocket Server** – simple real-time message broadcast using WebSockets

---

## 🧱 Project Structure

```
.
├── RestApiApp/
│   └── Program.cs
│
└── WebSocketApp/
    └── Program.cs
```

---

## 🚀 REST API

A minimal RESTful API that stores data in memory.

### Endpoints
| Method | Route | Description |
|--------|--------|-------------|
| GET | `/api/items` | Get all items |
| GET | `/api/items/{id}` | Get item by ID |
| POST | `/api/items` | Add a new item |
| PUT | `/api/items/{id}` | Update an item |
| DELETE | `/api/items/{id}` | Delete an item |

### Run
```bash
cd RestApiApp
dotnet run
```
Then open:  
👉 http://localhost:5000/api/items

---

## 🌐 WebSocket Server

A simple WebSocket server that broadcasts messages between connected clients.

### Run
```bash
cd WebSocketApp
dotnet run
```

Connect using `wscat`:
```bash
npm install -g wscat
wscat -c ws://localhost:5001/ws
```

Send any message — all connected clients will receive it.

---

## 🧰 Requirements

- Ubuntu (or WSL)
- .NET 8 SDK
- VS Code or any text editor

---

## 👨‍💻 Author
**Afif Sofyan Fadhilah**  
Simple, clean C# backend apps for Linux environment.

---

## 🏁 License
MIT License
