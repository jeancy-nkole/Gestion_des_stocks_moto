Create table PRODUITS
(
	Codepiece int primary key,
	Nompiece varchar(50),
	catpiece varchar(50),
	quantpiece varchar(50),
	prixachat varchar(50),
	prixvente varchar(50),
	Image_Piece nvarchar(Max)
)

select * from PRODUITS
