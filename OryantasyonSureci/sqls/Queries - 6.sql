/*
VIEW

SQL server ortamýnda sanal tablo olarak kullanýlan gerçek tablolardan veriyi alarak özetleyen tablolardýr. Anl?k olarak de?il kalýcý olarak saklanan sql server objesidir.

*/


-- Categories tablosunda bulunan ID ve ad kolonlarý kapsayan bir view oluþturun.
CREATE VIEW VW_Category_ID_AND_NAME
AS
SELECT C.CategoryID,C.CategoryName FROM Categories C

SELECT * FROM VW_Category_ID_AND_NAME
/*
create view Kategoriler -- DDL'de olan create komutu ile view oluþtur ve isim ver.
as -- As ifadesinden sonra View içerisinde çalýþacak olan sorguyu yaz.
select CategoryID,CategoryName from Categories

select * from Kategoriler -- Artýk sorguyu sürekli yazmaya gerek yok. Bu view caðýrýlarak ayný iþlem yapýlmýþ olacak.
*/
-- View güncelleme

ALTER VIEW VW_Category_ID_AND_NAME AS
SELECT * FROM Categories

SELECT * FROM VW_Category_ID_AND_NAME

/*
alter view kategoriler
as
select CategoryID,CategoryName,Description from Categories
*/
--View Silme
DROP VIEW VW_Category_ID_AND_NAME
/*
drop view kategoriler
*/

------------------------------------------------------------------------------------------------------------------------------------------

--bir sipariþin hangi çalýþan tarafýndan hangi müþteriye hangi kategorideki üründen hangi fiyattan kaç adet satýldýðýný listeleyin. SatisRaporu adý altýnda bir view içerisime sorgunuzu yazýn.
DROP VIEW VW_SatisRaporu
CREATE VIEW VW_SatisRaporu AS
SELECT
	O.OrderID AS [Sipariþ ID],
	C.CategoryName AS [Kategori Adý],
	E.FirstName + '' + E.LastName AS [Çalýþan Adý],
	Cu.ContactName AS [Müþteri Adý],
	OD.UnitPrice AS [Birim Fiyatý],
	OD.Quantity AS [Satýþ Adedi]
	FROM Orders O
	JOIN Employees E ON E.EmployeeID = O.EmployeeID
	JOIN [Order Details] OD ON OD.OrderID = O.OrderID
	JOIN Products P ON P.ProductID = OD.ProductID
	JOIN Categories C ON C.CategoryID = P.CategoryID
	JOIN Customers Cu ON Cu.CustomerID = O.CustomerID



-- Hazýrladýðýnýz view ile raporu listeleyin.

SELECT * FROM VW_SatisRaporu
-- Rapor içerisinde birim fiyatý 15'ten yüksek olan sipariþleri listeleyin.
SELECT * FROM VW_SatisRaporu WHERE [Birim Fiyatý] > 15


/*
create view Çalýþanlar
as
select EmployeeID,FirstName,LastName,Title,City from Employees

select * from Çalýþanlar

insert Çalýþanlar values ('Enes','Serenli','IT Representative','Ýstanbul') --View'e data eklemesi yapýlabilir.

update Çalýþanlar set Title='Developer' Where EmployeeID=10 --View'de data güncellemesi yapýlabilir.
*/


/*
alter view çalýþanlar
as
select EmployeeID,FirstName,LastName,Title,City from Employees where City='Ýstanbul'

insert Çalýþanlar values ('Onur','Doðru','IT Representative','Ankara')
*/
--with encryption 
--View'i oluþturan kodlarýn baþkalarý tarafýndan görüntülenmesini istemiyorsak bu kodlarý with encryption komutu ile þifreleyebilir.
/*
alter view çalýþanlar
	with encryption 
		as
			select EmployeeID,FirstName,LastName,Title,City from Employees where City='Ýstanbul' 
Þifrelemeyi kaldýrmak istersen with encryption kýsmýný buradan silmemiz gerekiyor. Ancak sorgu tamamen ayný olmalý. 
Eðer sorgunun bir kopyasýný saklamamýþsan, tekrar ayný sorguyu yazmadýðýn sürece þifreyi hiçbir zaman kaldýramazsýn.

--With check option
--Insert iþlemi gerçekleþtirirken 'with check option' komutu ile beraber city alanýnýn varsayýlan deðerini 'Ýstanbul' olmak zorunda olduðunu belirtmiþ olduk.
--Yani belirtilen kurala göre veri ekleme iþlemini gerçekleþtirir.
alter view çalýþanlar
as
select EmployeeID,FirstName,LastName,Title,City from Employees where City='Ýstanbul' with check option --bu bize sadece belirlenen kriterde veri giriþi yapmamýzý saðlar.

insert Çalýþanlar values ('Aslý','Yýlmaz','IT Representative','Bursa') -- Hata verecek istanbul koþulunu saðlamýyor.

*/
/*
--WITH SCHEMABINDING
*Normal þartlarda, bir View'un baðýmlý olduðu tablodaki bir sütunu siler veya deðiþtirirsen, View bozulur ama SQL Server bunu silme anýnda engellemez. View ý oluþtururken WITH SCHEMABINDING kullanarak oluþturursak SQL Server bu view silinmediði sürece baðlý olduðu tablonun baðlý olduðu kolonlarýnýn silinmesine veya yapýsýnýn deðiþtirilmesine izin vermez.

*Kullanýrken baðlý olacaðý Tablo adlarý mutlaka þema adýyla yazýlmalýdýr (dbo.Personel gibi).
*WITH SCHEMABINDING kullandýðýmýz bir view da SELECT * kullanýlamaz, sütun adlarý tek tek açýkça yazýlmalýdýr.
*Örnek kullaným:
CREATE VIEW vw_GuvenliPersonel
WITH SCHEMABINDING
AS
SELECT 
    PersonelID,
    Ad,
    Soyad,
    Departman
FROM dbo.Personel;

*Sonuç: Biri gelip Personel tablosundan Ad sütununu silmeye çalýþýrsa SQL Server hata verir ve iþlemi engeller.

--Indexed View
*milyonlarca satýrlýk tablolarda karmaþýk JOIN ve hesaplamalar içeren bir View her çaðrýldýðýnda sistemi ciddi þekilde yorabilir. çünkü her seferinde tüm veriyi diskten baþtan çeker ve join ile istenilen kýsýmlarý birleþtirir. Indexed View kullanmak bu sorunu çözmeyi amaçlar. Birleþtirilmiþ sonucu diskte ayrý bir þekilde depolar. Bu þekilde o sadece view ý ilgilendiren verileri tek seferde birleþtirme iþlemine de gerek kalmadan diskten çeker.gerçek tabloda bir veri deðiþtiðinde SQL Server arka planda View'un diskteki verisini de otomatik günceller.
*Indexed View olarak oluþturacaðýmýz bir View mutlaka WITH SCHEMABINDING ile yazýlmalýdýr(zorunlu). dolayýsýyla WITH SCHEMABINDING için gerçerli olan tüm kurallar bunun için de geçerlidir.
*Ýlk indeks mutlaka bir Unique Clustered Index olmak zorundadýr.

*Örnek kullaným:
-- 1. Þema baðlamalý View oluþturulur
CREATE VIEW vw_SatisOzet
WITH SCHEMABINDING
AS
SELECT 
    UrunID,
    COUNT_BIG(*) AS ToplamSatisAdedi, -- Group By varsa COUNT_BIG zorunludur
    SUM(Tutar) AS ToplamCiro
FROM dbo.Satislar
GROUP BY UrunID;

-- 2. View üzerine fiziksel indeks eklenir (Ýþte bu an veri diske yazýlýr)
CREATE UNIQUE CLUSTERED INDEX IX_vw_SatisOzet_UrunID
ON vw_SatisOzet(UrunID);

*Sürekli INSERT/UPDATE alan sistemlerde önerilmez. Çünkü alt tabloya her veri girdiðinde SQL Server diskteki View indeksini de güncellemek zorunda kalýr ve yazma performansýný düþürür. Ama deðiþikliðin az, okumanýn çok olduðu ve veri miktarýnýn da çok olduðu sistemlerde performansa etkisi çok iyidir.
*/
