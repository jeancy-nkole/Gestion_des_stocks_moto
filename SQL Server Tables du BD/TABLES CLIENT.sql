
	Create Table CLIENTS(
	CodeClient int primary key Not Null,
	NomClient varchar(35) not null check(NomClient <> ''),
	PostnomClient varchar(35) not null check(PostnomClient <> ''),
	PrenomClient varchar(35) not null check(PrenomClient <> ''),
	telclient varchar(15) check (telclient <> ''),
	SexClient varchar(10) check(SexClient <> ''),
	TypeClient varchar(35) check(TypeClient <> ''),
	AdresseClient varchar(35),
	DateClient datetime,
	Image_Client nvarchar(MAX)
	)

	select * from CLIENTS