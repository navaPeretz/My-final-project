
CREATE DATABASE TripDB
go

use TripDB

--Trip type
CREATE TABLE TypeTrip(
Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
NameType nvarchar (50) NOT NULL,
)

--USERS
CREATE TABLE Users(
Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
LastName nvarchar (20) NOT NULL,
FirstName nvarchar (20) NOT NULL,
Phone nvarchar (20) NOT NULL,
Email nvarchar(50) NOT NULL,
Password nvarchar(50) NOT NULL,
FirstHelp nvarchar(5) NOT NULL
)

--TRIPS
CREATE TABLE Trips(
Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
Destination nvarchar(50) NOT NULL,
IdType int FOREIGN KEY REFERENCES TypeTrip(Id) NOT NULL,
Date date NOT NULL,
HourExite time NOT NULL,
LongOfTrip float NOT NULL,
NumEmptyPlace int NOT NULL,
Price float NOT NULL,
Picture nvarchar(100)
)

--invent place
CREATE TABLE Inventions(
Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
IdUser int FOREIGN KEY REFERENCES Users(Id) NOT NULL,
DateInvent date NOT NULL,
HourInvent time NOT NULL,
IdTrip int FOREIGN KEY REFERENCES TypeTrip(Id) NOT NULL,
NumPlace int NOT NULL
)