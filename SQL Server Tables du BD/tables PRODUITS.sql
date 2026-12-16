Create table PRODUITS
(
	CodePiece int primary key,
	NomPiece varchar(50) check(NomPiece <> ''),
	CatPiece varchar(50) check(CatPiece <> ''),
	QuantPiece int check(QuantPiece <> ''),
	PrixAchat varchar(50) check(PrixAchat <> ''),
	PrixVente varchar(50) check(PrixVente <> ''),
	Image_Piece varchar(MAX)
)

select * from PRODUITS