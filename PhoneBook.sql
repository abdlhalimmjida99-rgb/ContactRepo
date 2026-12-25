USE master;
GO
IF DB_ID(N'PhoneBook') IS NOT NULL
BEGIN
    ALTER DATABASE PhoneBook SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PhoneBook;
END
GO
CREATE DATABASE PhoneBook;
GO
USE PhoneBook;
GO
CREATE TABLE Contact (
    ContactID INT IDENTITY(1,1) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName  NVARCHAR(50) NOT NULL,
    Phone     NVARCHAR(20) NOT NULL,
    Email     NVARCHAR(100) NULL,
    City      NVARCHAR(50) NULL,
    CONSTRAINT PK_Contact PRIMARY KEY (ContactID),
    CONSTRAINT UQ_Contact_Phone UNIQUE (Phone)
);
GO
INSERT INTO Contact (FirstName, LastName, Phone, Email, City) VALUES
(N'Halim',   N'Mjida',   N'624723253', N'halim@gmail.com', N'Valencia'),
(N'Nadia',   N'ElMalhi', N'698765450', NULL,               N'Valencia'),
(N'Youssef', N'Haddad',  N'699736480', NULL,               N'Barcelona'),
(N'Hamid',   N'Benali',  N'673848580', NULL,               N'Malaga'),
(N'Laura',   N'Garcia',  N'612345678', NULL,               N'Torrent');
GO
SELECT * FROM Contact;
