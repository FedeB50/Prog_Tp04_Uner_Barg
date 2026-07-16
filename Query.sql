INSERT INTO Selecciones (nombre, color) VALUES ('Argetnina', '#75AADB' );
INSERT INTO Selecciones (nombre, color) VALUES ('Brasil', '#FFDD00' );
INSERT INTO Selecciones (nombre, color) VALUES ('España', '#DD0032' );
INSERT INTO Selecciones (nombre, color) VALUES ('Francia', '#0055A4' );
INSERT INTO Selecciones (nombre, color) VALUES ('Alemania', '#000000' );
INSERT INTO Selecciones (nombre, color) VALUES ('Inglaterra', '#C8102E' );

INSERT INTO jugadores (nombre, numeroCamiseta, posicion, foto, idSelecciones, obtenida) VALUES
-- ARGENTINA (idSeleccionnes = 1)
('MESSI', 10, 'Delantero', 'messi.svg', 1, 'False'),
('ÁLVAREZ', 9, 'Delantero', 'alvarez.svg', 1, 'False'),
('E. MARTÍNEZ', 23, 'Arquero', 'emiliano.svg', 1, 'False'),
('FERNÁNDEZ', 24, 'Mediocampista', 'enzo.svg', 1, 'False'),
('ROMERO', 13, 'Defensor', 'romero.svg', 1, 'False'),

-- BRASIL (idSeleccionnes = 2)
('NEYMAR', 10, 'Delantero', 'neymar.svg', 2, 'False'),
('VINICIUS', 7, 'Delantero', 'vinicius.svg', 2, 'False'),
('ALISSON', 1, 'Arquero', 'alisson.svg', 2, 'False'),
('CASEMIRO', 5, 'Mediocampista', 'casemiro.svg', 2, 'False'),
('MARQUINHOS', 4, 'Defensor', 'marquinhos.svg', 2, 'False'),

-- ESPAÑA (idSeleccionnes = 3)
('PEDRI', 26, 'Mediocampista', 'pedri.svg', 3, 'False'),
('GAVI', 9, 'Mediocampista', 'gavi.svg', 3, 'False'),
('UNAI SIMÓN', 23, 'Arquero', 'unai.svg', 3, 'False'),
('FERRAN', 11, 'Delantero', 'ferran.svg', 3, 'False'),
('PAU TORRES', 4, 'Defensor', 'pau.svg', 3, 'False'),

-- FRANCIA (idSeleccionnes = 4)
('MBAPPÉ', 10, 'Delantero', 'mbappe.svg', 4, 'False'),
('GRIEZMANN', 7, 'Delantero', 'griezmann.svg', 4, 'False'),
('LLORIS', 1, 'Arquero', 'lloris.svg', 4, 'False'),
('CAMAVINGA', 6, 'Mediocampista', 'camavinga.svg', 4, 'False'),
('VARANE', 4, 'Defensor', 'varane.svg', 4, 'False'),

-- ALEMANIA (idSeleccionnes = 5)
('MÜLLER', 25, 'Delantero', 'muller.svg', 5, 'False'),
('KIMMICH', 6, 'Mediocampista', 'kimmich.svg', 5, 'False'),
('NEUER', 1, 'Arquero', 'neuer.svg', 5, 'False'),
('HAVERTZ', 7, 'Delantero', 'havertz.svg', 5, 'False'),
('RÜDIGER', 2, 'Defensor', 'rudiger.svg', 5, 'False'),

-- INGLATERRA (idSeleccionnes = 6)
('KANE', 9, 'Delantero', 'kane.svg', 6, 'False'),
('SAKA', 7, 'Delantero', 'saka.svg', 6, 'False'),
('PICKFORD', 1, 'Arquero', 'pickford.svg', 6, 'False'),
('BELLINGHAM', 22, 'Mediocampista', 'bellingham.svg', 6, 'False'),
('MAGUIRE', 6, 'Defensor', 'maguire.svg', 6, 'False'	);
