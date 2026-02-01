CREATE DATABASE Company;
USE Company;

CREATE TABLE Countries (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL
);

CREATE TABLE Cities (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL,
    CountryId INT,
    FOREIGN KEY (CountryId) REFERENCES Countries(Id)
);

CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50),
    Surname VARCHAR(50),
    Age INT,
    Salary DECIMAL(10,2),
    Position VARCHAR(50),
    CityId INT,
    IsDeleted BIT DEFAULT 0,
    FOREIGN KEY (CityId) REFERENCES Cities(Id)
);

INSERT INTO Countries (Name)
VALUES ('Azerbaijan'), ('Turkey'), ('USA');

INSERT INTO Cities (Name, CountryId)
VALUES 
('Baku', 1),
('Ganja', 1),
('Istanbul', 2),
('New York', 3);

INSERT INTO Employees (Name, Surname, Age, Salary, Position, CityId, IsDeleted)
VALUES
('Elcan', 'Atasov', 21, 2500, 'Developer', 1, 0),
('Nurlan', 'Aliyev', 30, 1800, 'Reseption', 3, 0),
('Aylin', 'Hasanova', 26, 2200, 'Manager', 4, 1),
('Samir', 'Quliyev', 40, 3000, 'Reseption', 2, 0);


SELECT e.Name,e.Surname,c.Name as City,co.Name as Country
FROM Employees e
JOIN Cities c on e.CityId=c.Id
JOIN Countries co ON c.CountryId=co.Id;

Select e.Name,co.Name as Country
From Employees e
Join Cities c ON e.CityId=c.Id
JOIN Countries co on c.CountryId=co.Id
where salary > 2000

select c.Name as City,co.Name as Country
From Cities c
Join Countries co on c.CountryId=co.Id

SELECT e.Name, e.Surname, e.Age, e.Salary, e.Position, 
       c.Name AS City, co.Name AS Country
FROM Employees e
JOIN Cities c ON e.CityId = c.Id
JOIN Countries co ON c.CountryId = co.Id
WHERE e.Position = 'Reseption';

Select e.Name,e.Surname,c.Name as City ,co.Name as Country
From Employees e
Join Cities c on e.CityId=c.Id
Join Countries co on c.CountryId=co.Id
where IsDeleted=1

