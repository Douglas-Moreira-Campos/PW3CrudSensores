use LP2
CREATE TABLE sensores(
	id_sensor int IDENTITY(1,1) NOT NULL,
	tipo_sensor varchar(15) NOT NULL,
	comodo varchar(20) NOT NULL,
	status_sensor varchar(20) NOT NULL,
 CONSTRAINT PK_sensores PRIMARY KEY CLUSTERED (id_sensor)
)

insert into sensores
Values('Gás', 'Cozinha', 'Ativado'),
	  ('Chama', 'Quarto', 'Ativado'),
	  ('Gás', 'Sala', 'Desativado');

