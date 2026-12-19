-- Datos de ejemplo para PostgreSQL (opcional). No se ejecuta solo.
-- Agrega dos talleres, dos reparadores, un usuario (persona, sin cuenta) y su automovil, sobre los catalogos que cargan las migraciones.
-- Los modelos, repuestos, neumaticos y demas catalogos ya vienen con la base: ver specs/03-datos-iniciales.md.
-- Los Ids los asigna la base y las referencias se buscan por nombre. Si falta alguna, el script falla y no deja nada cargado.
-- Ejecutar desde la raiz del repositorio, con el contenedor de desarrollo levantado y la API ya iniciada una vez:
--   docker exec -i simaveh-postgres psql -U simaveh-usr -d simaveh -v ON_ERROR_STOP=1 < "Documentation/Scripts/SMV - Script Post DataSeed.sql"
-- (o abrirlo y ejecutarlo como script desde DBeaver / pgAdmin).

BEGIN;

DO $$
DECLARE
    localidad bigint;
    tipo_documento bigint;
    tipo_entidad bigint;
    modelo bigint;
    direccion_1 bigint;
    direccion_2 bigint;
    taller_1 bigint;
    taller_2 bigint;
    reparador_1 bigint;
    reparador_2 bigint;
    usuario bigint;
    vehiculo bigint;
BEGIN
    SELECT l."Id" INTO STRICT localidad
    FROM "Localidades" l JOIN "Partidos" p ON p."Id" = l."PartidoId"
    WHERE l."Nombre" = 'Ezpeleta' AND p."Nombre" = 'Quilmes';

    SELECT "Id" INTO STRICT tipo_documento FROM "TiposDocumento" WHERE "Nombre" = 'DNI';
    SELECT "Id" INTO STRICT tipo_entidad FROM "TiposEntidadReparadora" WHERE "Nombre" = 'Taller mecánico';
    SELECT "Id" INTO STRICT modelo FROM "ModelosVehiculo" WHERE "Version" = '206 1.6 nafta';

    INSERT INTO "Direcciones" ("Calle", "NumeroCalle", "LocalidadId") VALUES ('Centenario', 5070, localidad) RETURNING "Id" INTO direccion_1;
    INSERT INTO "Direcciones" ("Calle", "NumeroCalle", "LocalidadId") VALUES ('Brasil', 436, localidad) RETURNING "Id" INTO direccion_2;

    INSERT INTO "EntidadesReparadoras" ("Nombre", "TipoEntidadReparadoraId", "DireccionId")
    VALUES ('Tallersito mecanico de Pepe', tipo_entidad, direccion_1) RETURNING "Id" INTO taller_1;
    INSERT INTO "EntidadesReparadoras" ("Nombre", "TipoEntidadReparadoraId", "DireccionId")
    VALUES ('Tallersito mecanico de Juan', tipo_entidad, direccion_2) RETURNING "Id" INTO taller_2;

    -- Herencia tabla por tipo: la fila base en Personas / Vehiculos, y la del tipo concreto.
    INSERT INTO "Personas" ("Nombre", "Apellido", "NumeroDocumento", "TipoDocumentoId")
    VALUES ('Alex', 'Humar', '35401961', tipo_documento) RETURNING "Id" INTO reparador_1;
    INSERT INTO "Personas" ("Nombre", "Apellido", "NumeroDocumento", "TipoDocumentoId")
    VALUES ('Pepe', 'Lepeu', '36231256', tipo_documento) RETURNING "Id" INTO reparador_2;
    INSERT INTO "Personas" ("Nombre", "Apellido", "NumeroDocumento", "TipoDocumentoId")
    VALUES ('Rocio', 'Sanchez', '37256497', tipo_documento) RETURNING "Id" INTO usuario;

    INSERT INTO "Reparadores" ("Id") VALUES (reparador_1), (reparador_2);
    INSERT INTO "Usuarios" ("Id") VALUES (usuario);

    INSERT INTO "ReparadorEntidadReparadora" ("ReparadorId", "EntidadReparadoraId")
    VALUES (reparador_1, taller_1), (reparador_1, taller_2), (reparador_2, taller_1), (reparador_2, taller_2);

    INSERT INTO "Vehiculos" ("ModeloVehiculoId", "Kilometraje", "AnioFabricacion", "UsuarioId")
    VALUES (modelo, 0, 2008, usuario) RETURNING "Id" INTO vehiculo;
    INSERT INTO "Automoviles" ("Id", "Patente", "NumeroChasis", "CodigoColorPintura") VALUES (vehiculo, 'HFC396', '32445234324', 'H324CC');
END
$$;

COMMIT;
