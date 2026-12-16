CREATE VIEW RAPPORT_VENTES
WITH ENCRYPTION AS SELECT
Code_Vente AS [Code Vente],
Code_Cli AS [Code Client],
Nom_Cli AS [Nom Client],
Tel_Cli As [Phone Client],
Nom_Piece AS [Nom Produit],
Cat_Piece AS [Catègorie],
Prix_Unit AS [PU],
Quant_Command AS [Qté stock],
PT AS [PT],
REM AS [Remise],
TVA As [TVA],
NAP AS [NAP],
Date_Vente AS [Date Vente]


FROM VENTES