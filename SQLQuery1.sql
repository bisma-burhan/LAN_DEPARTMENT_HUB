
-- =========================================
-- LAN DEPARTMENT HUB
-- MODULE 2: DEPARTMENT HIERARCHY
-- =========================================

-- TABLE 1: DEPARTMENTS
CREATE TABLE Departments
(
    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(250),
    IsActive BIT NOT NULL DEFAULT 1
);

-- TABLE 2: PROGRAMS
CREATE TABLE Programs
(
    ProgramId INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentId INT NOT NULL,
    ProgramName NVARCHAR(100) NOT NULL,
    Duration INT,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Programs_Departments
    FOREIGN KEY (DepartmentId)
    REFERENCES Departments(DepartmentId),

    CONSTRAINT UQ_Program_Department
    UNIQUE (DepartmentId, ProgramName)
);

-- TABLE 3: BATCHES
CREATE TABLE Batches
(
    BatchId INT IDENTITY(1,1) PRIMARY KEY,
    ProgramId INT NOT NULL,
    BatchName NVARCHAR(50) NOT NULL,
    StartYear INT,
    EndYear INT,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Batches_Programs
    FOREIGN KEY (ProgramId)
    REFERENCES Programs(ProgramId),

    CONSTRAINT UQ_Batch_Program
    UNIQUE (ProgramId, BatchName)
);

-- TABLE 4: SECTIONS
CREATE TABLE Sections
(
    SectionId INT IDENTITY(1,1) PRIMARY KEY,
    BatchId INT NOT NULL,
    SectionName NVARCHAR(50) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Sections_Batches
    FOREIGN KEY (BatchId)
    REFERENCES Batches(BatchId),

    CONSTRAINT UQ_Section_Batch
    UNIQUE (BatchId, SectionName)
);

-- =========================================
-- CHECK CREATED TABLES
-- =========================================

SELECT * FROM Departments;
SELECT * FROM Programs;
SELECT * FROM Batches;
SELECT * FROM Sections;

PRINT 'Department Hierarchy Tables Created Successfully!';

USE LAN_Department_Hub_DB;

-- Check database status
SELECT name, state_desc
FROM sys.databases
WHERE name = 'LAN_Department_Hub_DB';

-- Check whether our four tables exist
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_NAME IN
(
    'Departments',
    'Programs',
    'Batches',
    'Sections'
);
