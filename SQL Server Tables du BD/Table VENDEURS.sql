Create table VENDEURS
(
	CodeVend int primary key NOT NULL check(CodeVend <> ''),
	NomVend varchar(50) check(NomVend <> ''),
	PostnomVend varchar(50),
	PrenomVend varchar(50),
	Mot_De_Passe nvarchar(10) check(Mot_De_Passe <> ''),
	SexeVend varchar(50),
	EtatCiVend varchar(50),
	AdresseVend varchar(50) NOT NULL check(AdresseVend <> ''),
	TelVend varchar(50) NOT NULL check(TelVend <> ''),
	EmailVend varchar(50) ,
	DateAdVend DateTime,
	Image_Vend nvarchar(MAX)
)

SELECT * FROM VENDEURS