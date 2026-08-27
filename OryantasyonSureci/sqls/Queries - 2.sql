--Aggregate function (toplam fonksiyonlar, gruplama fonksiyonlarý)
/*
	Aggregate fonksiyonlar select ifadesiyle beraber kullanýlan geriye tek satýr ve tek sütun sonuç döndüren fonksiyonlardýr.

	1-Count() => satýr adedini sayan fonksiyondur.
	2-Sum() => toplama iþlemi yapar.
	3-AVG() => ortalamasýný alýr.
	4-Min() => en düþük deðeri verir.
	5-Max()=> en yüksek deðeri verir.

*/

--kaç adet ürün bulunmaktadýr.
SELECT COUNT(*) as 'Ürün adedi' FROM Products

--Çalýþanlarýn yaþadýklarý þehir sayýsý?
SELECT COUNT(DISTINCT City) AS 'Þehir adedi' FROM Employees
SELECT COUNT(*) AS 'Þehir adedi' FROM Employees GROUP BY City
SELECT City, COUNT(*) AS 'Çalýþan Sayýsý' FROM Employees GROUP BY City

--ürünler tablosunda bulunan Id'lerin toplamý kaçtýr?
SELECT SUM(ProductID) FROM Products

--ürünlerin ortalama fiyatý nedir?
SELECT AVG(UnitPrice) FROM Products

--en düþük fiyatlý olan ürünün fiyatý nedir?
SELECT MIN(UnitPrice) FROM Products

--en yüksek fiyatlý ürünün fiyatý nedir?
SELECT MAX(UnitPrice) FROM Products

--þuana kadarki net ciroyu hesaplayýn.
SELECT SUM(Quantity * UnitPrice) as 'Ciro' FROM [Order Details]


/*
    Group By

	Group by komutu tablodaki ortak verilerin gruplanarak dönmesini saðlar. Group by kullanýmýndan önce gruplanacak olan alanlar belirlenip daha sonra o alanlara göre bir select sorgusu gerçekleþtirilir.
*/

--hangi kategoride kaç adet ürün vardýr?
SELECT CategoryID, COUNT(*) AS 'Ürün adedi' FROM Products GROUP BY CategoryID

--Not=> Aggregate function haricinda kalan bütün kolonlar group by içerisinde kullanýlýr.
--ülkelere göre çalýþan sayýsýný listeleyin
SELECT E.Country AS 'Ülke', COUNT(*) FROM Employees E GROUP BY E.Country

--Stokta hangi kategoriden toplam ne kadarlýk ürün vardýr?
SELECT P.CategoryID, COUNT(*) AS 'Ürün adedi' FROM Products P GROUP BY P.CategoryID


/*
	Order by


	Order by komutu sorgu sonucunu sýralamak için kullanýlan komuttur. Order by komutu tablodaki belirtilen alan veya alanlara göre sonucu bize sýralý olarak getirir. order by komutu ile beraber artan veya azalan þekilde sýralama yapmak mümkündür.

		ascending => artan sýralama
		descending=> azalan sýralama
*/

--hangi kategoride kaç adet ürün vardýr? Ürün adetine göre azdan çok'a doðru sýralayýn.
SELECT P.CategoryID, COUNT(*) AS 'Ürün Adedi' FROM Products P GROUP BY P.CategoryID ORDER BY COUNT(*) ASC

--Ünvaný Mr. veya Dr. olanlarý isimlerine göre çoktan az'a doðru sýralayýn.
SELECT E.FirstName + ' ' + E.LastName AS 'Ýsim' ,E.TitleOfCourtesy
	FROM Employees E 
	WHERE E.TitleOfCourtesy LIKE 'Mr.%' OR E.TitleOfCourtesy LIKE 'Dr.%' 
	ORDER BY E.FirstName DESC

--Çalýþanlarýn yaþlarýný listeleyin. Yaþlarýný azdan çok'a doðru sýralayýn.
SELECT 
	FirstName + ' ' + LastName AS [Ýsim], 
	YEAR(GETDATE()) - YEAR(BirthDate) AS 'Çalýþan Yaþlarý' 
	FROM Employees 
	ORDER BY [Çalýþan Yaþlarý] ASC
--1948 yýlýnda doðan personeller kimlerdir?
SELECT 
	FirstName + ' ' + LastName AS 'Ýsim',
	BirthDate AS [Doðum Tarihi]
	FROM Employees
	WHERE YEAR(Birthdate) = 1948

--1948,1955 ve 1960 yýllarýnda doðanlarý yýl'a göre artan sýralama ile listeleyin.
SELECT 
	FirstName + ' ' + LastName AS 'Ýsim',
	BirthDate AS [Doðum Tarihi]
	FROM Employees
	WHERE YEAR(Birthdate) = 1948 OR YEAR(Birthdate) = 1955 OR YEAR(Birthdate) = 1960
	ORDER BY YEAR(BirthDate) ASC 

--çalýþanlarýn ortalama yaþý nedir?
SELECT
	AVG(YEAR(GETDATE()) - YEAR(BirthDate)) AS [Ortalama Yaþ]
	FROM Employees

--DML
	--Select (Bu zaman kadarki sorgular bu komut ile yapýldý.)
	--insert
	--update
	--delete



/*
	ProductName: armut
	categoryId: 1
	supplierId: 1
	unitprice: 20
	unitInStock: 500

	-----------------------

	ProductName: elma
	categoryId: 2
	supplierId: 2
	unitprice: 25
	unitInStock: 200

	yukarýdaki belirtilen deðerleri ürünler tablosuna ekleyiniz.
*/

INSERT
	Products(ProductName,
			categoryId,
			supplierId,
			Unitprice,
			UnitsInStock)
	Values

	('elma',2,2,25,200),
	('armut',1, 1, 20, 500)


/*

	SYNTAX
	I.Yol
	insert into <tablo adý>(<kolon adý>) values(<deðer>)  => Belirtilen kolonlar için eklenecek deðerleri alýr ve ekler

	II.Yol
	insert <tablo adý> values (deðerler) => kolon belirtilmediði için tüm kolonlar için sýrasýyla deðer verilmesi gerekir. Boþ verilmek istenirse null kullanýlabilir.

*/


	-- Eklediðiniz ürünleri listeleyin.
SELECT * FROM Products P WHERE P.ProductName = 'elma' OR P.ProductName = 'armut'

SELECT TOP(2) * FROM Products ORDER BY ProductID DESC 


/*
	 UPDATE
	
	SYNTAX
	update <tablo adý> set <kolon adý> = <value>  => update komutundan sonra tablo adý ve set edilecek olon adlarý yazýlýr. Set edilecek deðer verilir. Daha sonra isteðe filtre uygulanabilir.
*/

	-- Armut olarak eklediðiniz ürünü çilek olarak güncelleyin.
UPDATE
	Products
	SET ProductName = 'Çilek'
	WHERE ProductName = 'Armut'
	-- Güncellediðiniz ürünü listeleyin.
SELECT * FROM Products WHERE ProductName = 'Çilek'

/*

	DELETE

	delete from <tablo adý>  => delete komutunda sonra tablo adý yazýlýr. Daha sonra isteðe baðlý filtre uygulanabilir.

	
*/

-- Güncellediðiniz ismi çilek olan ürünü silin.
DELETE FROM Products WHERE ProductName = 'Çilek'

-- Ýsmi chai olan ürünü silin.
DELETE FROM Products WHERE ProductName = 'Chai'

SELECT ProductID FROM Products WHERE ProductName = 'Chai'
SELECT * FROM [Order Details] WHERE ProductID = 1
SELECT * FROM Orders Where OrderID = 10285

INSERT Orders(CustomerID)
VALUES(NULL);

INSERT [Order Details](OrderID, ProductID)
VALUES(10248,78)

DELETE FROM Products WHERE ProductID = 79


