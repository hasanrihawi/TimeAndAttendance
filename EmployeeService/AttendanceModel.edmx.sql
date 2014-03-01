
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 02/25/2014 16:33:13
-- Generated from EDMX file: C:\Source\testTime And Attendance\Time And Attendance\EmployeeService\AttendanceModel.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [EmployeeDB];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_EmployeeAttendance_Transaction]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Attendance_Transaction] DROP CONSTRAINT [FK_EmployeeAttendance_Transaction];
GO
IF OBJECT_ID(N'[dbo].[FK_EmployeeMonthly_Schedule]', 'F') IS NOT NULL
    ALTER TABLE [dbo].[Monthly_Schedule] DROP CONSTRAINT [FK_EmployeeMonthly_Schedule];
GO

-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[Attendance_Transaction]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Attendance_Transaction];
GO
IF OBJECT_ID(N'[dbo].[Employees]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Employees];
GO
IF OBJECT_ID(N'[dbo].[Holidays]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Holidays];
GO
IF OBJECT_ID(N'[dbo].[Monthly_Schedule]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Monthly_Schedule];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Employees'
CREATE TABLE [dbo].[Employees] (
    [Id] uniqueidentifier  NOT NULL,
    [First_Name] nvarchar(max)  NOT NULL,
    [Last_Name] nvarchar(max)  NOT NULL,
    [Email] nvarchar(max)  NOT NULL,
    [FingurePrint] varbinary(max)  NOT NULL,
    [Start_Date] datetime  NOT NULL,
    [Is_Active] bit  NOT NULL,
    [Deactivate_Date] datetime  NOT NULL,
    [Image] varbinary(max)  NULL,
    [Employee_Type] int  NOT NULL,
    [Salary] int  NOT NULL,
    [Is_Admin] bit  NOT NULL,
    [isDeleted] bit  NULL,
    [isSync] bit  NULL
);
GO

-- Creating table 'Attendance_Transaction'
CREATE TABLE [dbo].[Attendance_Transaction] (
    [Id] uniqueidentifier  NOT NULL,
    [Transaction_Date] datetime  NOT NULL,
    [Transaction_Type] int  NOT NULL,
    [Is_Fixed] bit  NOT NULL,
    [remarks] varchar(max)  NULL,
    [isDeleted] bit  NULL,
    [isSync] bit  NULL,
    [EmployeeId] uniqueidentifier  NOT NULL
);
GO

-- Creating table 'Monthly_Schedule'
CREATE TABLE [dbo].[Monthly_Schedule] (
    [Id] uniqueidentifier  NOT NULL,
    [Start_Date] datetime  NOT NULL,
    [End_Date] datetime  NOT NULL,
    [Attend_Start_Time] int  NOT NULL,
    [Attend_End_Time] int  NOT NULL,
    [Schedule_Type] int  NOT NULL,
    [remarks] varchar(max)  NULL,
    [isDeleted] bit  NULL,
    [isSync] bit  NULL,
    [EmployeeId] uniqueidentifier  NOT NULL
);
GO

-- Creating table 'Holidays'
CREATE TABLE [dbo].[Holidays] (
    [id] uniqueidentifier  NOT NULL,
    [date] datetime  NOT NULL,
    [remarks] varchar(max)  NULL,
    [isSync] bit  NULL,
    [isDeleted] bit  NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [Id] in table 'Employees'
ALTER TABLE [dbo].[Employees]
ADD CONSTRAINT [PK_Employees]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Attendance_Transaction'
ALTER TABLE [dbo].[Attendance_Transaction]
ADD CONSTRAINT [PK_Attendance_Transaction]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Monthly_Schedule'
ALTER TABLE [dbo].[Monthly_Schedule]
ADD CONSTRAINT [PK_Monthly_Schedule]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [id] in table 'Holidays'
ALTER TABLE [dbo].[Holidays]
ADD CONSTRAINT [PK_Holidays]
    PRIMARY KEY CLUSTERED ([id] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [EmployeeId] in table 'Attendance_Transaction'
ALTER TABLE [dbo].[Attendance_Transaction]
ADD CONSTRAINT [FK_EmployeeAttendance_Transaction]
    FOREIGN KEY ([EmployeeId])
    REFERENCES [dbo].[Employees]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_EmployeeAttendance_Transaction'
CREATE INDEX [IX_FK_EmployeeAttendance_Transaction]
ON [dbo].[Attendance_Transaction]
    ([EmployeeId]);
GO

-- Creating foreign key on [EmployeeId] in table 'Monthly_Schedule'
ALTER TABLE [dbo].[Monthly_Schedule]
ADD CONSTRAINT [FK_EmployeeMonthly_Schedule]
    FOREIGN KEY ([EmployeeId])
    REFERENCES [dbo].[Employees]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;

-- Creating non-clustered index for FOREIGN KEY 'FK_EmployeeMonthly_Schedule'
CREATE INDEX [IX_FK_EmployeeMonthly_Schedule]
ON [dbo].[Monthly_Schedule]
    ([EmployeeId]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------