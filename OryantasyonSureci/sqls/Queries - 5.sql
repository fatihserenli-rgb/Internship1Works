--DDL
--CREATE
--ALTER
--DROP

--database
Create database Deneme
go
use Deneme
go




CREATE TABLE Roles(
	RoleID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	RoleName NVARCHAR(50),
)

Create table Authorities(
	AuthorityID int not null primary key identity(1,1),
	AuthorityName nvarchar(50) not null,
)

create table RoleAuthoroties(
	RoleID int Not null foreign key references Roles(RoleID),
	AuthorityID int not null foreign key references Authorities(AuthorityID)
)

CREATE TABLE Users(
	UserID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	RoleID INT NOT NULL Foreign Key REFERENCES Roles(RoleID),
	UserName NVARCHAR(50) NOT NULL,
	Password NVARCHAR(50) NOT NULL
)

insert Roles(RoleName)
values ('SuperAdmin'), ('Admin'), ('Member'), ('Foreigner')

insert Authorities(AuthorityName)
values ('Adding'), ('Deleting'), ('Viewing'), ('Updating')

insert RoleAuthoroties
values (1,1),(1,2),(1,3),(1,4),
		(2,3),(2,4),
		(3,4)

insert Users(RoleID,UserName,[Password])
values (1,'üst düzey yetkili','üst düzey yetkili'),
		(2,'yetkili','yetkili'),
		(3,'üye','üye'),
		(4,'yabancý','yabancý')

CREATE DATABASE InstagramDB
go
use InstagramDB
go

/*
create database InstagramDB
go
use InstagramDB
go

*/

--table
--Users
/*
CREATE TABLE Users(
	UserID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	AccCreateDate DATE NOT NULL DEFAULT GETDATE(),
	AccDeleteDate DATE DEFAULT NULL
)*/

/*
create table Users(
ID int not null primary key identity(1,1),
Username nvarchar(50) not null,
Password nvarchar(50) not null
)
*/


--insert Users
/*
INSERT Users(AccDeleteDate)
VALUES (NULL),(NULL),(NULL),(NULL),(NULL)
*/
/*
insert Users values ('umut','1234'),('furkan','1234'),('arya','1234'),('sýla','1234'),('kaan','1234')
*/


--UserProfiles
/*
CREATE TABLE UserProfiles(
	UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
	FirstName NVARCHAR(50) NOT NULL,
	LastName NVARCHAR(50) NOT NULL,
	Age INT,
	MailAdress NVARCHAR(100),
	Gender NVARCHAR(7)
)
*/
/*
create table UserProfiles(
ID int not null primary key foreign key references Users(ID),
Firstname nvarchar(50),
Lastname nvarchar(50),
Birthdate date,

)
*/

--insert userprofiles.
INSERT INTO UserProfiles (UserID, FirstName, LastName, Age, MailAdress, Gender)
VALUES
	(1,'isim1','soyad1',20,'A.gmail.com','Male'),
	(2,'isim2','soyad2',33,'B.gmail.com','Female'),
	(3,'isim3','soyad3',25,'C.gmail.com','Male'),
	(4,'isim4','soyad4',55,'D.gmail.com','Female'),
	(5,'isim5','soyad5',15,'E.gmail.com','Male')


/*
insert UserProfiles values(1,'Umut','Yýlbaþ','01.01.1990'),(2,'Furkan','xxxx','01.01.1990'),(3,'Arya','xxxx','01.01.1990'),(4,'Sýla','xxxx','01.01.1990'),(5,'Kaan','xxxx','01.01.1990')
*/
--Photos
CREATE TABLE Photos(
	PhotoID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	UserID INT NOT NULL FOREIGN KEY REFERENCES Users(UserID),
	ShareDate DATE NOT NULL DEFAULT GETDATE(),
	DeleteDate DATE DEFAULT NULL
)


/*
create table Photos(
ID int primary key identity(1,1),
UserId int not null foreign key references Users(ID),
PhotoTitle nvarchar(250) not null,
PhotoPath nvarchar(250) not null,
Description nvarchar(500) not null,
CreatedDate datetime
)
*/
--Insert Photos
INSERT Photos(UserID)
VALUES (3),(5),(3),(3),(2),(1),(5),(1),(4)

/*
insert Photos values (1,'hava yaðmurlu','C:\Users\Desktop\yagmurlu_bir_gun.jpg','tam bir bahar havasý','02.02.2022'),(2,'sahilde','C:\Users\Desktop\sahil.jpg','hey gidi istanbul','02.02.2022')
*/


--PhotoComments
CREATE TABLE PhotoComments(
	PhotoID INT FOREIGN KEY REFERENCES Photos(PhotoID),
	UserID INT FOREIGN KEY REFERENCES Users(UserID),
	Comment NVARCHAR(1000) NOT NULL,
	CommentDate DATE NOT NULL DEFAULT GETDATE(),
	DeleteDate DATE DEFAULT NULL
)
/*
create table PhotoComments(
ID int primary key identity(1,1),
UserId int not null foreign key references Users(ID),
PhotoId int not null foreign key references Photos(ID),
Comment nvarchar(500),
CreatedDate datetime default getdate()
)
*/

--Insert photocomments
INSERT PhotoComments(PhotoID,UserID,Comment)
VALUES (3,1,'1 numaralý kisinin 3 numaralý photaya ilk yorumu'),
	(3,1,'1 numaralý kisinin 3 numaralý photaya ikinci yorumu'),
	(3,2,'2 numaralý kisinin 3 numaralý photaya ilk yorumu'),
	(3,1,'1 numaralý kisinin 3 numaralý photaya üçüncü yorumu'),
	(5,5,'5 numaralý kisinin 5 numaralý photaya ilk yorumu'),
	(5,3,'3 numaralý kisinin 5 numaralý photaya ilk yorumu'),
	(5,4,'4 numaralý kisinin 5 numaralý photaya ilk yorumu'),
	(5,3,'3 numaralý kisinin 5 numaralý photaya ikinci yorumu'),
	(5,2,'2 numaralý kisinin 5 numaralý photaya ilk yorumu')
/*
insert PhotoComments values (3,1,'evet ya hava kapalý','02.02.2022'),(4,2,'dikkat et rüzgar uçurmasýn','02.02.2022')
*/


select * from Users

select * from UserProfiles

--2 nolu kullacýnýn kullanýcý detaylarýný listeleyin.
select * from UserProfiles where UserID=2

--kullanýcý adý arya olanýn kullanýcý detaylarýný listeleyin.
select * from Users u inner join UserProfiles up on u.UserID = UP.UserID where up.FirstName='isim5'

--Fotoðraflara kimler yorum yapmýþ? ad, soyad ve kullanýcý adý ile birlikte listeleyin.
SELECT
	P.PhotoID,
	UP.FirstName + ' ' + UP.LastName AS [Ýsim],
	PC.Comment AS [Yapýlan Yorum]
	FROM Photos P
	JOIN PhotoComments PC ON P.PhotoID = PC.PhotoID
	JOIN Users U on U.UserID = PC.UserID
	JOIN UserProfiles UP ON U.UserID = UP.UserID
	ORDER BY P.PhotoID,(UP.FirstName+ ' ' + UP.LastName) ASC
/*select up.Firstname,up.Lastname,u.Username,p.PhotoTitle,pc.Comment from PhotoComments pc 
join UserProfiles up on up.ID=pc.UserId
join Users u on u.ID=up.ID
join Photos p on p.ID=pc.PhotoId*/


--ALTER
ALTER TABLE Users
	ADD
		UserName NVARCHAR(50) NOT NULL DEFAULT '',
		UserPassword NVARCHAR(50) NOT NULL DEFAULT ''


/*
alter table UserProfiles 
add Email nvarchar(150) --Sonradan tabloya bir kolon ekleme.
*/
--DROP

CREATE TABLE TestTable(ID int primary key)

DROP TABLE TestTable

--drop column
ALTER TABLE UserProfiles
ADD	TESTCOLUMN INT

ALTER TABLE UserProfiles
DROP COLUMN TESTCOLUMN -- Kolonu tablodan silme.

--drop database InstagramDB  => Database'i silme.
