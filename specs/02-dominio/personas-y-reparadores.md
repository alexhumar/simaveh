# Dominio - Personas y reparadores

Personas (usuarios dueños de vehículos y reparadores), sus teléfonos, las entidades reparadoras, sus direcciones y los catálogos de tipos.

## Persona

Tipo **abstracto**. Tipos concretos: Usuario y Reparador. Propiedades y relaciones comunes:

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |
| Apellido | texto | **Obligatorio** |
| NumeroDocumento | texto | **Obligatorio**. Si el tipo de documento es **DNI**: 7 u 8 dígitos, sin puntos ("El número de DNI tiene que tener 7 u 8 dígitos, sin puntos."). Los demás tipos no tienen formato. Como depende del tipo, se controla cuando la persona ya lo tiene (al editarla), y el contrato no lo publica. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| TipoDocumento | N:1 | TiposDocumento | Asignar |
| Telefonos | 1:N | Telefonos | Usuario: Agregar. Reparador: Agregar, Quitar. |

- Validaciones desactivadas: `TipoDocumento` obligatorio y al menos un teléfono.
- **El documento no se repite** (tipo y número, sin distinguir mayúsculas) entre los usuarios, ni entre los reparadores: un reparador puede tener el mismo documento que un usuario, porque puede ser la misma persona. Se controla también al asignar el tipo de documento por `$ref`.

## Usuario

Persona **dueña de vehículos**. Es la persona a la que se vincula una cuenta de acceso de rol Usuario ([07 - Cuentas](../07-cuentas.md)). **Entity set**: `Usuarios`. Clave: `Id` numérico generado (compartido con Reparador).

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Vehiculos | 1:N | Automoviles | Agregar (no se quitan desde el usuario) |

- Una cuenta de rol Usuario ve **solo su propio** Usuario: el de otro responde 404.
- Puede modificar sus datos, pero no borrarse.
- Puede crear sus teléfonos desde su perfil (`POST /Usuarios(k)/Telefonos`).
- Ver [06 - Roles y propiedad](../06-roles-y-propiedad.md).

## Reparador

Persona que hace los trabajos (mecánico). **Entity set**: `Reparadores`.

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| EntidadesReparadoras | N:M | EntidadesReparadoras | Agregar, Quitar |

Un reparador puede trabajar en varias entidades reparadoras, y una entidad tiene varios reparadores. Todos los reparadores son visibles para cualquier cuenta, al igual que sus teléfonos (de solo lectura para el rol Usuario). Validación desactivada: al menos una entidad reparadora.

## Telefono

**Entity set**: `Telefonos`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Numero | texto | **Obligatorio**, hasta 20 caracteres: dígitos, con un `+` opcional al principio y espacios o guiones como separadores (`+54 11 4444-5555`). Hasta la 0.17.0 era un entero. |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| TipoTelefono | N:1 | TiposTelefono | Asignar |
| Persona | N:1 | Usuarios o Reparadores (tipo abstracto) | Asignar |

Reglas de negocio:

- Un teléfono pertenece a **una** persona. Cambiar la persona lo quita de los teléfonos de la anterior.
- Visibilidad para el rol Usuario:
  - Ve sus propios teléfonos y los de los reparadores. Estos últimos son de solo lectura.
  - No ve los teléfonos de otros usuarios.
- Validaciones desactivadas: `Persona` y `TipoTelefono` obligatorios.
- El número pasó de entero a texto en la 0.18.0 (decisión del 2026-12-26): un entero no admitía prefijos internacionales, ceros iniciales ni más de 10 dígitos. La migración `TelefonoTexto` convierte los números cargados, que ya cumplen el formato.

## EntidadReparadora

Taller, lubricentro, estación de servicio, mecánico particular u "hogar". **Entity set**: `EntidadesReparadoras`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| TipoEntidadReparadora | N:1 | TiposEntidadReparadora | Asignar |
| Direccion | N:1 | Direcciones | Asignar |
| Reparadores | N:M | Reparadores | Agregar, Quitar |
| ServiciosReparadores | 1:N | ServiciosReparadores | Agregar, Quitar |

- Las entidades reparadoras son **compartidas**: todas las cuentas las ven y solo el Administrador las gestiona.
- Para el rol Usuario, la colección `ServiciosReparadores` de un taller muestra **solo sus propios** servicios.
- Validaciones desactivadas: `Direccion`, `TipoEntidadReparadora` y al menos un servicio.

## Direccion

**Entity set**: `Direcciones`. Clave: `Id` numérico generado.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Calle | texto | **Obligatorio** |
| NumeroCalle | entero | `> 0` |

| Relación | Cardinalidad | Destino | Asignación |
| --- | --- | --- | --- |
| Localidad | N:1 | Localidades | Asignar |

Hoy la usan solo las entidades reparadoras: las personas no tienen dirección. Validación desactivada: `Localidad` obligatoria.

## Catálogos de tipos

Catálogos simples, con la misma estructura. Clave: `Id` numérico. Sin relaciones.

| Propiedad | Tipo | Reglas |
| --- | --- | --- |
| Nombre | texto | **Obligatorio** |
| Descripcion | texto | Hasta 100 caracteres |

| Entity set | Entidad | Valores iniciales (Nombre: Descripción) |
| --- | --- | --- |
| TiposDocumento | TipoDocumento | DNI: Documento nacional de identidad (tarjeta física o credencial digital en dispositivos móviles); Libreta de enrolamiento; Libreta cívica; Pasaporte: Pasaporte del país de origen; Documento de viaje Mercosur: Documento de viaje admitido por la Decisión Mercosur en vigencia |
| TiposEntidadReparadora | TipoEntidadReparadora | Mecánico particular: Mecánico profesional independiente; Taller mecánico; Estación de servicio; Lubricentro: Lubricentro o entidades afines; Hogar: Servicios realizados en forma particular y por cuenta propia |
| TiposTelefono | TipoTelefono | Casa: Fijo, de línea; Móvil: Celular, smartphone; Trabajo: Fijo, laboral; Fax laboral; Fax personal; Localizador: Localizador o beeper |

`TiposFuenteEnergia` tiene la misma estructura y está en [Vehículos](vehiculos.md#tipofuenteenergia).
