# Patient Service

A comprehensive patient management system built with .NET 6, featuring a RESTful API for patient operations and a data seeding utility.

## Overview

This project consists of two main components:

### PatientService
A RESTful API service built with ASP.NET Core 8 that provides comprehensive patient management capabilities. The service follows clean architecture principles with separate layers for API, Business Logic, and Data Access.

**Key Features:**
- CRUD operations for patient management
- FHIR-compliant date search functionality
- AutoMapper for object mapping
- Entity Framework Core with SQL Server
- Structured logging
- Exception handling middleware

**API Endpoints:**
- `GET /Patient` - Retrieve all patients or filter by birthdate
- `GET /Patient/{id}` - Get patient by ID
- `POST /Patient` - Create new patient
- `PUT /Patient/{id}` - Update existing patient
- `DELETE /Patient/{id}` - Delete patient

### PatientSeeder
A utility service designed to populate the database with sample patient data. The seeder generates random patient records with varied demographics and automatically posts them to the PatientService API.

**Features:**
- Configurable number of patients to generate
- Random distribution of age, gender, and names
- HTTP client integration with PatientService

## Birthdate Search Endpoint

The `GET /Patient?birthdate={parameter}` endpoint implements FHIR-compliant date search functionality as specified in the [FHIR Search Specification](https://www.hl7.org/fhir/search.html#date).

**Supported Comparators:**
- `eq` - Equal to (default if no prefix provided)
- `gt` - Greater than
- `ge` - Greater than or equal to
- `lt` - Less than
- `le` - Less than or equal to

**Usage Examples:**
```
GET /Patient?birthdate=1990-01-01          // Patients born on January 1, 1990
GET /Patient?birthdate=gt1990-01-01        // Patients born after January 1, 1990
GET /Patient?birthdate=le1985-12-31        // Patients born on or before December 31, 1985
GET /Patient?birthdate=ge2000-01-01&le2010-12-31  // Patients born between 2000-2010
```

## Docker Support

The project includes comprehensive Docker support with a multi-service setup using Docker Compose.

**Services:**
- **SQL Server 2022** - Database server with persistent volume storage
- **PatientService** - Main API service (ports 7230/7231)
- **PatientSeeder** - Data seeding utility

**Quick Start:**
```bash
docker-compose up -d
```

This will start all services with proper networking and dependencies. The PatientSeeder will automatically populate the database with sample data after the PatientService is ready.

## API Testing

A Postman collection is included in the project root (`PatientService Test API.postman_collection.json`) containing pre-configured requests for all API endpoints, including various birthdate search scenarios.

## Architecture

The PatientService follows clean architecture principles:

- **PatientService.API** - Controllers, ViewModels, and API configuration
- **PatientService.Business** - Business logic, interfaces, and models
- **PatientService.DataAccess** - Entity Framework context, repositories, and entities
- **PatientService.Shared** - Common enums and interfaces

## Technologies

- **.NET 6**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server 2022**
- **AutoMapper**
- **Docker & Docker Compose**
- **Postman** (for API testing)
