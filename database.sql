-- =====================================================
-- Task Management System - PostgreSQL Database Script
-- Database: API
-- Password: admin123
-- =====================================================

-- Drop tables if they exist (in reverse order of dependencies)
DROP TABLE IF EXISTS "Tasks" CASCADE;
DROP TABLE IF EXISTS "Projects" CASCADE;
DROP TABLE IF EXISTS "Employees" CASCADE;

-- =====================================================
-- Employees Table
-- =====================================================
CREATE TABLE "Employees" (
    "EmpID" SERIAL PRIMARY KEY,
    "Name" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(100) NOT NULL UNIQUE,
    "Password" VARCHAR(255) NOT NULL,
    "Role" VARCHAR(20) NOT NULL CHECK ("Role" IN ('Admin', 'Employee')),
    "ProfileImage" VARCHAR(255),
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- =====================================================
-- Projects Table
-- =====================================================
CREATE TABLE "Projects" (
    "ProjectID" SERIAL PRIMARY KEY,
    "ProjectName" VARCHAR(100) NOT NULL,
    "Description" TEXT,
    "Status" VARCHAR(20) DEFAULT 'Pending' CHECK ("Status" IN ('Pending', 'InProgress', 'Completed')),
    "StartDate" DATE,
    "EndDate" DATE,
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Alter existing table to add new columns (if not already present)
ALTER TABLE "Projects" ADD COLUMN IF NOT EXISTS "Status" VARCHAR(20) DEFAULT 'Pending';
ALTER TABLE "Projects" ADD COLUMN IF NOT EXISTS "StartDate" DATE;
ALTER TABLE "Projects" ADD COLUMN IF NOT EXISTS "EndDate" DATE;

-- =====================================================
-- Tasks Table
-- =====================================================
CREATE TABLE "Tasks" (
    "TaskID" SERIAL PRIMARY KEY,
    "ProjectID" INTEGER NOT NULL REFERENCES "Projects"("ProjectID") ON DELETE CASCADE,
    "EmpID" INTEGER NOT NULL REFERENCES "Employees"("EmpID") ON DELETE CASCADE,
    "Title" VARCHAR(100) NOT NULL,
    "Description" TEXT,
    "EstimatedDays" INTEGER NOT NULL,
    "StartDate" DATE,
    "EndDate" DATE,
    "Status" VARCHAR(20) DEFAULT 'Pending' CHECK ("Status" IN ('Pending', 'Completed')),
    "CreatedAt" TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- =====================================================
-- Insert Sample Data
-- =====================================================

-- Insert Employees (Password stored directly as plain text)
INSERT INTO "Employees" ("Name", "Email", "Password", "Role", "ProfileImage")
VALUES 
    ('Admin User', 'admin@taskmanager.com', 'admin123', 'Admin', NULL),
    ('John Employee', 'john@taskmanager.com', 'john123', 'Employee', NULL),
    ('Jane Employee', 'jane@taskmanager.com', 'jane123', 'Employee', NULL),
    ('Mike Employee', 'mike@taskmanager.com', 'mike123', 'Employee', NULL);

-- Insert Sample Projects
INSERT INTO "Projects" ("ProjectName", "Description")
VALUES 
    ('Website Redesign', 'Complete redesign of company website with modern UI/UX'),
    ('Mobile App Development', 'Develop a cross-platform mobile application'),
    ('API Integration', 'Integrate third-party APIs for payment and analytics'),
    ('Database Migration', 'Migrate from legacy database to PostgreSQL');

-- Insert Sample Tasks
INSERT INTO "Tasks" ("ProjectID", "EmpID", "Title", "Description", "EstimatedDays", "StartDate", "EndDate", "Status")
VALUES 
    (1, 2, 'Design Homepage', 'Create mockups for the new homepage design', 5, '2024-01-01', '2024-01-04', 'Completed'),
    (1, 2, 'Implement Navigation', 'Build responsive navigation menu', 3, '2024-01-05', '2024-01-06', 'Completed'),
    (1, 3, 'Design Contact Page', 'Create contact page with form validation', 4, '2024-01-07', NULL, 'Pending'),
    (2, 3, 'Setup Development Environment', 'Configure React Native environment', 2, '2024-01-10', '2024-01-11', 'Completed'),
    (2, 4, 'Implement Authentication', 'Add user authentication flow', 5, NULL, NULL, 'Pending'),
    (3, 2, 'Payment Gateway Integration', 'Integrate Stripe payment gateway', 7, NULL, NULL, 'Pending'),
    (4, 4, 'Database Schema Design', 'Design PostgreSQL schema', 3, '2024-01-08', '2024-01-10', 'Completed');

-- =====================================================
-- Create Indexes for Better Performance
-- =====================================================
CREATE INDEX idx_tasks_projectid ON "Tasks"("ProjectID");
CREATE INDEX idx_tasks_empid ON "Tasks"("EmpID");
CREATE INDEX idx_tasks_status ON "Tasks"("Status");
CREATE INDEX idx_employees_email ON "Employees"("Email");

-- =====================================================
-- Grant Permissions (adjust as needed for your setup)
-- =====================================================
-- GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO postgres;
-- GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO postgres;

-- =====================================================
-- Verify Data
-- =====================================================
SELECT 'Employees Table:' as Info;
SELECT * FROM "Employees";

SELECT 'Projects Table:' as Info;
SELECT * FROM "Projects";

SELECT 'Tasks Table:' as Info;
SELECT * FROM "Tasks";

-- Sample queries for task accuracy
SELECT 
    t."Title",
    e."Name" as "Employee",
    p."ProjectName",
    t."EstimatedDays",
    t."StartDate",
    t."EndDate",
    CASE 
        WHEN t."EndDate" IS NOT NULL AND t."StartDate" IS NOT NULL 
        THEN (t."EndDate" - t."StartDate")::integer 
        ELSE NULL 
    END as "ActualDays",
    CASE 
        WHEN t."EndDate" IS NOT NULL AND t."StartDate" IS NOT NULL 
        THEN ROUND((t."EstimatedDays"::numeric / (t."EndDate" - t."StartDate")::numeric) * 100, 2)
        ELSE NULL 
    END as "AccuracyPercent"
FROM "Tasks" t
JOIN "Employees" e ON t."EmpID" = e."EmpID"
JOIN "Projects" p ON t."ProjectID" = p."ProjectID"
WHERE t."Status" = 'Completed';
