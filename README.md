# WeatherService API

A simple **Weather Service API** built with **C# / .NET 10**, providing current, forecast, and historical weather data by location. This project demonstrates REST endpoints, database persistence, CSV export, and a CI/CD pipeline.

---

## Features

- Get **current weather** by location
- Fetch and **store weather data** from third-party APIs
- **Export weather data to CSV**
- **Subscribe to weather alerts**
- **Unit tests** with xUnit
- **CI/CD pipeline** with GitHub Actions

---

## API Endpoints

| Method | Endpoint                       | Description                            |
|--------|--------------------------------|----------------------------------------|
| GET    | `/api/weather/current?city=`   | Get current weather for a city         |
| POST   | `/api/weather/fetch`           | Fetch weather from API and store       |
| GET    | `/api/weather/export?city=`    | Export weather data to CSV             |
| POST   | `/api/weather/subscribe`       | Subscribe to weather alerts via email  |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- SQLite (or other database if configured)
- Git

### Clone the Repository

```bash
git clone https://github.com/woon0227/WeatherService.git
cd WeatherService
