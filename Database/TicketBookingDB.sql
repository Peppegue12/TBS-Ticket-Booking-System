-- TicketBookingDB: tables used by the Ticket Booking System (TBS)
-- Run this in SQL Server Management Studio (or Azure Data Studio) against your local server.
-- The movie rows at the bottom are sample data matching the posters in the admin/ folder.

IF DB_ID('TicketBookingDB') IS NULL
    CREATE DATABASE TicketBookingDB;
GO

USE TicketBookingDB;
GO

-- Registered users. Passwords are stored as a PBKDF2 hash: "iterations.salt.hash"
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users
(
    id            INT IDENTITY(1,1) PRIMARY KEY,
    username      NVARCHAR(50)  NOT NULL UNIQUE,
    passwordHash  NVARCHAR(200) NOT NULL
);
GO

-- Upcoming movies shown after login
IF OBJECT_ID('dbo.tbl_news', 'U') IS NULL
CREATE TABLE dbo.tbl_news
(
    id           INT IDENTITY(1,1) PRIMARY KEY,
    name         NVARCHAR(100) NOT NULL,
    [cast]       NVARCHAR(200) NULL,
    news_date    DATE          NOT NULL,   -- release date
    description  NVARCHAR(MAX) NULL,
    attachment   NVARCHAR(260) NULL        -- poster file name inside admin/
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_news)
INSERT INTO dbo.tbl_news (name, [cast], news_date, description, attachment) VALUES
('The Batman', 'Robert Pattinson, Zoë Kravitz, Paul Dano', '2022-03-04',
 'Batman uncovers corruption in Gotham City while pursuing the Riddler.', 'batman.jpg'),
('Doctor Strange in the Multiverse of Madness', 'Benedict Cumberbatch, Elizabeth Olsen', '2022-05-06',
 'Doctor Strange travels through the multiverse to face a mysterious new threat.', 'doctor_strange.jpg'),
('Jurassic World Dominion', 'Chris Pratt, Bryce Dallas Howard, Laura Dern', '2022-06-10',
 'Humans and dinosaurs must learn to live side by side.', 'jurassic_world.jpg'),
('Thor: Love and Thunder', 'Chris Hemsworth, Natalie Portman, Christian Bale', '2022-07-08',
 'Thor teams up with old friends to stop Gorr the God Butcher.', 'thor.jpg'),
('Black Panther: Wakanda Forever', 'Letitia Wright, Angela Bassett, Lupita Nyong''o', '2022-11-11',
 'Wakanda fights to protect itself after the death of King T''Challa.', 'wakanda.jpg');
GO
