CREATE DATABASE Company2;
USE Company2;
CREATE TABLE Users (
  Id INT AUTO_INCREMENT PRIMARY KEY,
  Name VARCHAR(50),
  Surname VARCHAR(50),
  Age INT,
  Email VARCHAR(100)
);
INSERT INTO Users (Name, Surname, Age, Email) VALUES
('Aysel', 'Mammadova', 19, 'aysel.m@example.com'),
('Elvin', 'Aliyev', 22, 'elvin.a@example.com'),
('Nigar', 'Huseynova', 18, 'nigar.h@example.com'),
('Rauf', 'Quliyev', 30, 'rauf.q@example.com');
SELECT * FROM Users;
SELECT * FROM Users
WHERE Age < 20;

