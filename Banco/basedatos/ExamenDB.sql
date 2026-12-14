USE master;
GO
IF DB_ID('ExamenDB') IS NOT NULL
BEGIN
    ALTER DATABASE ExamenDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ExamenDB;
END
GO
CREATE DATABASE ExamenDB;
GO
USE ExamenDB;
GO

CREATE TABLE Rol
(
    IdRol   INT IDENTITY(1,1) CONSTRAINT PK_Rol PRIMARY KEY,
    Nombre  NVARCHAR(50) NOT NULL CONSTRAINT UQ_Rol_Nombre UNIQUE
);

CREATE TABLE Tipo   -- tipo de persona (Estudiante, Docente, ...)
(
    IdTipo  INT IDENTITY(1,1) CONSTRAINT PK_Tipo PRIMARY KEY,
    Nombre  NVARCHAR(50) NOT NULL CONSTRAINT UQ_Tipo_Nombre UNIQUE
);

CREATE TABLE Persona
(
    IdPersona  INT IDENTITY(1,1) CONSTRAINT PK_Persona PRIMARY KEY,
    Nombre     NVARCHAR(80)  NOT NULL,
    Apellidos  NVARCHAR(120) NOT NULL,
    IdTipo     INT NOT NULL CONSTRAINT FK_Persona_Tipo REFERENCES Tipo(IdTipo)
);

CREATE TABLE Usuario
(
    IdUsuario  INT IDENTITY(1,1) CONSTRAINT PK_Usuario PRIMARY KEY,
    IdPersona  INT NOT NULL CONSTRAINT FK_Usuario_Persona REFERENCES Persona(IdPersona)
                            CONSTRAINT UQ_Usuario_Persona UNIQUE,
    IdRol      INT NOT NULL CONSTRAINT FK_Usuario_Rol REFERENCES Rol(IdRol),
    Correo     NVARCHAR(150) NOT NULL CONSTRAINT UQ_Usuario_Correo UNIQUE,
    ClaveHash  VARBINARY(32) NOT NULL,
    Sal        VARBINARY(16) NOT NULL,
    Activo     BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT 1
);

CREATE TABLE Pregunta
(
    IdPregunta  INT IDENTITY(1,1) CONSTRAINT PK_Pregunta PRIMARY KEY,
    Enunciado   NVARCHAR(500) NOT NULL,
    Activa      BIT NOT NULL CONSTRAINT DF_Pregunta_Activa DEFAULT 1
);

CREATE TABLE Respuesta
(
    IdRespuesta  INT IDENTITY(1,1) CONSTRAINT PK_Respuesta PRIMARY KEY,
    IdPregunta   INT NOT NULL CONSTRAINT FK_Respuesta_Pregunta REFERENCES Pregunta(IdPregunta),
    Texto        NVARCHAR(300) NOT NULL,
    EsCorrecta   BIT NOT NULL CONSTRAINT DF_Respuesta_Correcta DEFAULT 0,
    CONSTRAINT UQ_Respuesta_Id_Pregunta UNIQUE (IdRespuesta, IdPregunta)  -- destino de la FK compuesta
);
-- Una sola respuesta correcta por pregunta (la BD lo garantiza)
CREATE UNIQUE INDEX UX_Respuesta_UnaCorrecta ON Respuesta(IdPregunta) WHERE EsCorrecta = 1;

CREATE TABLE Intento
(
    IdIntento       INT IDENTITY(1,1) CONSTRAINT PK_Intento PRIMARY KEY,
    IdUsuario       INT NOT NULL CONSTRAINT FK_Intento_Usuario REFERENCES Usuario(IdUsuario),
    FechaInicio     DATETIME2(0) NOT NULL CONSTRAINT DF_Intento_Inicio DEFAULT SYSDATETIME(),
    FechaFin        DATETIME2(0) NULL,
    Estado          VARCHAR(12) NOT NULL CONSTRAINT DF_Intento_Estado DEFAULT 'EnCurso'
                    CONSTRAINT CK_Intento_Estado CHECK (Estado IN ('EnCurso','Finalizado')),
    TotalPreguntas  INT NULL,
    Aciertos        INT NULL,
    Nota            DECIMAL(5,2) NULL CONSTRAINT CK_Intento_Nota CHECK (Nota BETWEEN 0 AND 100)
);
-- Un usuario solo puede tener UN intento en curso a la vez
CREATE UNIQUE INDEX UX_Intento_UnoEnCurso ON Intento(IdUsuario) WHERE Estado = 'EnCurso';

CREATE TABLE IntentoRespuesta
(
    IdIntento    INT NOT NULL CONSTRAINT FK_IR_Intento REFERENCES Intento(IdIntento),
    IdPregunta   INT NOT NULL CONSTRAINT FK_IR_Pregunta REFERENCES Pregunta(IdPregunta),
    Orden        INT NOT NULL,                 -- posicion de la pregunta en este intento (1..N)
    IdRespuesta  INT NULL,                     -- NULL = aun sin responder
    CONSTRAINT PK_IntentoRespuesta PRIMARY KEY (IdIntento, IdPregunta),
    CONSTRAINT UQ_IR_Orden UNIQUE (IdIntento, Orden),
    CONSTRAINT FK_IR_Respuesta FOREIGN KEY (IdRespuesta, IdPregunta)
        REFERENCES Respuesta(IdRespuesta, IdPregunta)
);
GO

INSERT INTO Rol (Nombre)  VALUES (N'Administrador'), (N'Estudiante');
INSERT INTO Tipo (Nombre) VALUES (N'Administrativo'), (N'Docente'), (N'Estudiante');

INSERT INTO Persona (Nombre, Apellidos, IdTipo) VALUES
 (N'Admin',      N'Sistema', (SELECT IdTipo FROM Tipo WHERE Nombre = N'Administrativo')),
 (N'Estudiante', N'Demo',    (SELECT IdTipo FROM Tipo WHERE Nombre = N'Estudiante'));

INSERT INTO Usuario (IdPersona, IdRol, Correo, ClaveHash, Sal) VALUES
 (1, (SELECT IdRol FROM Rol WHERE Nombre = N'Administrador'), N'admin@examen.com',
  0x907ae49141de561967ee3500513d3edba007b75f7b5dd32c5a5f88d8bc1a2af6, 0x0102030405060708090a0b0c0d0e0f10),
 (2, (SELECT IdRol FROM Rol WHERE Nombre = N'Estudiante'),     N'estudiante@examen.com',
  0x2dacff1fc9b206d22198b2041ca5d598d71168e9b29b8086f5ec66451e55301d, 0x1112131415161718191a1b1c1d1e1f20);
GO

CREATE PROCEDURE usp_Rol_Listar AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRol, Nombre FROM Rol ORDER BY Nombre;
END
GO
CREATE PROCEDURE usp_Rol_Obtener @IdRol INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRol, Nombre FROM Rol WHERE IdRol = @IdRol;
END
GO
CREATE PROCEDURE usp_Rol_Insertar @Nombre NVARCHAR(50) AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' THROW 50010, 'El nombre del rol es obligatorio.', 1;
    IF EXISTS (SELECT 1 FROM Rol WHERE Nombre = @Nombre) THROW 50011, 'Ya existe un rol con ese nombre.', 1;
    INSERT INTO Rol (Nombre) VALUES (LTRIM(RTRIM(@Nombre)));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdRol;
END
GO
CREATE PROCEDURE usp_Rol_Actualizar @IdRol INT, @Nombre NVARCHAR(50) AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' THROW 50010, 'El nombre del rol es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM Rol WHERE IdRol = @IdRol) THROW 50012, 'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM Rol WHERE Nombre = @Nombre AND IdRol <> @IdRol) THROW 50011, 'Ya existe un rol con ese nombre.', 1;
    UPDATE Rol SET Nombre = LTRIM(RTRIM(@Nombre)) WHERE IdRol = @IdRol;
END
GO
CREATE PROCEDURE usp_Rol_Eliminar @IdRol INT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Usuario WHERE IdRol = @IdRol)
        THROW 50013, 'No se puede eliminar el rol: hay usuarios que lo usan.', 1;
    DELETE FROM Rol WHERE IdRol = @IdRol;
END
GO


CREATE PROCEDURE usp_Tipo_Listar AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTipo, Nombre FROM Tipo ORDER BY Nombre;
END
GO
CREATE PROCEDURE usp_Tipo_Obtener @IdTipo INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdTipo, Nombre FROM Tipo WHERE IdTipo = @IdTipo;
END
GO
CREATE PROCEDURE usp_Tipo_Insertar @Nombre NVARCHAR(50) AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' THROW 50020, 'El nombre del tipo es obligatorio.', 1;
    IF EXISTS (SELECT 1 FROM Tipo WHERE Nombre = @Nombre) THROW 50021, 'Ya existe un tipo con ese nombre.', 1;
    INSERT INTO Tipo (Nombre) VALUES (LTRIM(RTRIM(@Nombre)));
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdTipo;
END
GO
CREATE PROCEDURE usp_Tipo_Actualizar @IdTipo INT, @Nombre NVARCHAR(50) AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' THROW 50020, 'El nombre del tipo es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM Tipo WHERE IdTipo = @IdTipo) THROW 50022, 'El tipo no existe.', 1;
    IF EXISTS (SELECT 1 FROM Tipo WHERE Nombre = @Nombre AND IdTipo <> @IdTipo) THROW 50021, 'Ya existe un tipo con ese nombre.', 1;
    UPDATE Tipo SET Nombre = LTRIM(RTRIM(@Nombre)) WHERE IdTipo = @IdTipo;
END
GO
CREATE PROCEDURE usp_Tipo_Eliminar @IdTipo INT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Persona WHERE IdTipo = @IdTipo)
        THROW 50023, 'No se puede eliminar el tipo: hay personas que lo usan.', 1;
    DELETE FROM Tipo WHERE IdTipo = @IdTipo;
END
GO

CREATE PROCEDURE usp_Persona_Listar AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPersona, p.Nombre, p.Apellidos, p.IdTipo, t.Nombre AS Tipo
    FROM Persona p INNER JOIN Tipo t ON t.IdTipo = p.IdTipo
    ORDER BY p.Apellidos, p.Nombre;
END
GO
CREATE PROCEDURE usp_Persona_Obtener @IdPersona INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPersona, p.Nombre, p.Apellidos, p.IdTipo, t.Nombre AS Tipo
    FROM Persona p INNER JOIN Tipo t ON t.IdTipo = p.IdTipo
    WHERE p.IdPersona = @IdPersona;
END
GO
CREATE PROCEDURE usp_Persona_Insertar @Nombre NVARCHAR(80), @Apellidos NVARCHAR(120), @IdTipo INT AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' OR LTRIM(RTRIM(ISNULL(@Apellidos, N''))) = N''
        THROW 50030, 'Nombre y apellidos son obligatorios.', 1;
    IF NOT EXISTS (SELECT 1 FROM Tipo WHERE IdTipo = @IdTipo) THROW 50031, 'El tipo seleccionado no existe.', 1;
    INSERT INTO Persona (Nombre, Apellidos, IdTipo) VALUES (LTRIM(RTRIM(@Nombre)), LTRIM(RTRIM(@Apellidos)), @IdTipo);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdPersona;
END
GO
CREATE PROCEDURE usp_Persona_Actualizar @IdPersona INT, @Nombre NVARCHAR(80), @Apellidos NVARCHAR(120), @IdTipo INT AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Nombre, N''))) = N'' OR LTRIM(RTRIM(ISNULL(@Apellidos, N''))) = N''
        THROW 50030, 'Nombre y apellidos son obligatorios.', 1;
    IF NOT EXISTS (SELECT 1 FROM Persona WHERE IdPersona = @IdPersona) THROW 50032, 'La persona no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM Tipo WHERE IdTipo = @IdTipo) THROW 50031, 'El tipo seleccionado no existe.', 1;
    UPDATE Persona SET Nombre = LTRIM(RTRIM(@Nombre)), Apellidos = LTRIM(RTRIM(@Apellidos)), IdTipo = @IdTipo
    WHERE IdPersona = @IdPersona;
END
GO
CREATE PROCEDURE usp_Persona_Eliminar @IdPersona INT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Usuario WHERE IdPersona = @IdPersona)
        THROW 50033, 'No se puede eliminar la persona: tiene un usuario asociado.', 1;
    DELETE FROM Persona WHERE IdPersona = @IdPersona;
END
GO

CREATE PROCEDURE usp_Usuario_Listar AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.Correo, u.Activo, u.IdPersona, u.IdRol,
           p.Nombre + N' ' + p.Apellidos AS Persona, r.Nombre AS Rol
    FROM Usuario u
    INNER JOIN Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN Rol r     ON r.IdRol = u.IdRol
    ORDER BY u.Correo;
END
GO
CREATE PROCEDURE usp_Usuario_Obtener @IdUsuario INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.Correo, u.Activo, u.IdPersona, u.IdRol,
           p.Nombre + N' ' + p.Apellidos AS Persona, r.Nombre AS Rol
    FROM Usuario u
    INNER JOIN Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN Rol r     ON r.IdRol = u.IdRol
    WHERE u.IdUsuario = @IdUsuario;
END
GO
-- Para el login: devuelve hash y sal para que la LOGICA verifique la clave.
CREATE PROCEDURE usp_Usuario_ObtenerPorCorreo @Correo NVARCHAR(150) AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.IdUsuario, u.Correo, u.ClaveHash, u.Sal, u.Activo, u.IdRol,
           r.Nombre AS Rol, p.Nombre + N' ' + p.Apellidos AS NombreCompleto
    FROM Usuario u
    INNER JOIN Persona p ON p.IdPersona = u.IdPersona
    INNER JOIN Rol r     ON r.IdRol = u.IdRol
    WHERE u.Correo = @Correo;
END
GO
CREATE PROCEDURE usp_Usuario_Insertar
    @IdPersona INT, @IdRol INT, @Correo NVARCHAR(150),
    @ClaveHash VARBINARY(32), @Sal VARBINARY(16)
AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Correo, N''))) = N'' THROW 50040, 'El correo es obligatorio.', 1;
    IF @ClaveHash IS NULL OR @Sal IS NULL THROW 50041, 'La clave es obligatoria.', 1;
    IF NOT EXISTS (SELECT 1 FROM Persona WHERE IdPersona = @IdPersona) THROW 50032, 'La persona no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM Rol WHERE IdRol = @IdRol) THROW 50012, 'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM Usuario WHERE Correo = @Correo) THROW 50042, 'Ya existe un usuario con ese correo.', 1;
    IF EXISTS (SELECT 1 FROM Usuario WHERE IdPersona = @IdPersona) THROW 50043, 'Esa persona ya tiene un usuario.', 1;
    INSERT INTO Usuario (IdPersona, IdRol, Correo, ClaveHash, Sal)
    VALUES (@IdPersona, @IdRol, LTRIM(RTRIM(@Correo)), @ClaveHash, @Sal);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdUsuario;
END
GO
-- @ClaveHash y @Sal NULL = no cambiar la clave.
CREATE PROCEDURE usp_Usuario_Actualizar
    @IdUsuario INT, @IdPersona INT, @IdRol INT, @Correo NVARCHAR(150), @Activo BIT,
    @ClaveHash VARBINARY(32) = NULL, @Sal VARBINARY(16) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Correo, N''))) = N'' THROW 50040, 'El correo es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuario WHERE IdUsuario = @IdUsuario) THROW 50044, 'El usuario no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM Persona WHERE IdPersona = @IdPersona) THROW 50032, 'La persona no existe.', 1;
    IF NOT EXISTS (SELECT 1 FROM Rol WHERE IdRol = @IdRol) THROW 50012, 'El rol no existe.', 1;
    IF EXISTS (SELECT 1 FROM Usuario WHERE Correo = @Correo AND IdUsuario <> @IdUsuario) THROW 50042, 'Ya existe un usuario con ese correo.', 1;
    IF EXISTS (SELECT 1 FROM Usuario WHERE IdPersona = @IdPersona AND IdUsuario <> @IdUsuario) THROW 50043, 'Esa persona ya tiene un usuario.', 1;
    UPDATE Usuario
    SET IdPersona = @IdPersona, IdRol = @IdRol, Correo = LTRIM(RTRIM(@Correo)), Activo = @Activo,
        ClaveHash = ISNULL(@ClaveHash, ClaveHash),
        Sal       = ISNULL(@Sal, Sal)
    WHERE IdUsuario = @IdUsuario;
END
GO
CREATE PROCEDURE usp_Usuario_Eliminar @IdUsuario INT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM Intento WHERE IdUsuario = @IdUsuario)
        THROW 50045, 'No se puede eliminar el usuario: tiene intentos de examen. Desactivelo en su lugar.', 1;
    DELETE FROM Usuario WHERE IdUsuario = @IdUsuario;
END
GO

/* ====================== PREGUNTA (+ RESPUESTA) ===================== */
CREATE PROCEDURE usp_Pregunta_Listar AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPregunta, p.Enunciado, p.Activa,
           COUNT(r.IdRespuesta) AS CantRespuestas,
           ISNULL(SUM(CAST(r.EsCorrecta AS INT)), 0) AS CantCorrectas
    FROM Pregunta p LEFT JOIN Respuesta r ON r.IdPregunta = p.IdPregunta
    GROUP BY p.IdPregunta, p.Enunciado, p.Activa
    ORDER BY p.IdPregunta;
END
GO
CREATE PROCEDURE usp_Pregunta_Obtener @IdPregunta INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPregunta, Enunciado, Activa FROM Pregunta WHERE IdPregunta = @IdPregunta;
END
GO
CREATE PROCEDURE usp_Pregunta_Insertar @Enunciado NVARCHAR(500), @Activa BIT = 1 AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Enunciado, N''))) = N'' THROW 50050, 'El enunciado de la pregunta es obligatorio.', 1;
    INSERT INTO Pregunta (Enunciado, Activa) VALUES (LTRIM(RTRIM(@Enunciado)), @Activa);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdPregunta;
END
GO
CREATE PROCEDURE usp_Pregunta_Actualizar @IdPregunta INT, @Enunciado NVARCHAR(500), @Activa BIT AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Enunciado, N''))) = N'' THROW 50050, 'El enunciado de la pregunta es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM Pregunta WHERE IdPregunta = @IdPregunta) THROW 50051, 'La pregunta no existe.', 1;
    UPDATE Pregunta SET Enunciado = LTRIM(RTRIM(@Enunciado)), Activa = @Activa WHERE IdPregunta = @IdPregunta;
END
GO
-- Si la pregunta ya fue usada en algun intento NO se borra (se conserva el historial).
CREATE PROCEDURE usp_Pregunta_Eliminar @IdPregunta INT AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF EXISTS (SELECT 1 FROM IntentoRespuesta WHERE IdPregunta = @IdPregunta)
        THROW 50052, 'No se puede eliminar la pregunta: ya fue usada en intentos. Desactivela en su lugar.', 1;
    BEGIN TRAN;
        DELETE FROM Respuesta WHERE IdPregunta = @IdPregunta;
        DELETE FROM Pregunta  WHERE IdPregunta = @IdPregunta;
    COMMIT;
END
GO

CREATE PROCEDURE usp_Respuesta_ListarPorPregunta @IdPregunta INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRespuesta, IdPregunta, Texto, EsCorrecta
    FROM Respuesta WHERE IdPregunta = @IdPregunta ORDER BY IdRespuesta;
END
GO
CREATE PROCEDURE usp_Respuesta_Obtener @IdRespuesta INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdRespuesta, IdPregunta, Texto, EsCorrecta FROM Respuesta WHERE IdRespuesta = @IdRespuesta;
END
GO
CREATE PROCEDURE usp_Respuesta_Insertar @IdPregunta INT, @Texto NVARCHAR(300), @EsCorrecta BIT AS
BEGIN
    SET NOCOUNT ON;
    IF LTRIM(RTRIM(ISNULL(@Texto, N''))) = N'' THROW 50060, 'El texto de la respuesta es obligatorio.', 1;
    IF NOT EXISTS (SELECT 1 FROM Pregunta WHERE IdPregunta = @IdPregunta) THROW 50051, 'La pregunta no existe.', 1;
    IF @EsCorrecta = 1 AND EXISTS (SELECT 1 FROM Respuesta WHERE IdPregunta = @IdPregunta AND EsCorrecta = 1)
        THROW 50061, 'La pregunta ya tiene una respuesta correcta. Solo puede haber una.', 1;
    INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES (@IdPregunta, LTRIM(RTRIM(@Texto)), @EsCorrecta);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdRespuesta;
END
GO
CREATE PROCEDURE usp_Respuesta_Actualizar @IdRespuesta INT, @Texto NVARCHAR(300), @EsCorrecta BIT AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdPregunta INT, @CorrectaActual BIT;
    SELECT @IdPregunta = IdPregunta, @CorrectaActual = EsCorrecta
    FROM Respuesta WHERE IdRespuesta = @IdRespuesta;

    IF @IdPregunta IS NULL THROW 50062, 'La respuesta no existe.', 1;
    IF LTRIM(RTRIM(ISNULL(@Texto, N''))) = N'' THROW 50060, 'El texto de la respuesta es obligatorio.', 1;
    -- No se puede cambiar cual es la correcta si la pregunta ya esta en algun intento:
    -- la nota guardada y el detalle del resultado podrian contradecirse.
    IF @EsCorrecta <> @CorrectaActual
       AND EXISTS (SELECT 1 FROM IntentoRespuesta WHERE IdPregunta = @IdPregunta)
        THROW 50064, 'No se puede cambiar cual es la respuesta correcta: la pregunta ya fue usada en intentos. Desactivela y cree una corregida.', 1;
    IF @EsCorrecta = 1 AND EXISTS (SELECT 1 FROM Respuesta WHERE IdPregunta = @IdPregunta AND EsCorrecta = 1 AND IdRespuesta <> @IdRespuesta)
        THROW 50061, 'La pregunta ya tiene una respuesta correcta. Solo puede haber una.', 1;
    UPDATE Respuesta SET Texto = LTRIM(RTRIM(@Texto)), EsCorrecta = @EsCorrecta WHERE IdRespuesta = @IdRespuesta;
END
GO
CREATE PROCEDURE usp_Respuesta_Eliminar @IdRespuesta INT AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IdPregunta INT = (SELECT IdPregunta FROM Respuesta WHERE IdRespuesta = @IdRespuesta);
    IF @IdPregunta IS NULL THROW 50062, 'La respuesta no existe.', 1;
    -- Si la pregunta ya esta en algun intento no se tocan sus respuestas (se conserva el historial).
    IF EXISTS (SELECT 1 FROM IntentoRespuesta WHERE IdPregunta = @IdPregunta)
        THROW 50063, 'No se puede eliminar la respuesta: su pregunta ya fue usada en intentos. Desactive la pregunta y cree una corregida.', 1;
    DELETE FROM Respuesta WHERE IdRespuesta = @IdRespuesta;
END
GO

/* ===================== MOTOR DEL EXAMEN ============================ */
-- Una pregunta es "valida para examen" si esta activa, tiene >= 2 opciones y
-- exactamente 1 correcta.

-- Inicia un intento y fija las preguntas y su orden. Si el usuario ya tiene uno
-- EN CURSO, lo devuelve (evita duplicar intentos al recargar la pagina).
CREATE PROCEDURE usp_Intento_Iniciar @IdUsuario INT, @Aleatorio BIT = 0 AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM Usuario WHERE IdUsuario = @IdUsuario AND Activo = 1)
        THROW 50070, 'El usuario no existe o esta inactivo.', 1;

    DECLARE @IdIntento INT = (SELECT IdIntento FROM Intento WHERE IdUsuario = @IdUsuario AND Estado = 'EnCurso');
    IF @IdIntento IS NOT NULL
    BEGIN
        SELECT @IdIntento AS IdIntento;
        RETURN;
    END

    DECLARE @Validas TABLE (IdPregunta INT PRIMARY KEY);
    INSERT INTO @Validas (IdPregunta)
    SELECT p.IdPregunta
    FROM Pregunta p
    INNER JOIN Respuesta r ON r.IdPregunta = p.IdPregunta
    WHERE p.Activa = 1
    GROUP BY p.IdPregunta
    HAVING COUNT(*) >= 2 AND SUM(CAST(r.EsCorrecta AS INT)) = 1;

    IF NOT EXISTS (SELECT 1 FROM @Validas) THROW 50071, 'No hay preguntas disponibles para el examen.', 1;

    BEGIN TRAN;
        INSERT INTO Intento (IdUsuario) VALUES (@IdUsuario);
        SET @IdIntento = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO IntentoRespuesta (IdIntento, IdPregunta, Orden)
        SELECT @IdIntento, IdPregunta,
               ROW_NUMBER() OVER (ORDER BY CASE WHEN @Aleatorio = 1 THEN CHECKSUM(NEWID()) ELSE IdPregunta END)
        FROM @Validas;
    COMMIT;

    SELECT @IdIntento AS IdIntento;
END
GO

-- Pregunta N del intento (resultado 1) + sus opciones SIN revelar la correcta (resultado 2).
-- Valida que el intento sea del usuario y siga en curso.
CREATE PROCEDURE usp_Intento_ObtenerPregunta @IdIntento INT, @IdUsuario INT, @Orden INT AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Intento WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso')
        THROW 50072, 'El intento no existe, no le pertenece o ya finalizo.', 1;

    DECLARE @IdPregunta INT;
    SELECT @IdPregunta = IdPregunta FROM IntentoRespuesta WHERE IdIntento = @IdIntento AND Orden = @Orden;
    IF @IdPregunta IS NULL THROW 50073, 'La pregunta solicitada no existe en este intento.', 1;

    SELECT ir.Orden, p.IdPregunta, p.Enunciado, ir.IdRespuesta AS IdRespuestaElegida,
           (SELECT COUNT(*) FROM IntentoRespuesta WHERE IdIntento = @IdIntento) AS TotalPreguntas
    FROM IntentoRespuesta ir
    INNER JOIN Pregunta p ON p.IdPregunta = ir.IdPregunta
    WHERE ir.IdIntento = @IdIntento AND ir.Orden = @Orden;

    SELECT IdRespuesta, Texto FROM Respuesta WHERE IdPregunta = @IdPregunta ORDER BY IdRespuesta;
END
GO

-- Guarda (o cambia) la opcion elegida. La FK compuesta impide usar una opcion de otra pregunta.
CREATE PROCEDURE usp_Intento_GuardarRespuesta
    @IdIntento INT, @IdUsuario INT, @IdPregunta INT, @IdRespuesta INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Intento WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso')
        THROW 50072, 'El intento no existe, no le pertenece o ya finalizo.', 1;
    IF NOT EXISTS (SELECT 1 FROM Respuesta WHERE IdRespuesta = @IdRespuesta AND IdPregunta = @IdPregunta)
        THROW 50074, 'La respuesta no corresponde a la pregunta.', 1;

    UPDATE IntentoRespuesta SET IdRespuesta = @IdRespuesta
    WHERE IdIntento = @IdIntento AND IdPregunta = @IdPregunta;

    IF @@ROWCOUNT = 0 THROW 50073, 'La pregunta solicitada no existe en este intento.', 1;
END
GO

-- Datos para que la LOGICA califique: por pregunta, lo elegido y lo correcto.
CREATE PROCEDURE usp_Intento_ObtenerParaCalificar @IdIntento INT, @IdUsuario INT AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Intento WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso')
        THROW 50072, 'El intento no existe, no le pertenece o ya finalizo.', 1;

    SELECT ir.IdPregunta, ir.IdRespuesta AS IdRespuestaElegida,
           (SELECT r.IdRespuesta FROM Respuesta r WHERE r.IdPregunta = ir.IdPregunta AND r.EsCorrecta = 1) AS IdRespuestaCorrecta
    FROM IntentoRespuesta ir
    WHERE ir.IdIntento = @IdIntento;
END
GO

-- Cierra el intento con la nota que calculo la LOGICA. Solo funciona una vez
-- (si ya esta finalizado, falla) -> no se puede re-enviar para cambiar la nota.
CREATE PROCEDURE usp_Intento_Finalizar
    @IdIntento INT, @IdUsuario INT, @TotalPreguntas INT, @Aciertos INT, @Nota DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Intento
    SET Estado = 'Finalizado', FechaFin = SYSDATETIME(),
        TotalPreguntas = @TotalPreguntas, Aciertos = @Aciertos, Nota = @Nota
    WHERE IdIntento = @IdIntento AND IdUsuario = @IdUsuario AND Estado = 'EnCurso';

    IF @@ROWCOUNT = 0 THROW 50072, 'El intento no existe, no le pertenece o ya finalizo.', 1;
END
GO

-- Resultado detallado: encabezado (resultado 1) y detalle por pregunta (resultado 2).
-- @EsAdmin = 1 permite ver intentos de cualquiera.
CREATE PROCEDURE usp_Intento_ObtenerResultado @IdIntento INT, @IdUsuario INT, @EsAdmin BIT = 0 AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM Intento
                   WHERE IdIntento = @IdIntento AND Estado = 'Finalizado'
                     AND (IdUsuario = @IdUsuario OR @EsAdmin = 1))
        THROW 50075, 'El resultado no existe o no tiene permiso para verlo.', 1;

    SELECT i.IdIntento, i.IdUsuario, p.Nombre + N' ' + p.Apellidos AS Persona,
           i.FechaInicio, i.FechaFin, i.TotalPreguntas, i.Aciertos, i.Nota
    FROM Intento i
    INNER JOIN Usuario u ON u.IdUsuario = i.IdUsuario
    INNER JOIN Persona p ON p.IdPersona = u.IdPersona
    WHERE i.IdIntento = @IdIntento;

    SELECT ir.Orden, pr.Enunciado,
           re.Texto AS RespuestaElegida,
           rc.Texto AS RespuestaCorrecta,
           CAST(CASE WHEN ir.IdRespuesta = rc.IdRespuesta THEN 1 ELSE 0 END AS BIT) AS Acerto
    FROM IntentoRespuesta ir
    INNER JOIN Pregunta pr  ON pr.IdPregunta = ir.IdPregunta
    LEFT  JOIN Respuesta re ON re.IdRespuesta = ir.IdRespuesta
    LEFT  JOIN Respuesta rc ON rc.IdPregunta = ir.IdPregunta AND rc.EsCorrecta = 1
    WHERE ir.IdIntento = @IdIntento
    ORDER BY ir.Orden;
END
GO

-- Historial propio
CREATE PROCEDURE usp_Intento_HistorialUsuario @IdUsuario INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdIntento, FechaInicio, FechaFin, Estado, TotalPreguntas, Aciertos, Nota
    FROM Intento WHERE IdUsuario = @IdUsuario ORDER BY FechaInicio DESC;
END
GO
-- Historial de todos (solo administrador; la restriccion de rol la aplica la logica)
CREATE PROCEDURE usp_Intento_HistorialTodos AS
BEGIN
    SET NOCOUNT ON;
    SELECT i.IdIntento, u.Correo, p.Nombre + N' ' + p.Apellidos AS Persona,
           i.FechaInicio, i.FechaFin, i.Estado, i.TotalPreguntas, i.Aciertos, i.Nota
    FROM Intento i
    INNER JOIN Usuario u ON u.IdUsuario = i.IdUsuario
    INNER JOIN Persona p ON p.IdPersona = u.IdPersona
    ORDER BY i.FechaInicio DESC;
END
GO

/* ---------------------------------------------------------------------
   5. BANCO DE 20 PREGUNTAS
   --------------------------------------------------------------------- */
DECLARE @p INT;

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuánto es 7 × 8?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'54', 0),
(@p, N'56', 1),
(@p, N'58', 0),
(@p, N'64', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es la capital de Costa Rica?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'San José', 1),
(@p, N'Cartago', 0),
(@p, N'Alajuela', 0),
(@p, N'Heredia', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuántos lados tiene un hexágono?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'5', 0),
(@p, N'6', 1),
(@p, N'7', 0),
(@p, N'8', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Qué planeta es conocido como el planeta rojo?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Venus', 0),
(@p, N'Marte', 1),
(@p, N'Júpiter', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es el resultado de 15 + 27?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'32', 0),
(@p, N'40', 0),
(@p, N'42', 1),
(@p, N'52', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Qué gas necesitan las plantas para realizar la fotosíntesis?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Oxígeno', 0),
(@p, N'Nitrógeno', 0),
(@p, N'Dióxido de carbono', 1),
(@p, N'Hidrógeno', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'Verdadero o falso: el Sol es una estrella.');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Verdadero', 1),
(@p, N'Falso', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es el océano más grande del mundo?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Atlántico', 0),
(@p, N'Índico', 0),
(@p, N'Pacífico', 1),
(@p, N'Ártico', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Quién escribió la novela «Don Quijote de la Mancha»?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Miguel de Cervantes', 1),
(@p, N'Gabriel García Márquez', 0),
(@p, N'Pablo Neruda', 0),
(@p, N'Carmen Lyra', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es el plural correcto de la palabra «lápiz»?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Lápizes', 0),
(@p, N'Lápices', 1),
(@p, N'Lápiz', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿En qué año se firmó el Acta de Independencia de Centroamérica?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'1810', 0),
(@p, N'1821', 1),
(@p, N'1848', 0),
(@p, N'1856', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es la fórmula química del agua?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'CO2', 0),
(@p, N'O2', 0),
(@p, N'H2O', 1),
(@p, N'NaCl', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es el área de un rectángulo de 5 cm de base y 3 cm de altura?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'8 cm²', 0),
(@p, N'15 cm²', 1),
(@p, N'16 cm²', 0),
(@p, N'30 cm²', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Qué parte de la célula contiene el material genético?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Membrana', 0),
(@p, N'Citoplasma', 0),
(@p, N'Pared celular', 0),
(@p, N'Núcleo', 1);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿En qué continente se encuentra Egipto?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Asia', 0),
(@p, N'Europa', 0),
(@p, N'África', 1),
(@p, N'Oceanía', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál de estas palabras es un sustantivo?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Correr', 0),
(@p, N'Rápido', 0),
(@p, N'Bonito', 0),
(@p, N'Cantar', 0),
(@p, N'Casa', 1);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuántos días tiene un año bisiesto?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'364', 0),
(@p, N'365', 0),
(@p, N'366', 1);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Cuál es el resultado de 100 ÷ 4?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'20', 0),
(@p, N'25', 1),
(@p, N'30', 0),
(@p, N'40', 0);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Qué instrumento se usa para medir la temperatura?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Balanza', 0),
(@p, N'Regla', 0),
(@p, N'Cronómetro', 0),
(@p, N'Termómetro', 1);

INSERT INTO Pregunta (Enunciado) VALUES (N'¿Quién fue el primer presidente de los Estados Unidos?');
SET @p = SCOPE_IDENTITY();
INSERT INTO Respuesta (IdPregunta, Texto, EsCorrecta) VALUES
(@p, N'Abraham Lincoln', 0),
(@p, N'George Washington', 1),
(@p, N'Thomas Jefferson', 0),
(@p, N'John Adams', 0);
GO
