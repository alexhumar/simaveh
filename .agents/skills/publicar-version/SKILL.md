---
name: publicar-version
description: 'Publica versiones de SiMaVeh (simaveh, simaveh-ui y simaveh-e2e): revisa si develop tiene una versión lista para pasar a main, arma el PR, lo mergea con confirmación y crea el tag. Usar solo cuando el usuario pida publicar o liberar una versión, pasar develop a main, crear el tag de una versión o saber si hay algo pendiente de publicar.'
argument-hint: '[estado | mergear] [simaveh] [simaveh-ui] [simaveh-e2e]'
---

# Publicar una versión

Pasa a `main` la versión que está en `develop` y le crea el tag, en los tres repositorios del sistema (carpetas hermanas). El trabajo lo hace [scripts/publicar.mjs](scripts/publicar.mjs), que opera contra `origin` sin hacer checkout: no toca la rama ni los cambios locales.

## Qué pidió el usuario

| Pedido | Hasta dónde llegar |
| --- | --- |
| `/publicar-version` | Estado, PR y, **con su confirmación**, merge y tag. |
| `/publicar-version estado` | Solo informar. |
| `/publicar-version mergear` | Todo seguido: el pedido ya autoriza el merge y el tag. |

Si nombra repositorios, trabajar solo con esos. Sin nombres, con los tres.

## Pasos

Los comandos se ejecutan desde la raíz de `simaveh`. `--simular` muestra lo que haría `pr`, `mergear` o `tag` sin cambiar nada.

### 1. Estado

```bash
node .agents/skills/publicar-version/scripts/publicar.mjs estado
```

| Situación | Qué hacer |
| --- | --- |
| `LISTA` | Hay una versión nueva en `develop`: seguir con el paso 2. |
| `PR_ABIERTO` | Ya tiene PR. Si avisa que `develop` avanzó, repetir `pr`. Seguir con el paso 3. |
| `FALTA_TAG` | La versión ya está en `main`: ir al paso 4. |
| `AL_DIA` | Nada para publicar. |
| `SIN_VERSION_NUEVA` | `develop` tiene cambios con la misma versión que `main`. No publicar: informar qué cambió y que falta subir la versión. |
| `INCONSISTENTE` | `develop` tiene una versión menor que `main`. No publicar: informar. |

Si nada está `LISTA`, `PR_ABIERTO` ni `FALTA_TAG`, informarlo y terminar. Los avisos que aparecen debajo de cada repositorio se resuelven o se informan; no se saltean.

**Compatibilidad**: comprobar que el rango que declara `simaveh-e2e` incluya las versiones de la API y la UI que van a quedar en `main`. Si no las incluye, avisar antes de seguir.

### 2. PR

Leer lo que entra (`git -C ../<repo> log origin/main..origin/develop` y la fila de la versión en su historial) y escribir la descripción en un archivo temporal: qué trae la versión, qué tener en cuenta al desplegar (migraciones, configuración, compatibilidad) y qué se probó. No afirmar pruebas que no consten.

```bash
node .agents/skills/publicar-version/scripts/publicar.mjs pr <repo> --titulo "Versión X.Y.Z: <resumen>" --cuerpo <archivo>
```

Crea la rama `merge-develop-main-X.Y.Z` (`main` más `develop`) y su PR a `main`. `--pie` agrega una línea final al commit de merge, para la atribución del agente si corresponde.

Se detiene si hay conflictos, si `main` tiene cambios que no están en `develop`, si el tag ya existe o si falta la fila en el historial. Nada de eso se fuerza: se corrige en `develop`.

### 3. Merge

Pasar los links de los PR y pedir confirmación, salvo que el usuario ya haya pedido mergear. Orden: `simaveh`, `simaveh-ui`, `simaveh-e2e`.

```bash
node .agents/skills/publicar-version/scripts/publicar.mjs mergear <repo>
```

Usa merge commit, y solo si GitHub lo da por limpio. Si uno falla, no seguir con los que dependen de él.

### 4. Tag

```bash
node .agents/skills/publicar-version/scripts/publicar.mjs tag <repo>
```

Va **después del merge**: crea el tag anotado sobre el commit que publicó la versión en `main` y lo sube. Los nombres son `SMV_X.Y.Z` (API), `SMVUI_X.Y.Z` (UI) y `SMVE2E_X.Y.Z` (e2e). Un tag existente no se mueve ni se borra.

### 5. Cierre

Repetir `estado` (todo tiene que quedar `AL_DIA`) e informar versión, PR y tag de cada repositorio.
