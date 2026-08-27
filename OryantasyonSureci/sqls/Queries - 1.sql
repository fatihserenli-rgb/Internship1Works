-- Use Northwind --Use anahtar kelimesi hangi veritabaný üzerinde çalýþýlacaðýný temsil eder.

-- >>>>>>>>>>>>>> SELECT <<<<<<<<<<<<<<<< 
-- select <kolon adý> from <tablo adý> þeklinde çalýþýr. <kolon adý> yerine * konursa o tablodaki tüm kolonlarý temsil eder.

select 5

--result penceresini gizlemek için CTRL+R tuþ kombinasyonunu kullanabilirsiniz.

select 5 as Sayi --Sayýsal veri için doðrudan deðerin kendisini verebilirsiniz. "as" "alias" anlamýnda kullanýlmaktadýr. amacý; verinin ait olduðu kolonun ismini temsil eder.

select 'Ekom Elektronik San. ve Tic. A.Þ.' as 'Þirket adý'

-- Product tablosunda bulunan bütün kolonlarý ve içerisinde bulunan verileri listeleyin.
SELECT * FROM Products

-- Çalýþanlarýn þehirlerini listeleyin
SELECT City FROM Employees

-- Çalýþanlarýn þehirlerini listeleyin ancak tekrar eden þehirler listelenmesin.
SELECT DISTINCT City FROM Employees

-- Çalýþanlar tablosunda, çalýþanlarýn ad ve soyad bilgisini tek bir kolonda listeleyin.
SELECT CONCAT(FirstName,' ', LastName) as 'Çalýþan Ýsmi' FROM Employees 

SELECT FirstName + ' ' + LastName as 'Çalýþan Ýsmi' FROM Employees 

-- Ürünleri ürün adý, fiyatý, ve stok miktarý ile listeleyin.
SELECT ProductName as 'Ürün adý', UnitPrice as 'Ürün fiyatý', UnitsInStock as 'Stoktaki adedi' FROM Products

-- Müþterilerin ID si ve ilgili kiþinin adý ve soyadýný tek bir kolonda listeleyin.
SELECT CustomerID as 'Müþteri ID', ContactName as 'Müþteri adý' FROM Customers



-- >>>>>>>>>>>>>> WHERE <<<<<<<<<<<<<<<< --Where (kriter/filtre)
/*
	Where anahtar kelimesinden sonra genelde aþaðýdaki operatörler kullanýlýr. select <kolon adý> from <tablo adý> Where ... => þeklinde tablo adýndan sonra kullanýlýr.
		= atama operatörü
		> büyüktür
		< küçüktür
		>= büyük eþittir
		<= küçük eþittir
		!= eþit deðildir.
*/

-- Ürün ID'si 1 olan kaydý listeleyin.
SELECT * FROM Products P WHERE P.ProductID = 1

-- Ürün fiyatý 30'dan büyük olanlarýn ürün adý, fiyatý ve stok miktarý bilgilerini listeleyin.
SELECT	P.ProductName AS 'Ürün adý',
		P.UnitPrice AS 'Ürün fiyatý',
		P.UnitsInStock AS 'Soktaki adedi'
		FROM Products P 
		WHERE P.UnitPrice > 30

-- Ürün fiyatý 30 olan ürün adý nedir ?
SELECT P.ProductName AS 'Ürün adý' FROM Products P WHERE P.UnitPrice = 30

-- Fiyatý 10 ile 40 arasýnda olan ürünleri listeleyin.
SELECT * FROM Products P WHERE P.UnitPrice >= 10 AND P.UnitPrice <= 40


-- Fiyatý 10 yada 40 olan ürünleri listeleyin.
SELECT * FROM Products P WHERE P.UnitPrice = 10 OR P.UnitPrice = 40
SELECT * FROM Products P WHERE P.UnitPrice IN (10,40)

-- Janet'in bilgilerini listeleyin.
SELECT * FROM Employees E WHERE E.FirstName = 'Janet'

-- Janet'in almýþ olduðu sipariþleri listeleyin.
SELECT * FROM ORDERS O JOIN Employees E ON O.EmployeeID = E.EmployeeID WHERE E.FirstName = 'Janet'

-- Fotoðraf bilgisi olmayan çalýþanlarýn listesini getirin.
SELECT * FROM Employees E WHERE E.Photo IS NULL

-- Fotoðraf bilgisi olan çalýþanlarýn listesini getirin. 
SELECT * FROM Employees E WHERE E.Photo IS NOT NULL



-- >>>>>>>>>>>>>> LIKE <<<<<<<<<<<<<<<<

-- Ürün adýnda i harfi geçen ürünleri listeleyin.
SELECT * FROM Products P WHERE P.ProductName LIKE '%i%'

-- 3. karakteri a olan ürünleri listeleyin.
SELECT * FROM Products P WHERE P.ProductName LIKE '__a%'

-- Japonca bilen personel kimdir ?
SELECT * FROM Employees E WHERE E.Notes LIKE '%Japan%'