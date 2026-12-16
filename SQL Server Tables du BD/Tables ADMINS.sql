
create table ADMINS
(	
	Code_Admin varchar(15) primary key,
	NomAD varchar(25) NOT NULL check(NomAD <> ''),
	PostnomAD varchar(25),
	PrenomAD varchar(25),
	TitreAD varchar(25)NOT NULL check(TitreAD <> ''),
	Mot_De_PasseAD varchar(25) NOT NULL check(Mot_De_PasseAD <> ''),
	Image_Admin nvarchar(MAX) 
)

select * from ADMINS