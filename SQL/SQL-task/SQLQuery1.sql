--1) Course adinda database yaradirsiz
-- Teachers adinda table olur
-- Teachers - table-in Id,Name,Surname,Email,Age,Salary propertileri olur.
-- (Salary decimal type olmalidir). Bu tapshiriqda ashagidaki queryleri yazaqsiniz:
create database Course
use Company
create table Teachers(
id int identity(1,1),
Name nvarchar(50),
Surname nvarchar(50),
Age int,
Email varchar(50) UNIQUE,
Salary decimal
)

insert into Teachers
values
('Cebrayil','Atakisiyev',35,'cebrayil@gmail.com',1200),
('Aslan','Memmedzade',30,'aslan@mail.ru',1800),
('Ilkin','Zulfuqarli',23,'ilkin@mail.ru',2400),
('Elcan','Atasov',20,'elcan@gmail.ru',800),
('Saiq','Mahmudov',41,'saiq@gmail.com',700)

-- Yashi butun muellimlerin orta yashindan boyuk olan muellimlerin siyahisi.
select * from Teachers where Age > (select avg(Age) from Teachers)

--Maashi 1000  ve 3000 araliqinda olan muellimlerin siyahisi.
select * from Teachers where Salary between 1000 and 3000

--Emailin sonu mail.ru olan muellimlerin adi ve soyadi
select Name,Surname from Teachers where Email like '%mail.ru'

--Adi C herfi ile bashlayan muellimlerin siyahisi.
select * from Teachers where Name like 'C%'