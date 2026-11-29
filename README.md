<div align="center">

<img src="pp-powerfx.svg" alt="Pp.PowerFx" width="88" height="88" />

# Pp.PowerFx

**Fork de Microsoft Power Fx 1.8.1, socle du runtime [`Pp.Canvas`](https://forgejo.gdelaunay.fr/gdelaunay/pp-canvas).**

[![CI](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/actions/workflows/ci.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/actions)
[![Release workflow](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/actions/workflows/release.yml/badge.svg)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/releases)
[![Release](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Frepos%2Fgdelaunay%2Fpp-power-fx%2Freleases%2Flatest&query=%24.tag_name&label=release&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/releases)
[![Base](https://img.shields.io/badge/base-Power%20Fx%201.8.1-7E2159)](https://github.com/microsoft/Power-Fx)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[**Upstream**](https://github.com/microsoft/Power-Fx) · [**Releases**](https://forgejo.gdelaunay.fr/gdelaunay/pp-power-fx/releases) · [**Paquets**](https://forgejo.gdelaunay.fr/gdelaunay/-/packages) · [**Delta du fork**](#delta-du-fork) · [**Build et tests**](#build-tests-pack) · [**Publication**](#publication) · [**CI**](#ci) · [**Rebase**](#rebase-sur-une-nouvelle-release-upstream)

</div>

---

Fork **non officiel** de [Microsoft Power Fx](https://github.com/microsoft/Power-Fx) :
« Power Fx » reste la propriété de Microsoft, ce dépôt n'étant ni affilié ni
approuvé par Microsoft.

Il distribue `Pp.PowerFx.Core`, `.Interpreter` et `.Json` avec leurs internes
ouverts aux assemblies autorisées : les consommateurs prennent une
`PackageReference` et rien d'autre, ni publicisation IL ni signature forte.

| | |
|---|---|
| **Base upstream** | Microsoft.PowerFx **1.8.1** — branche `release/1.8`, conservée intacte sur `origin` |
| **Branche de travail** | `pp/1.8` (branche par défaut du dépôt) |
| **Paquets** | `Pp.PowerFx.Core`, `Pp.PowerFx.Interpreter`, `Pp.PowerFx.Json` — `<version upstream>-pp.<révision fork>` (ex. `1.8.1-pp.1`) |
| **Licence** | MIT (Copyright Microsoft Corporation), identique à upstream |
| **Langage et documentation** | [dépôt upstream](https://github.com/microsoft/Power-Fx) (`docs/`) ; ce dépôt ne contient que le delta de packaging |

## Paquets

| Paquet | Version publiée |
|------|------------------|
| `Pp.PowerFx.Core` | [![NuGet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.PowerFx.Core&query=%24%5B0%5D.version&label=Latest&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.powerfx.core) |
| `Pp.PowerFx.Interpreter` | [![NuGet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.PowerFx.Interpreter&query=%24%5B0%5D.version&label=Latest&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.powerfx.interpreter) |
| `Pp.PowerFx.Json` | [![NuGet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fforgejo.gdelaunay.fr%2Fapi%2Fv1%2Fpackages%2Fgdelaunay%3Ftype%3Dnuget%26q%3DPp.PowerFx.Json&query=%24%5B0%5D.version&label=Latest&logo=nuget&color=C93C71)](https://forgejo.gdelaunay.fr/gdelaunay/-/packages/nuget/pp.powerfx.json) |
| `Microsoft.PowerFx.Transport.Attributes` | [![NuGet](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fazuresearch-usnc.nuget.org%2Fquery%3Fq%3DPackageId%253AMicrosoft.PowerFx.Transport.Attributes%26take%3D1&query=%24.data%5B0%5D.version&label=Latest&logo=nuget&color=7E2159)](https://www.nuget.org/packages/Microsoft.PowerFx.Transport.Attributes/) |

Versionnés `<version upstream>-pp.<révision fork>` (ex. `1.8.1-pp.1`) et publiés
sur le feed Forgejo. `Microsoft.PowerFx.Transport.Attributes` reste celui de
nuget.org, en `1.8.1` ; les autres projets de la solution (`Connectors`, `Repl`,
`LanguageServerProtocol`) ne sont pas publiés.

## Delta du fork

Aucun `.csproj` d'upstream n'est modifié. Tout le comportement du fork vient de
quatre fichiers, plus une transformation mécanique rejouée à chaque rebase.

| Fichier | Rôle |
|---|---|
| `Directory.Build.targets` | signature, renommage assembly/paquet, version, métadonnées, injection de l'IVT, icône |
| `src/pp/AssemblyInfo.Pp.cs` | liste `InternalsVisibleTo` du fork |
| `src/pp/TestCulture.cs` | fige à `en-US` la culture des assemblies de test (voir section Tests) |
| `scripts/apply-pp-delta.sh` | retire `, PublicKey=…` des `AssemblyProperties.cs` d'upstream |

### Signature coupée

Upstream signe ses assemblies (nom fort, signature différée) et déclare ses
`InternalsVisibleTo` avec une clé publique. Une assembly non signée ne peut pas
satisfaire un tel ami (`CS1726`) : le fork coupe donc le strong-naming
globalement (`SignAssembly`, `DelaySign`, `AssemblyOriginatorKeyFile`) et
`scripts/apply-pp-delta.sh` retire les `, PublicKey=…`. Les assemblies du fork
sortent en `PublicKeyToken=null` : un ami n'est plus identifié par (nom, clé)
mais par son seul nom simple.

### Renommage assembly et paquet

Pour `Microsoft.PowerFx.Core`, `.Interpreter` et `.Json` :

- `AssemblyName` / `PackageId` : `Pp.PowerFx.*` (évite le conflit muet avec les
  assemblies officielles de même nom) ;
- `RootNamespace` **figé** à `Microsoft.PowerFx.*` : les noms de ressources
  manifestes embarquées en dépendent (`StringResources` charge
  `Microsoft.PowerFx.Core.strings.PowerFxResources`, `RuntimeStringResources`
  charge `Microsoft.PowerFx.Interpreter.strings.PowerFxRuntimeResources`) ;
- `TargetName` / `TargetPath` / `DocumentationFile` réalignés : ils sont déjà
  calculés quand `Directory.Build.targets` est importé, sinon le `.dll` du
  paquet garde le nom upstream ;
- namespaces C# inchangés (`Microsoft.PowerFx.*`) : aucun `using` à retoucher
  chez les consommateurs ;
- métadonnées de paquet : `RepositoryUrl`, `PackageProjectUrl`, description
  « fork de … 1.8.1 ».

`Microsoft.PowerFx.Transport.Attributes` n'est pas republié : `Pp.PowerFx.Core`
dépend du paquet officiel `1.8.1` de nuget.org.

### InternalsVisibleTo

`src/pp/AssemblyInfo.Pp.cs` est compilé dans les trois paquets et déclare :

```text
Pp.Canvas, Pp.Canvas.Tests, PpFx, pp-canvas, PpCanvas.Tests   (consommateurs)
Pp.PowerFx.Interpreter, Pp.PowerFx.Json                       (inter-paquets)
```

Les deux dernières lignes sont indispensables : le renommage d'assembly de
`Core` fait que les IVT upstream (`Microsoft.PowerFx.Interpreter`,
`Microsoft.PowerFx.Json`) ne correspondent plus.

`Microsoft.PowerFx.Connectors`, `.Repl` et `.LanguageServerProtocol` ne sont
pas publiés : ils restent dans l'arbre, compilés contre `Pp.PowerFx.Core`, mais
ne sont pas packagés.

Une liste nominative plutôt que des internes passés en `public` : `Core` compte
681 types `internal`, qu'il faudrait patcher un par un dans les fichiers les
plus remaniés d'upstream (conflits à chaque rebase) et qui casseraient
`PublicSurfaceTests`, qui vérifie la surface publique exacte. Coût de l'IVT :
une ligne par consommateur, dans un fichier à nous.

Corollaire de cette liste nominative : **le nom d'assembly des consommateurs
est contractuel**. Renommer `Pp.Canvas`, `PpFx` ou `pp-canvas` coupe l'accès aux
internes ; c'est un changement d'API, pas un détail de build.

### Internes additionnels ouverts (pp.2)

L'IVT n'ouvre que les membres `internal`. Le moteur canvas (Pp.Canvas, extrait
du runtimes) touchait des membres que l'ancienne publicization IL ouvrait aussi —
`private`, inaccessible par IVT. Ils passent en `internal`, chaque ligne justifiée
par son consommateur :

| Fichier upstream | Membre | Pourquoi |
|---|---|---|
| `Core/Public/Values/CollectionTableValue.cs` | `_sourceMutableIndex` : `private` → `internal` | lu par la gestion des sources mutables du moteur canvas |
| `Interpreter/Values/LambdaFormulaValue.cs` | `_tree`, `_runner`, `_context` : `private` → `internal` | réévaluation d'un lambda dans la portée d'une ligne de galerie (`InRow`) |

Élargir ces membres plutôt que tout exposer : accès minimal, auditable ligne par
ligne, rien de devenu API publique. À rejouer en cas de conflit au rebase — deux
fichiers, jamais remaniés par upstream.

Un cas à part : surcharger un membre `private protected` d'une autre assembly
est légal (mêmes modificateurs déclarés) — c'est ainsi que `PpCanvas.Typing.StudioEngine`
_surcharge_ `Engine.CreateResolver` sans aucun delta ici ; l'_invocation_ directe,
elle, reste interdite : le consommateur construit son résolveur deux fois, une
pour l'override, une pour ses propres appels.

## Build, tests, pack

Prérequis : SDK .NET 10 (les tests ciblent net7.0, le runtime 7.0 suffit pour
les exécuter).

```bash
# libs
for p in Core Interpreter Json; do
  dotnet build "src/libraries/Microsoft.PowerFx.$p/Microsoft.PowerFx.$p.csproj" -c Release
done

# suite upstream (non-régression du delta)
for t in Core Interpreter Json; do
  dotnet test "src/tests/.Net7.0/Microsoft.PowerFx.$t.Tests/Microsoft.PowerFx.$t.Tests.csproj" -c Release
done

# paquets
for p in Core Interpreter Json; do
  dotnet pack "src/libraries/Microsoft.PowerFx.$p/Microsoft.PowerFx.$p.csproj" -c Release -o artifacts
done
```

Les tests upstream tournent sur Windows, comme upstream (`src/build/yaml/
powerfx-ci.yml`) : la suite n'est pas portable (NLS vs ICU, chemins, `\r\n`,
messages réseau localisés). Le runner Windows étant un poste en fr-FR,
`src/pp/TestCulture.cs` est compilé dans chaque assembly de test (`net7.0`) et
fige `CultureInfo.DefaultThreadCurrentCulture` / `CurrentUICulture` à `en-US` :
sans ça, environ 586 tests échouent sur des messages et des noms d'affichage
localisés, y compris sur `release/1.8` non modifié. Les tests qui changent
explicitement de culture (validation des `fr-FR`, etc.) ne sont pas affectés.

Un seul test reste dépendant de l'environnement et est exclu dans les
workflows : `CoreUtilExtensionTests.GetDetailedExceptionMessage_WebRequest`
compare le message d'une `SocketException`, localisé par **l'OS** et non par
.NET — il ne passe que sur un Windows en anglais.

## Publication

Feed NuGet Forgejo, rattaché au propriétaire `gdelaunay` :

```
https://forgejo.gdelaunay.fr/api/packages/gdelaunay/nuget/index.json
```

```bash
for pkg in artifacts/*.nupkg; do
  dotnet nuget push "$pkg" \
    --source https://forgejo.gdelaunay.fr/api/packages/gdelaunay/nuget/index.json \
    --api-key "$NUGET_TOKEN" \
    --no-symbols
done
```

Forgejo n'accepte pas les symbol packages (`.snupkg`) : les projets publiés sont
configurés sans (`IncludeSymbols=false`) et le push passe `--no-symbols`.

Côté consommateur : `nuget.config` avec ce feed + nuget.org et un
`<packageSourceMapping>` routant `Pp.PowerFx.*` vers Forgejo, `*` vers
nuget.org ; référence épinglée (`[1.8.1-pp.1]`), jamais de range — une
préversion n'est retenue par NuGet que nommée explicitement.

Ne jamais publier une version du fork sans suffixe `-pp.N` : tous les `-pp.N`
trieraient dessous.

## CI

`.github/workflows/` (GitHub le lit nativement, Forgejo en repli) :

- `ci.yml` — sur push et pull request : build des trois libs et suite de tests
  upstream, sur le runner Windows (plateforme d'upstream) ;
- `release.yml` — sur étiquette `v*` : gate (tag == version calculée, puis les
  mêmes tests), pack, `dotnet nuget push` vers le feed Forgejo (secret
  `NUGET_TOKEN`, permission *package write*), puis création de la release du tag
  avec les `.nupkg` en assets (`scripts/ci-release.mjs`, API Gitea/Forgejo ou
  GitHub selon `GITHUB_SERVER_URL`).

Les trois suites sont lancées même si l'une échoue, pour exposer tous les échecs en
un seul passage.

L'étiquette doit valoir la version calculée (`v1.8.1-pp.1` → `1.8.1-pp.1`), le
gate échoue sinon.

## Rebase sur une nouvelle release upstream

1. `git fetch upstream --tags` ; nouveau tag de release (ex. `v1.8.2`) →
   branche `pp/1.8` rebasée sur `upstream/release/1.8` via un worktree ou
   `git rebase --onto`.
2. Rejouer le delta mécanique : `bash scripts/apply-pp-delta.sh` (retrait des
   `PublicKey=…`). Les autres fichiers du delta sont les nôtres : ils ne
   devraient produire aucun conflit. Un conflit ici signale un delta trop gros.
3. Mettre à jour `UpstreamVersion` dans `Directory.Build.targets` et remettre
   `ForkRevision` à `1`.
4. `dotnet test` complet (voir ci-dessus ; comparer à la baseline upstream si
   la machine n'est pas en culture neutre).
5. Tag `v<version>-pp.1`, push : la CI packe et publie.
6. Mettre à jour les versions chez les consommateurs (revue de diff, pas automatique).

## Reste hors périmètre

La sémantique canvas, l'assemblage du modèle d'app et le produit `Pp.Canvas`
vivent dans `Pp.Canvas`, pas ici. Toute divergence de comportement avec
upstream est un bug upstream ou une couche au-dessus.
