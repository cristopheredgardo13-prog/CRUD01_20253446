USE BD_20253446
GO

CREATE TABLE Participantes
(Codigo varchar(25) primary key,
Nombres varchar(25),
Apellidos varchar(25),
Edad int)
GO
insert into Participantes values(1, 'Alba', 'Castro',26)
insert into Participantes values(2, 'Mario', 'Abarca', 25)
insert into Participantes values(3, 'Alberto','Granados',30)
insert into Participantes values(4, 'Itzel','Martinez',28)
GO

SELECT * FROM Participantes