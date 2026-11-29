// CI (release.yml) : crée la release du tag sur la forge courante et y attache
// les .nupkg produits — Forgejo (API Gitea, upload multipart) ou GitHub (API
// REST + uploads). Les deux fournissent le même contexte (GITHUB_SERVER_URL,
// GITHUB_REPOSITORY, GITHUB_REF_NAME, GITHUB_TOKEN) ; c'est server_url qui
// départage, comme dans le fork voisin zra.
//
//   node scripts/ci-release.mjs --dir artifacts
//
// Idempotent : release créée si absente, asset de même nom remplacé (re-run du
// tag). Les paquets poussés sur le feed NuGet Forgejo restent la source
// d'installation ; les assets sont là pour l'archive et la traçabilité.

import { readdirSync, readFileSync } from 'node:fs'
import { join, resolve } from 'node:path'

const arg = (name) => {
  const i = process.argv.indexOf(name)
  return i > -1 ? process.argv[i + 1] : null
}

const server = process.env.GITHUB_SERVER_URL || 'https://github.com'
const repo = process.env.GITHUB_REPOSITORY
const tag = process.env.GITHUB_REF_NAME
const token = process.env.GITHUB_TOKEN
const dir = resolve(arg('--dir') || 'artifacts')

if (!repo || !tag || !token) {
  console.error('Contexte CI manquant (GITHUB_REPOSITORY, GITHUB_REF_NAME, GITHUB_TOKEN).')
  process.exit(1)
}

const github = server.includes('github.com')
const base = github ? 'https://api.github.com' : `${server}/api/v1`
const headers = {
  authorization: github ? `Bearer ${token}` : `token ${token}`,
  accept: 'application/json',
}

const version = tag.replace(/^v/, '')
const feed = `${server}/api/packages/${repo.split('/')[0]}/nuget/index.json`
const body = [
  `Paquets NuGet \`Pp.PowerFx.Core\`, \`Pp.PowerFx.Interpreter\` et \`Pp.PowerFx.Json\` en version \`${version}\`.`,
  '',
  '```xml',
  `<PackageReference Include="Pp.PowerFx.Interpreter" Version="[${version}]" />`,
  '```',
  '',
  `Source : \`${feed}\` — voir le README pour la configuration NuGet.`,
  '',
  'Fichiers `.nupkg` ci-dessous pour archive ; le feed reste le canal d\'installation.',
].join('\n')

const api = (path, options = {}) =>
  fetch(`${base}${path}`, { ...options, headers: { ...headers, ...options.headers } })

// Release du tag : créée si absente (un re-run la retrouve telle quelle).
let release
const found = await api(`/repos/${repo}/releases/tags/${encodeURIComponent(tag)}`)
if (found.ok) {
  release = await found.json()
} else {
  const created = await api(`/repos/${repo}/releases`, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ tag_name: tag, name: `Pp.PowerFx ${version}`, body }),
  })
  if (created.ok) release = await created.json()
  else {
    const retry = await api(`/repos/${repo}/releases/tags/${encodeURIComponent(tag)}`)
    if (!retry.ok) throw new Error(`Release impossible : ${created.status} ${await created.text()}`)
    release = await retry.json()
  }
}
console.log(`Release ${tag} : id ${release.id} (${github ? 'GitHub' : 'Forgejo'}).`)

const files = readdirSync(dir).filter((f) => f.endsWith('.nupkg')).sort()
if (files.length === 0) throw new Error(`Aucun .nupkg dans ${dir}.`)

// Asset du même nom (re-run du tag) : supprimé avant ré-upload.
const listed = await api(`/repos/${repo}/releases/${release.id}/assets?per_page=100`)
const existing = listed.ok ? await listed.json() : []
for (const asset of Array.isArray(existing) ? existing : []) {
  if (!files.includes(asset.name)) continue
  const path = github
    ? `/repos/${repo}/releases/assets/${asset.id}`
    : `/repos/${repo}/releases/${release.id}/assets/${asset.id}`
  await api(path, { method: 'DELETE' })
  console.log(`Asset ${asset.name} existant supprimé (re-run).`)
}

for (const name of files) {
  const bytes = readFileSync(join(dir, name))
  let upload
  if (github) {
    upload = await fetch(
      `https://uploads.github.com/repos/${repo}/releases/${release.id}/assets?name=${encodeURIComponent(name)}`,
      { method: 'POST', headers: { ...headers, 'content-type': 'application/octet-stream' }, body: bytes },
    )
  } else {
    const form = new FormData()
    form.append('attachment', new Blob([bytes]), name)
    upload = await api(`/repos/${repo}/releases/${release.id}/assets`, { method: 'POST', body: form })
  }
  if (!upload.ok) throw new Error(`Upload ${name} : ${upload.status} ${await upload.text()}`)
  console.log(`✓ ${name} (${bytes.length} octets) attaché à ${tag}.`)
}
