# Choco Generator

Choco Generator is an intelligent tool designed to assist in the lifecycle management of software implementation projects. By leveraging Large Language Models (LLMs), it guides users through various stages of development, from context inquiry to requirements analysis, providing a conversational interface with specialized AI personas.

## 🎯 Objective

The main goal of Choco Generator is to streamline the initial phases of software development. It helps users articulate their ideas, gather requirements, and structure their projects effectively by interacting with an AI that acts as a Systems Analyst or Requirements Analyst depending on the project stage.

## ✨ Key Features

*   **Implementation Management**: Create, track, and manage multiple implementation projects.
*   **Stage-Based Workflow**: Move projects through defined stages (e.g., Context Inquiry, Requirements).
*   **AI-Powered Chat**: Interact with context-aware AI personas:
    *   **Systems Analyst**: Helps in the initial context gathering and problem definition.
    *   **Requirements Analyst**: Assists in defining functional and non-functional requirements.
*   **Rich Text Support**: Chat interface supports Markdown rendering for clear and structured communication.
*   **Secure Access**: User authentication and authorization using JWT.

## 🛠 Technologies

### Backend
*   **Framework**: .NET 8.0 (ASP.NET Core Web API)
*   **Language**: C#
*   **Database**: MongoDB
*   **Authentication**: JWT (JSON Web Tokens)
*   **Documentation**: Swagger / OpenAPI
*   **External Integrations**:
    *   LLM Service (AI Text Generation)
    *   Azure DevOps Integration

### Frontend
*   **Framework**: Angular 17
*   **Styling**: TailwindCSS
*   **Markdown Rendering**: ngx-markdown
*   **Syntax Highlighting**: PrismJS

## 🏗 Architecture

The project follows a modern **Client-Server Architecture**:

*   **Frontend**: A Single Page Application (SPA) built with Angular that provides a responsive and interactive user interface. It communicates with the backend via RESTful APIs.
*   **Backend**: A robust .NET Web API that handles business logic, data persistence, and integration with external AI services. It uses a Service-Oriented approach with Dependency Injection.
*   **Database**: MongoDB is used as the document store for flexible data management of implementations and chat histories.

## 🚀 Getting Started

### Prerequisites
*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [Node.js](https://nodejs.org/) (LTS version recommended)
*   [MongoDB](https://www.mongodb.com/try/download/community) (Running locally or accessible via connection string)

### Backend Setup
1.  Navigate to the backend directory:
    ```bash
    cd backend/ChocoGenerator.API
    ```
2.  Restore dependencies:
    ```bash
    dotnet restore
    ```
3.  Configure `appsettings.json` (ensure MongoDB connection string and JWT secret are set).
4.  Run the application:
    ```bash
    dotnet run
    ```
    The API will typically start on `https://localhost:7122` (or similar, check console output).

### Frontend Setup
1.  Navigate to the frontend directory:
    ```bash
    cd frontend
    ```
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Start the development server:
    ```bash
    ng serve
    ```
4.  Open your browser and navigate to `http://localhost:4200/`.

## ⚙️ Configuration

Ensure the following configurations are in place for the backend `appsettings.json`:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "ChocoGeneratorDb"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyHere"
  }
}
```

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
