Create table VENTES
(	
	id_Vente int primary key identity(1,1),
	Code_Vente varchar(10),

	Code_Vend int NOT NULL check(Code_Vend <> ''),
	NOM_Vend varchar(15) NOT NULL check(Nom_Vend <> ''),

	Code_Cli varchar(10) NOT NULL check(Code_Cli <> ''),
	Nom_Cli varchar(35) NOT NULL check(Nom_Cli <> ''),
	Tel_Cli varchar(15),
	Adresse_Cli varchar(50) NOT NULL check(Adresse_Cli <> ''),

	Nom_Piece varchar(35) NOT NULL check(Nom_Piece <> ''),
	Cat_Piece varchar(20),
	Stock_Piece varchar(25),
	Prix_Unit varchar(25),

	Quant_Command int NOT NULL check(Quant_Command <> ''),
	PT varchar(25),
	REM varchar(25),
	TVA varchar(25),
	NAP varchar(25),
	Date_Vente DateTime,
	Image_Piece nvarchar(max)
)
select *     from VENTES
