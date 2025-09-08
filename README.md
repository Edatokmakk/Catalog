# Catalog API

A learning-oriented .NET 8 Web API project demonstrating **Clean Architecture** with:
- PostgreSQL for persistence
- RabbitMQ for messaging
- Elasticsearch & Kibana for search and observability

## Features
- CRUD operations for Products
- Event publishing via RabbitMQ (`ProductCreated`)
- Background consumer to index products into Elasticsearch
- Full-text search endpoint
- Health checks and logging with Serilog

## Tech Stack
- .NET 8 Web API
- Entity Framework Core + PostgreSQL
- RabbitMQ (MassTransit)
- Elasticsearch + Kibana
- Serilog for structured logging
- xUnit + FluentAssertions for testing

## Running the Project
1. Clone the repository
2. Start dependencies with Docker Compose:
   ```bash
   docker compose up -d
