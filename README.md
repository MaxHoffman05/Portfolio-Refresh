# PortfolioRefresh

> A Blazor WebAssembly portfolio showcasing personal projects, built with C# and Bootstrap.

## Overview

PortfolioRefresh is a redesign of my previous personal portfolio website, rebuilt using Blazor WebAssembly.

The goal of this project is to create a reusable, component-based portfolio that makes it easy to showcase and maintain information about my programming projects. Rather than manually maintaining project information throughout the website, the application consumes structured JSON data that populates reusable Blazor components.

## Technologies Used

- **Frontend:** Blazor WebAssembly, C#, HTML, CSS
- **Styling:** Bootstrap
- **Icons:** Bootstrap Icons v1.13.2
- **Data Storage:** JSON
- **Hosting:** Github Pages
- **Framework:** .NET 9

## Getting Started

### Prerequisites

- .NET 9 SDK

### Installation

For running the website locally

1. **Clone the repository**

```bash
git clone https://github.com/MaxHoffman/PortfolioRefresh
```

2. **Navigate to the project directory**

```bash
cd PortfolioRefresh
```

3. **Run the application**
   Start the development server using either command:

```bash
dotnet watch
```

Or:

```bash
dotnet run
```

## Architecture

Blazor WebAssembly uses a component-based architecture, allowing individual UI elements to be developed and reused throughout the application.

Since the application is hosted on GitHub Pages, it runs entirely client-side without requiring a continuously running application server.

A central part of the project is its JSON-driven data structure. Project information is stored in a predefined JSON format and consumed by the Blazor application. This allows project information to be updated independently of the UI components.

The intended workflow is to regenerate the project data when repository information changes, update the JSON file, and allow the application to display the updated information automatically.

## JSON Structure

Below is an example of the JSON structure:

```

```
