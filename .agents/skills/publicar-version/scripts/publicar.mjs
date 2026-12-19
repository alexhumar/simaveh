// Publica versiones de SiMaVeh: PR de develop a main, merge y tag. Uso y reglas en ../SKILL.md.
// Trabaja contra origin, sin checkout: no toca la rama ni los archivos de las copias locales.
import { execFile, execFileSync, spawnSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { promisify } from 'node:util';

const REPOS = {
  simaveh: { archivo: 'Directory.Build.props', historial: 'specs/09-versionado.md', tag: 'SMV_' },
  'simaveh-ui': { archivo: 'package.json', historial: 'specs/11-versionado.md', tag: 'SMVUI_' },
  'simaveh-e2e': { archivo: 'package.json', historial: 'specs/versionado.md', tag: 'SMVE2E_' },
};
const PREFIJO_RAMA = 'merge-develop-main-';
const CAMPOS_PR = 'number,url,headRefName,headRefOid,isDraft,mergeable,mergeStateStatus,reviewDecision,statusCheckRollup';

/** Situación de un repositorio. Función pura: recibe los datos ya leídos. */
export function clasificar({ versionMain, versionDevelop, difieren, tagMain, hayPr }) {
  if (hayPr) return 'PR_ABIERTO';
  if (!difieren) return tagMain ? 'AL_DIA' : 'FALTA_TAG';
  const orden = compararVersiones(versionDevelop, versionMain);
  if (orden > 0) return 'LISTA';
  return orden === 0 ? 'SIN_VERSION_NUEVA' : 'INCONSISTENTE';
}

export function compararVersiones(a, b) {
  const [x, y] = [a, b].map((v) => v.split('.').map(Number));
  return x[0] - y[0] || x[1] - y[1] || x[2] - y[2];
}

class Repositorio {
  constructor(nombre, carpetaBase) {
    if (!REPOS[nombre]) throw new Error(`Repositorio desconocido: ${nombre}. Opciones: ${Object.keys(REPOS).join(', ')}.`);
    Object.assign(this, REPOS[nombre], { nombre, prefijoTag: REPOS[nombre].tag, ruta: join(carpetaBase, nombre) });
    if (!existsSync(join(this.ruta, '.git'))) throw new Error(`No existe el repositorio ${this.ruta}.`);
    this.git('fetch', '--quiet', '--prune', 'origin');
    // --prune puede no traer tags de commits ya conocidos.
    this.git('fetch', '--quiet', 'origin', '--tags');
  }

  git(...args) {
    return execFileSync('git', args, { cwd: this.ruta, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
  }

  gitOk(...args) {
    return spawnSync('git', args, { cwd: this.ruta, stdio: 'ignore' }).status === 0;
  }

  gh(...args) {
    return execFileSync(rutaGh(), args, { cwd: this.ruta, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
  }

  version(ref) {
    const texto = this.git('show', `${ref}:${this.archivo}`);
    const version = this.archivo.endsWith('.json') ? JSON.parse(texto).version : /<Version>(.+?)<\/Version>/.exec(texto)?.[1];
    if (!/^\d+\.\d+\.\d+$/.test(version ?? '')) throw new Error(`${this.nombre}: versión no reconocida en ${ref} (${version}).`);
    return version;
  }

  nombreTag(version) {
    return `${this.prefijoTag}${version}`;
  }

  existeTag(version) {
    return this.gitOk('rev-parse', '--verify', '--quiet', `refs/tags/${this.nombreTag(version)}`);
  }

  prAbierto() {
    const prs = JSON.parse(this.gh('pr', 'list', '--base', 'main', '--state', 'open', '--limit', '100', '--json', CAMPOS_PR));
    const propios = prs.filter((pr) => pr.headRefName.startsWith(PREFIJO_RAMA) || pr.headRefName === 'develop');
    if (propios.length > 1) throw new Error(`${this.nombre}: hay más de un PR de publicación abierto: ${propios.map((p) => p.url).join(', ')}.`);
    return propios[0];
  }

  estado() {
    const versionMain = this.version('origin/main');
    const versionDevelop = this.version('origin/develop');
    const difieren = !this.gitOk('diff', '--quiet', 'origin/main', 'origin/develop');
    const pr = this.prAbierto();
    const tagMain = this.existeTag(versionMain);
    const situacion = clasificar({ versionMain, versionDevelop, difieren, tagMain, hayPr: Boolean(pr) });
    const avisos = [];
    if (!tagMain && situacion !== 'FALTA_TAG') avisos.push(`main está en ${versionMain} y no tiene el tag ${this.nombreTag(versionMain)}`);
    if (['LISTA', 'PR_ABIERTO'].includes(situacion)) {
      if (this.existeTag(versionDevelop)) avisos.push(`ya existe el tag ${this.nombreTag(versionDevelop)}`);
      const fila = new RegExp(`^\\| (\\*\\*)?${versionDevelop.replaceAll('.', '\\.')}(\\*\\*)? `, 'm');
      if (!fila.test(this.git('show', `origin/develop:${this.historial}`)))
        avisos.push(`falta la fila ${versionDevelop} en ${this.historial}`);
    }
    if (pr && !this.contieneDevelop(pr)) avisos.push('develop avanzó después de armar el PR: volver a ejecutar "pr"');
    if (pr && pr.headRefName !== 'develop' && pr.headRefName !== PREFIJO_RAMA + versionDevelop)
      avisos.push(`el PR abierto es de otra versión (${pr.headRefName})`);
    return { versionMain, versionDevelop, situacion, pr, avisos };
  }

  contieneDevelop(pr) {
    return this.gitOk('merge-base', '--is-ancestor', 'origin/develop', pr.headRefOid);
  }

  /** Crea (o actualiza) la rama de publicación y su PR. */
  armarPr({ titulo, cuerpo, pie, simular }) {
    const { versionDevelop, situacion, pr, avisos } = this.estado();
    if (!['LISTA', 'PR_ABIERTO'].includes(situacion)) throw new Error(`${this.nombre}: no hay una versión para publicar (${situacion}).`);
    const bloqueantes = avisos.filter((a) => /ya existe el tag|falta la fila|de otra versión/.test(a));
    if (bloqueantes.length) throw new Error(`${this.nombre}: ${bloqueantes.join('; ')}.`);
    if (pr && this.contieneDevelop(pr)) return `${this.nombre}: el PR ya está al día: ${pr.url}`;
    if (pr?.headRefName === 'develop') return `${this.nombre}: el PR sale directo de develop: ${pr.url}`;
    if (!pr && !(titulo && cuerpo)) throw new Error('Faltan --titulo y --cuerpo.');

    const rama = PREFIJO_RAMA + versionDevelop;
    const remota = `refs/remotes/origin/${rama}`;
    const base = this.gitOk('rev-parse', '--verify', '--quiet', remota) ? remota : 'origin/main';
    if (!(base === remota && this.gitOk('merge-base', '--is-ancestor', 'origin/develop', remota))) {
      const merge = spawnSync('git', ['merge-tree', '--write-tree', base, 'origin/develop'], { cwd: this.ruta, encoding: 'utf8' });
      if (merge.status !== 0) throw new Error(`${this.nombre}: el merge de develop tiene conflictos:\n${merge.stdout}${merge.stderr}`);
      const arbol = merge.stdout.trim();
      if (arbol !== this.git('rev-parse', 'origin/develop^{tree}'))
        throw new Error(`${this.nombre}: main tiene cambios que no están en develop. Llevarlos a develop antes de publicar.`);
      if (simular) return `${this.nombre}: se crearía ${rama} y su PR a main (sin conflictos, idéntico a develop).`;
      const mensajes = ['-m', `Merge branch 'develop' into ${rama}`, ...(pie ? ['-m', pie] : [])];
      const commit = this.git('commit-tree', arbol, '-p', base, '-p', 'origin/develop', ...mensajes);
      this.git('push', '--quiet', 'origin', `${commit}:refs/heads/${rama}`);
    }
    if (simular) return `${this.nombre}: la rama ${rama} ya existe y está al día; se crearía su PR.`;
    if (pr) return `${this.nombre}: PR actualizado con develop: ${pr.url}`;
    return `${this.nombre}: PR creado: ${this.gh('pr', 'create', '--base', 'main', '--head', rama, '--title', titulo, '--body-file', resolve(cuerpo))}`;
  }

  async mergear({ simular }) {
    let { pr, avisos } = this.estado();
    if (!pr) throw new Error(`${this.nombre}: no hay un PR de publicación abierto.`);
    if (avisos.length) throw new Error(`${this.nombre}: ${avisos.join('; ')}.`);
    // GitHub calcula si se puede mergear en segundo plano.
    for (let i = 0; i < 10 && pr.mergeable === 'UNKNOWN'; i++) {
      await new Promise((listo) => setTimeout(listo, 2000));
      pr = this.prAbierto();
    }
    if (pr.isDraft || pr.mergeable !== 'MERGEABLE' || pr.mergeStateStatus !== 'CLEAN' || pr.reviewDecision === 'CHANGES_REQUESTED')
      throw new Error(`${this.nombre}: el PR no está listo (${pr.mergeable}, ${pr.mergeStateStatus}, borrador: ${pr.isDraft}, revisión: ${pr.reviewDecision || 'ninguna'}): ${pr.url}`);
    if (simular) return `${this.nombre}: se mergearía ${pr.url}`;
    this.gh('pr', 'merge', String(pr.number), '--merge', '--match-head-commit', pr.headRefOid);
    return `${this.nombre}: PR mergeado: ${pr.url}`;
  }

  /** Crea el tag de la versión de main, en el commit que la publicó. */
  crearTag({ simular }) {
    const version = this.version('origin/main');
    const tag = this.nombreTag(version);
    if (this.existeTag(version)) return `${this.nombre}: el tag ${tag} ya existe.`;
    const commit = this.commitDePublicacion(version);
    const detalle = `${tag} en ${this.git('log', '-1', '--format=%h %s', commit)}`;
    if (simular) return `${this.nombre}: se crearía ${detalle}`;
    this.git('tag', '-a', tag, '-m', `Version ${version}`, commit);
    this.git('push', '--quiet', 'origin', `refs/tags/${tag}`);
    return `${this.nombre}: tag creado: ${detalle}`;
  }

  /** El primer commit de main (siguiendo los merges) que tiene esa versión. */
  commitDePublicacion(version, desde = 'origin/main') {
    let resultado;
    for (const commit of this.git('rev-list', '--first-parent', desde).split('\n')) {
      if (!this.gitOk('cat-file', '-e', `${commit}:${this.archivo}`) || this.version(commit) !== version) break;
      resultado = commit;
    }
    return resultado;
  }
}

function rutaGh() {
  if (spawnSync('gh', ['--version'], { stdio: 'ignore' }).status === 0) return 'gh';
  const instalado = join(process.env.ProgramFiles ?? 'C:/Program Files', 'GitHub CLI', 'gh.exe');
  if (existsSync(instalado)) return instalado;
  throw new Error('No se encontró GitHub CLI (gh).');
}

function leerArgumentos(args) {
  const opciones = { repos: [] };
  for (let i = 0; i < args.length; i++) {
    if (args[i] === '--simular') opciones.simular = true;
    else if (['--titulo', '--cuerpo', '--pie', '--base'].includes(args[i])) opciones[args[i].slice(2)] = args[++i];
    else if (args[i].startsWith('--')) throw new Error(`Opción desconocida: ${args[i]}`);
    else opciones.repos.push(args[i]);
  }
  return opciones;
}

async function principal([accion, ...resto]) {
  const opciones = leerArgumentos(resto);
  // .agents/skills/publicar-version/scripts -> raíz del repositorio -> carpeta que contiene los repositorios
  const base = opciones.base ?? resolve(dirname(fileURLToPath(import.meta.url)), '../../../../..');

  if (accion === 'estado') {
    const nombres = opciones.repos.length ? opciones.repos : Object.keys(REPOS);
    if (nombres.length > 1) {
      // Un proceso por repositorio, en paralelo: casi todo el tiempo es espera de red.
      const este = fileURLToPath(import.meta.url);
      const consultas = nombres.map((n) => promisify(execFile)(process.execPath, [este, 'estado', n, '--base', base]));
      for (const r of await Promise.allSettled(consultas)) {
        if (r.status === 'fulfilled') process.stdout.write(r.value.stdout);
        else {
          process.stderr.write(r.reason.stderr || `ERROR: ${r.reason.message}\n`);
          process.exitCode = 1;
        }
      }
      return;
    }
    for (const nombre of nombres) {
      const repo = new Repositorio(nombre, base);
      const { versionMain, versionDevelop, situacion, pr, avisos } = repo.estado();
      console.log(`${nombre}: ${situacion} | main ${versionMain} | develop ${versionDevelop}${pr ? ` | ${pr.url}` : ''}`);
      avisos.forEach((aviso) => console.log(`  - ${aviso}`));
      if (nombre === 'simaveh-e2e')
        console.log(`  compatibilidad en develop: ${JSON.stringify(JSON.parse(repo.git('show', 'origin/develop:package.json')).compatibilidad)}`);
    }
    return;
  }

  const acciones = { pr: 'armarPr', mergear: 'mergear', tag: 'crearTag' };
  if (!acciones[accion] || opciones.repos.length !== 1)
    throw new Error('Uso: publicar.mjs estado [repo...] | pr <repo> --titulo <t> --cuerpo <archivo> [--pie <texto>] | mergear <repo> | tag <repo>   [--simular]');
  console.log(await new Repositorio(opciones.repos[0], base)[acciones[accion]](opciones));
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) {
  principal(process.argv.slice(2)).catch((error) => {
    console.error(`ERROR: ${error.stderr?.toString().trim() || error.message}`);
    process.exitCode = 1;
  });
}
