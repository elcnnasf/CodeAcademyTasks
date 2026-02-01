CREATE DATABASE School;
USE School;
Create table Students{
ID int,
Name varchar(50),
age int
};
INSERT INTO Students (Id, Name, Age)
VALUES (1, 'Elcan', 19);
INSERT INTO Students (Id, Name, Age)
VALUES
(2, 'Elvin', 18),
(3, 'Rauf', 22);
SELECT * FROM Students;
SELECT Name, Age FROM Students;
DELETE FROM Students
WHERE Age = 18;
