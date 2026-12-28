#!/bin/sh
# Backups de la base de SiMaVeh. Corre en el servicio "backup" (compose.yaml):
#   diario               cada vez que el ultimo backup diario tiene mas de un dia, hace uno (queda corriendo)
#   guardar <motivo>     hace un backup ahora
#   restaurar <archivo>  reemplaza la base por un backup de la carpeta (la aplicacion tiene que estar detenida)
# Los archivos se llaman simaveh-<motivo>-<fecha>.dump, y se conservan los 14 ultimos de cada motivo.
set -eu

CARPETA=/backups
CONSERVAR=14

guardar() {
  motivo=$1
  archivo="simaveh-$motivo-$(date +%Y%m%d-%H%M%S).dump"
  # Con otro nombre hasta terminar y verificarlo: un .dump siempre es un backup completo.
  pg_dump --format=custom --file="$CARPETA/$archivo.parcial" || return 1
  pg_restore --list "$CARPETA/$archivo.parcial" > /dev/null || return 1
  mv "$CARPETA/$archivo.parcial" "$CARPETA/$archivo" || return 1
  echo "Backup guardado: $archivo"
  ls -1 "$CARPETA"/simaveh-"$motivo"-*.dump | sort -r | tail -n +$((CONSERVAR + 1)) | while read -r viejo; do rm -f "$viejo"; done
}

# La API crea las tablas al arrancar por primera vez. La cuenta de administrador es lo ultimo que carga: antes de eso,
# un backup saldria vacio o incompleto.
base_lista() {
  [ "$(psql --quiet --tuples-only --no-align --command='SELECT count(*) > 0 FROM "AspNetUserRoles"' 2> /dev/null)" = t ]
}

restaurar() {
  origen="$CARPETA/$1"
  [ -f "$origen" ] || { echo "No existe el backup: $1" >&2; exit 1; }
  # Se restaura en una base nueva y recien al final se reemplaza la actual: si algo falla, la actual queda intacta.
  dropdb --if-exists --force simaveh_restaurada
  createdb simaveh_restaurada
  pg_restore --exit-on-error --no-owner --dbname=simaveh_restaurada "$origen"
  dropdb --if-exists --force --maintenance-db=postgres simaveh
  psql --quiet --set=ON_ERROR_STOP=1 --dbname=postgres --command='ALTER DATABASE simaveh_restaurada RENAME TO simaveh'
  echo "Base restaurada desde: $1"
}

case "${1:-}" in
  diario)
    while true; do
      if ! base_lista; then
        sleep 15
        continue
      fi
      if [ -z "$(find "$CARPETA" -name 'simaveh-diario-*.dump' -mmin -1440)" ]; then
        guardar diario || echo "No se pudo hacer el backup; se reintenta en 15 minutos." >&2
      fi
      sleep 900
    done
    ;;
  guardar) guardar "${2:-manual}" ;;
  restaurar) restaurar "${2:?Falta el nombre del archivo}" ;;
  *) echo "Uso: datos.sh diario | guardar <motivo> | restaurar <archivo>" >&2; exit 1 ;;
esac
