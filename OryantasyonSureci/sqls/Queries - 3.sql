 -- MovieTheaterDB

 -- içerisine her bir tabloya 5 adet veri ekleyin.
INSERT Categories (Category)
VALUES('Korku'),
	('Belgesel'),
	('Macera'),
	('Aksiyon'),
	('Bilim Kurgu')


INSERT Movies(MovieName,[Description],Duration)
VALUES('Öd Koparan','Çok korkunç', 90),
	('Kartal', 'Kartalýn hayat serüveni', 65),
	('One Piece','En iyisi', 99999),
	('John Wick','Bir vs Milyar', 135),
	('Interstaller','Balon', 180)
	
UPDATE Movies SET MovieName = 'Kartalýn Hatatý' Where MovieName = 'Kartal'

INSERT MoviesCategories(MovieId,CategorId)
VALUES(2,4),
	(3,5),
	(4,6),
	(5,7),
	(6,8)

INSERT Saloons(Saloon,Capacity)
VALUES('A',40),
	('A',40),
	('B',58),
	('B',58),
	('B',58)

INSERT [Sessions] (Duration)
VALUES('13:00:00.0000000'),
	('14:00:00.0000000'),
	('15:00:00.0000000'),
	('16:00:00.0000000'),
	('17:00:00.0000000')

INSERT Theaters(MovieId,SessionId,WeekId,SaloonId)
VALUES(2,3,1,1),
	(3,4,1,1),
	(4,5,1,1),
	(5,6,1,1),
	(6,7,1,1)

INSERT Weeks([Week],FirstDay,LastDay)
VALUES('W34','2022-08-22','2022-08-29'),
	('W35','2022-08-30','2022-09-05'),
	('W36','2022-09-06','2022-09-13'),
	('W37','2022-09-14','2022-09-21'),
	('W38','2022-09-22','2022-09-29')
-- eklediðiniz kodlarý query olarak kaydet.



-- 5 adet where sorgusu
SELECT MovieName FROM Movies WHERE Duration < 120
SELECT * FROM Categories WHERE Category = 'Korku'
SELECT * FROM Categories C JOIN Movies M ON C.ID = M.ID WHERE C.Category = 'Belgesel'

-- 5 adet like sorgusu
-- 5 adet aggregate
SELECT SUM(M.Duration) FROM Theaters T JOIN Movies M ON M.ID = T.MovieId

-- 3 adet group by
SELECT WeekId,count(*) FROM Theaters GROUP BY WeekId
SELECT count(*) FROM [Sessions] GROUP BY Duration
SELECT C.Category, Count(*) AS [Film Adedi] FROM Movies M JOIN Categories C ON M.ID = C.ID GROUP BY C.Category
-- 3 adet order by