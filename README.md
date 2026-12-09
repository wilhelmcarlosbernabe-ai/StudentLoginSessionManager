# Student Login & Session Manager

A desktop application built using **C# and WPF (Windows Presentation Foundation)** in Visual Studio. The project demonstrates a basic student login system and a librarian dashboard for monitoring computer availability.

## Project Overview

The Student Login & Session Manager is designed to provide a simple interface where students can log in and access a session window, while librarians can view the availability status of computers through a dashboard.

## Features

### Student Login
- Enter a student name and student ID.
- Validate login information.
- Display a warning when required information is missing.
- Display an error message when login credentials are invalid.
- Open the student session window after a successful login.

### Librarian Dashboard
- Display four computer status cards.
- Show computers as **Available** or **Occupied**.
- Use different colors to distinguish computer statuses.
- Include a test button to verify that the dashboard button event works.

## Demo Login Credentials

For testing purposes, the application currently uses the following demo credentials:

| Field | Demo Value |
|---|---|
| Student Name | John Doe |
| Student ID | 12345 |

These are hardcoded demo credentials and are not connected to a database.

## Technologies Used

- **C#** – Application logic
- **XAML** – User interface design
- **WPF** – Desktop application framework
- **Visual Studio** – Development environment

## Project Structure

```text
STUDENTLOGINSESSIONMNGR/
│
├── MainWindow.xaml
├── MainWindow.xaml.cs
│
├── SessionWindow.xaml
├── SessionWindow.xaml.cs
│
├── LibrarianDashboard.xaml
├── LibrarianDashboard.xaml.cs
│
├── README.md
├── STUDENTLOGINSESSIONMNGR.csproj
└── STUDENTLOGINSESSIONMNGR.slnx
```

## Current Development Progress

- [x] Create the student login window.
- [x] Implement basic login validation.
- [x] Create the student session window.
- [x] Create the librarian dashboard window.
- [x] Design four computer status cards.
- [x] Display sample Available and Occupied statuses.
- [x] Connect and test the dashboard button click event.
- [ ] Implement dynamic computer status updates.
- [ ] Improve the session management features.
- [ ] Explore data binding and database integration.

## Learning Objectives

This project is also a learning exercise focused on:

- Understanding the structure of a WPF application.
- Designing interfaces using XAML.
- Connecting XAML controls to C# event handlers.
- Using constructors to initialize windows.
- Displaying messages using `MessageBox`.
- Updating interface elements through code-behind.
- Learning how to organize and document a Visual Studio project.

## Project Status

**In Progress**

This project is being developed incrementally as part of a hands-on learning process. Additional functionality and improvements will be added as development continues.
