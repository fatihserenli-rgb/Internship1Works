/*
	Subquery (Alt sorgu)

	İç içe kullanılan sorgulardır. Bir sorgu kümesi içerisinde dilediğimiz kadar alt sorgu kullanabiliriz. Burada unutmamamiz gereken islem öncelikli olarak
	en içeride kalan sorgudan başlayarak sonuçların döndürülmesidir.

	Not: Alt sorgudan dönecek olan kolon adedi bir olmalıdır.

*/


-- ortalama fiyatın altında olan ürünleri listeleyin
SELECT * FROM Products where UnitPrice < (SELECT AVG(UnitPrice) From Products)
	

-- Ürünler tablosunda ürün adı, fiyatı, adedi, tedarikçi şirket adı ve kategori adını listeleyen sorgu.
SELECT 
    P.ProductName AS [Ürün Adı], 
    P.UnitPrice AS [Fiyatı], 
    P.UnitsInStock AS [Adedi], 

    (SELECT S.CompanyName 
     FROM Suppliers S 
     WHERE S.SupplierID = P.SupplierID) AS [Tedarikçi Şirket Adı], 
    
    (SELECT C.CategoryName 
     FROM Categories C 
     WHERE C.CategoryID = P.CategoryID) AS [Kategori Adı]

	 FROM Products P

-- Satışlar tablosunu müşteri şirket adı, personel adı ve soyadı, nakliyeci şirket adı ile birlikte sipariş numaralarını listeleyin.
SELECT
	O.OrderID AS [Sipariş Numarası],
	(SELECT C.ContactName FROM Customers C WHERE C.CustomerID = O.CustomerID) AS [Müşteri Adı],
	(SELECT C.CompanyName FROM Customers C WHERE C.CustomerID = O.CustomerID) AS [Müşteri Şirket Adı],
	(SELECT E.FirstName + ' ' + E.LastName FROM Employees E WHERE E.EmployeeID = O.EmployeeID) AS [Personel Adı Soyadı],
	(SELECT Sh.CompanyName FROM Shippers Sh WHERE Sh.ShipperID = O.ShipVia) AS [Nakliyeci Şirket Adı]
FROM Orders O;

-- ürün adı ile birlikte o ürünün toplam satış adet bilgisini listeleyin.
SELECT
	P.ProductName,
	(SELECT SUM(O.Quantity) FROM [Order Details] O WHERE O.ProductID = P.ProductID) AS [Satış Adedi]
	FROM Products P

-- Adı Steven olan personelin yapmış olduğu satışları listeleyin.
SELECT E.FirstName AS [Personel Adı], O.* FROM Orders O JOIN Employees E ON O.EmployeeID = E.EmployeeID WHERE E.FirstName = 'Steven'

SELECT *
FROM Orders O
WHERE O.EmployeeID IN (
    SELECT E.EmployeeID 
    FROM Employees E 
    WHERE E.FirstName = 'Steven'
);
-- Personel adı steven olan ve kargo firması 'federal Shipping' olan satışları listeleyin.
SELECT *
	FROM Orders O
	WHERE 
	O.EmployeeID IN (SELECT E.EmployeeID FROM Employees E WHERE E.FirstName = 'Steven') 
	AND 
	O.ShipVia IN (SELECT S.ShipperID FROM Shippers S WHERE S.CompanyName = 'federal Shipping')

--Adı Steven olan personelin yapmış olduğu satışları listeleyin. orderID ve customerID ve employee firstname de olsun
SELECT
	(SELECT E.FirstName FROM Employees E WHERE E.EmployeeID = O.EmployeeID) AS [Personel Adı],
	O.*
	FROM Orders O
	WHERE 
	O.EmployeeID IN (SELECT E.EmployeeID FROM Employees E WHERE E.FirstName = 'Steven')



-- Having

/*
	sorgu sonucu gelen sonuç kümesi içerisinde aggregate fonksiyonlarına bağlı olacak şekilde bir filtreleme
	yapılacaksa where komutu yerine HAVING komutu kullanılmalıdır. Bu sayede aggregate fonk. da filtrekeme işlemlerine dahil edilir.

*/

-- her bir siparişteki toplam ürün sayısı 100'den az olanları listeleyin.
SELECT
	O.OrderID,
	SUM(O.Quantity)
	FROM [Order Details] O
	GROUP BY O.OrderID
	HAVING SUM(O.Quantity) < 100

-- Stokta hangi kategoriden toplam ne kadarlık ürün vardır ? 10000'den çok olanları listeleyin.
SELECT
	(SELECT C.CategoryName FROM Categories C WHERE C.CategoryID = P.CategoryID) AS [Kategori Adı],
	SUM(P.UnitsInStock * P.UnitPrice) AS [Toplam Adet]
	FROM Products P 
	GROUP BY P.CategoryID
	HAVING SUM(P.UnitsInStock * P.UnitPrice) > 10000

SELECT 
    C.CategoryName AS [Kategori Adı], 
    SUM(P.UnitPrice * P.UnitsInStock) AS [Toplam Stok Değeri]
	FROM Products P
	JOIN Categories C ON P.CategoryID = C.CategoryID
	GROUP BY C.CategoryName
	HAVING SUM(P.UnitPrice * P.UnitsInStock) > 10000;

-- Hangi personel hangi müşteriye kaç adet satış yapmıştır ? 2 satıştan büyük olanları listeleyin
SELECT
	(SELECT E.FirstName + ' ' + E.LastName FROM Employees E WHERE E.EmployeeID = O.EmployeeID) AS [Personel Adı],
	(SELECT C.ContactName FROM Customers C WHERE C.CustomerID = O.CustomerID) AS [Müşteri Adı],
	COUNT(*) AS [Satış Adedi]
	FROM Orders O
	GROUP BY O.EmployeeID,O.CustomerID
	HAVING COUNT(*) > 2
	

--join
/*
select 
<tabloadı>.<kolonadı>
<tablo2adı>.<kolonadı>
from <tabloadı>
inner join <tablo2adı> on <tabloadı.kolonadı>=<tablo2adı.kolonadı>

--inner join= null olmayan değerler teslim edilir.
--outer join=
	--left = dersek sağdakinin null olmayan değerleri teslim edilir.
	--right= dersek soldakinin null olmayan değerleri teslim edilir.

*/


-- çalışanların almış oldukları siparişleri sipariş id si ve çalışan adı ile listeleyin.
SELECT O.OrderID, E.FirstName + ' ' + E.LastName FROM Employees E JOIN Orders O ON E.EmployeeID = O.EmployeeID

-- kategori adı, tedarikçi firma adı ve ürün adını getiren sorguyu yazınız.
SELECT 
    C.CategoryName AS [Kategori Adı],
    S.CompanyName AS [Tedarikçi Firma],
    P.ProductName AS [Ürün Adı]
	FROM Products P
	LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
	LEFT JOIN Suppliers S ON P.SupplierID = S.SupplierID

-- kargo bedeli 50'nin üzerinde olan ve o kargoyu taþýyan þirket adý ile birlikte sipariþleri listeleyin.
SELECT
	O.OrderID,
	O.Freight,
	S.CompanyName
	FROM Orders O
	JOIN Shippers S ON O.ShipVia = S.ShipperID
	WHERE O.Freight > 50
/*
 United package tarafından taşınmış ve nancy üzerine kayıtlı olan siparişlerin
çalışan id si
çalışan adı
kargo şirket adı
sipariş id si 
sipariş tarihi 
kargo ücretini getiren sorguyu yazınız
*/
SELECT
	E.EmployeeID,
	E.FirstName + ' ' + E.LastName AS [Personel Adı],
	S.CompanyName AS [kargo şirket adı],
	O.OrderID,
	O.OrderDate AS [sipariş tarihi]
	FROM Orders O
	JOIN Employees E ON O.EmployeeID = E.EmployeeID
	JOIN Shippers S ON S.ShipperID = O.ShipVia
	WHERE E.FirstName = 'Nancy' AND S.CompanyName = 'United package'

--Hangi müşteriye toplam ne kadar ürün satılmıştır ?
SELECT
	C.ContactName AS [Müşteri Adı],
	SUM(OD.Quantity) AS [Yaptığı toplam sipariş adedi]
	FROM Customers C
	JOIN Orders O ON C.CustomerID = O.CustomerID
	JOIN [Order Details] OD ON OD.OrderID = O.OrderID
	GROUP BY C.ContactName, C.CustomerID
	

--En çok ürün alınan tedarikçiyi (şirket adı) almış olunan ürün miktarına göre listeleyin.
SELECT
	S.CompanyName AS [Şirket Adı],
	P.ProductName AS [Ürün Adı],
	SUM(P.UnitsInStock + OD.Quantity) AS [Toplam Tedarik Sayısı],
	SUM(P.UnitsInStock) AS [Stokta bulunan Adet],
	SUM(OD.Quantity) AS [Sipariş Edilen Adet]
	FROM Products P
	JOIN Suppliers S ON P.SupplierID = S.SupplierID
	JOIN [Order Details] OD ON P.ProductID = OD.ProductID
	GROUP BY S.CompanyName, P.ProductName
	ORDER BY SUM(P.UnitsInStock + OD.Quantity) DESC

--Hangi ülkere ne kadarlık satış yapılmıştır. ülke adı ve ne gelir ?
SELECT
	O.ShipCountry AS [Ülke Adı],
	SUM(OD.Quantity) AS [Toplam Sipariş Adedi],
	SUM(OD.UnitPrice * OD.Quantity) AS [Toplam Gelir]
	FROM Orders O
	JOIN [Order Details] OD ON O.OrderID = OD.OrderID
	GROUP BY O.ShipCountry

--stokta 30 dan fazla olan ürünleri ve tedarikçisi exotic olan sipariþleri gösterin ?
SELECT
	P.ProductName AS [Ürün Adı],
	P.UnitsInStock AS [Stoktaki Adet],
	S.CompanyName AS [Tedarikçi Firma],
	OD.*
	FROM Products P
	JOIN Suppliers S ON P.SupplierID = S.SupplierID
	JOIN [Order Details] OD ON OD.ProductID = P.ProductID
	WHERE P.UnitsInStock > 30 
	AND S.CompanyName LIKE '%Exotic%'

	SELECT
	P.ProductName AS [Ürün Adı],
	MAX(P.UnitsInStock) AS [Stoktaki Adet], -- Veya P.UnitsInStock (grupta tek olduğu için)
	S.CompanyName AS [Tedarikçi Firma],
	SUM(OD.Quantity) AS [Toplam Satış Adedi]
FROM Products P
JOIN Suppliers S ON P.SupplierID = S.SupplierID
JOIN [Order Details] OD ON OD.ProductID = P.ProductID
WHERE P.UnitsInStock > 30 
  AND S.CompanyName LIKE '%Exotic%'
GROUP BY P.ProductID, P.ProductName, S.CompanyName

--Hangi personel, hangi kategoriden toplamda kaç adet ürün satışı yapmıştır ?
SELECT
	E.FirstName + ' ' + E.LastName AS [Personel Adı],
	C.CategoryName AS [Kategori Adı],
	SUM(OD.Quantity) AS [Satış Adedi]
	FROM Employees E
	JOIN Orders O ON E.EmployeeID = O.EmployeeID
	JOIN [Order Details] OD ON OD.OrderID = O.OrderID
	JOIN Products P ON P.ProductID = OD.ProductID
	JOIN Categories C ON P.CategoryID = C.CategoryID
	GROUP BY E.FirstName,E.LastName,C.CategoryName

--Hangi personel hangi personel'e bağlıdır ? 1. kolon Çalışan 2. kolon Müdür yazacak şekilde isimleri getirin.
SELECT
	E1.FirstName + ' ' + E1.LastName AS [Personel Adı],
	(SELECT E2.FirstName + ' ' + E2.LastName FROM Employees E2 WHERE E1.ReportsTo = E2.EmployeeID) AS [Müdür Adı]
	FROM Employees E1

SELECT (E1.FirstName + ' ' + E1.LastName) AS [Çalışan], E2.FirstName + ' ' + E2.LastName FROM Employees E1 JOIN Employees E2 ON E1.ReportsTo = E2.EmployeeID
--outher join
	--left outer join

	--Hangi çalışanların mudurleri yoktur ? 
SELECT
	E1.FirstName + ' ' + E1.LastName AS [Çalışan],
	E2.FirstName + ' ' + E2.LastName AS [Müdür]
	FROM Employees E1
	LEFT JOIN Employees E2 ON E1.ReportsTo = E2.EmployeeID
	WHERE E1.ReportsTo IS NULL
	--right outher join
	-- Hangi çalışanların alt çalışanları yoktur ?
SELECT
	E1.FirstName + ' ' + E1.LastName AS [Çalışan]
	FROM Employees E1
	WHERE E1.EmployeeID NOT IN (SELECT E2.EmployeeID FROM Employees E2 WHERE E2.EmployeeID = E1.ReportsTo)

	SELECT
	E2.FirstName + ' ' + E2.LastName AS [Müdürü olmayan çalışanlar]
	FROM Employees E1
	RIGHT JOIN Employees E2 ON E1.ReportsTo = E2.EmployeeID
	WHERE E1.EmployeeID IS NULL
	--cross join
	-- Aynı sorguyu cross ile yapınız.