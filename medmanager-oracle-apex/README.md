# MedManager — Medical Database Management Application (2025)

A database-driven web application developed using **Oracle APEX, SQL, and PL/SQL** as part of university coursework in Bioinformatics at **Poznań University of Technology (Politechnika Poznańska)**.

MedManager is a prototype medical information management system designed to organize data related to healthcare facilities, doctors, patients, appointments, medical examinations, and medical history.

The project demonstrates the development of an interactive database application using Oracle's low-code development platform.

## Project Background

The project was developed in 2025 as an academic exercise in relational databases and database-driven application development.

Its main objective was to design an interface for managing interconnected medical information through structured forms, reports, and database operations.

The application was built using Oracle Application Express (APEX), combining declarative interface components with SQL queries and PL/SQL processing.

## Features

- **Healthcare facility management** — view and manage information about medical facilities.
- **Doctor management** — maintain records of doctors and their specializations.
- **Appointment management** — create and manage medical appointments.
- **Medical examination records** — manage information related to examinations.
- **Medical history** — access records associated with previous appointments and medical activities.
- **User management** — maintain application user records.
- **Interactive forms** — create and edit records through Oracle APEX interfaces.
- **SQL-based reports** — display information retrieved from the underlying database.
- **PL/SQL processing** — perform selected database operations using server-side procedures.
- **Authentication** — use the Oracle APEX Accounts authentication mechanism.

## Technologies

- Oracle Database
- Oracle APEX 24.1
- SQL
- PL/SQL
- Relational Database Management
- Oracle APEX Forms and Reports

## Application Structure

The application contains several functional sections.

### Healthcare Facilities

Provides access to healthcare facility records and corresponding management forms.

### Doctors

Displays doctor information, including specializations, and provides forms for managing doctor records.

### Appointments

Supports the management of medical appointments associated with users, doctors, and healthcare facilities.

### Medical Examinations

Includes pages for viewing and maintaining examination-related information.

### Medical History

Provides access to historical medical information and appointment details.

### Users

Contains interfaces for managing user records stored in the underlying database.

## Database Integration

MedManager uses SQL queries and PL/SQL operations to retrieve, display, and modify database records.

The exported application references database objects such as:

- `UZYTKOWNIK` — users
- `LEKARZ` — doctors
- `PLACOWKA` — healthcare facilities
- `WIZYTA` — medical appointments
- `BADANIE` — medical examinations

The application also references database procedures and functions, including `sp_dodaj_wizyte`, which is used in appointment processing.

These objects must exist in the target Oracle database for the relevant application features to function correctly.

## Project Files

The repository contains an Oracle APEX application export.

```text
medmanager-oracle-apex/
├── medmanager_apex_export.sql
└── README.md
```

The SQL file contains the exported Oracle APEX application definition, including pages, navigation, forms, reports, authentication configuration, and application processes.

It is not a standalone database creation script.

## Running the Project

### Requirements

- Access to an Oracle Database environment
- A compatible Oracle APEX installation
- Appropriate workspace and application import permissions
- Required database tables, procedures, and functions

### Importing the Application

1. Open Oracle APEX in a suitable database environment.
2. Navigate to App Builder.
3. Choose the option to import an application.
4. Select `medmanager_apex_export.sql`.
5. Follow the APEX import instructions.
6. Configure the application to use the appropriate database schema.
7. Ensure that the referenced database objects are available.

**Important:** The provided export does not include the complete schema definition and all required PL/SQL dependencies.

Importing the application alone may not produce a fully functional system.

## Limitations

This application was created as an educational project and is not intended for deployment in a real healthcare environment.

Current limitations include:

- The repository contains an Oracle APEX export rather than a standalone application.
- The complete database schema and all referenced PL/SQL dependencies are not included.
- Running the application requires an appropriately configured Oracle environment.
- The original academic environment may no longer be accessible.
- The application has not been independently validated for production use.
- The project should not be used to store or process real patient information.

## Academic Context

**University:** Poznań University of Technology (Politechnika Poznańska)

**Field of Study:** Bioinformatics

**Degree:** Master of Science (MSc)

**Year:** 2025

**Project Type:** Academic coursework — Database Systems

The project provided practical experience in relational database applications, SQL queries, PL/SQL processing, and the development of interactive forms and reports.

## Project Status

**2025 — Completed academic project, archived for portfolio purposes.**

The project is preserved as an example of database application development using Oracle APEX.

The available source consists of the application export, and the original database environment has not been reproduced as part of this repository.

This project was developed as part of university coursework. AI tools may have been used to assist with documentation or subsequent preparation for publication.
