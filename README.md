# Pp.PowerFx

Fork de [Microsoft Power Fx](https://github.com/microsoft/Power-Fx) dont le seul
objet est de **publier des paquets qui ouvrent leurs internes** aux assemblies
consommatrices, sans que celles-ci aient à publiciser l'IL ni à signer.

- Base upstream : Microsoft.PowerFx **1.8.1** — branche upstream `release/1.8`
  (commit `Cut public release 1.8.0`), conservée intacte sur `origin`.
- Branche de travail : `pp/1.8` (branche par défaut du dépôt).
- Paquets produits : `Pp.PowerFx.Core`, `Pp.PowerFx.Interpreter`,
  `Pp.PowerFx.Json`, versionnés `<version upstream>-pp.<révision fork>`
  (ex. `1.8.1-pp.1`).
- Licence : MIT (Copyright Microsoft Corporation), identique à upstream.

## Delta du fork

Aucun `.csproj` d'upstream n'est modifié. Tout le comportement du fork vient de
trois fichiers, plus une transformation mécanique rejouée à chaque rebase.

| Fichier | Rôle |
|---|---|
| `Directory.Build.targets` | signature, renommage assembly/paquet, version, métadonnées, injection de l'IVT, icône |
| `src/pp/AssemblyInfo.Pp.cs` | liste `InternalsVisibleTo` du fork |
| `scripts/apply-pp-delta.sh` | retire `, PublicKey=…` des `AssemblyProperties.cs` d'upstream |

### Signature coupée

Upstream signe ses assemblies (nom fort, signature différée) et déclare ses
`InternalsVisibleTo` avec une clé publique. Une assembly non signée ne peut pas
satisfaire un tel ami (`CS1726`) : le fork coupe donc le strong-naming
globalement (`SignAssembly`, `DelaySign`, `AssemblyOriginatorKeyFile`) et
`scripts/apply-pp-delta.sh` retire les `, PublicKey=…`. Les assemblies du fork
sortent en `PublicKeyToken=null`.

Corollaire : **le nom d'assembly des consommateurs est contractuel**. Renommer
`Pp.Canvas`, `PpFx` ou `pp-canvas` coupe l'accès aux internes ; c'est un
changement d'API, pas un détail de build.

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

```
Pp.Canvas, Pp.Canvas.Tests, PpFx, pp-canvas, PpCanvas.Tests   (consommateurs)
Pp.PowerFx.Interpreter, Pp.PowerFx.Json                       (inter-paquets)
```

Les deux dernières lignes sont indispensables : le renommage d'assembly de
`Core` fait que les IVT upstream (`Microsoft.PowerFx.Interpreter`,
`Microsoft.PowerFx.Json`) ne correspondent plus.

`Microsoft.PowerFx.Connectors`, `.Repl` et `.LanguageServerProtocol` ne sont
pas publiés : ils restent dans l'arbre, compilés contre `Pp.PowerFx.Core`, mais
ne sont pas packagés.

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

Les tests upstream dépendent de la culture du système : sur un poste Windows
français, environ 590 tests échouent sur des messages et noms d'affichage
localisés, **à l'identique sur `release/1.8` non modifié**. La CI les exécute
sur Linux en culture neutre, où la suite est verte. Pour comparer sur un poste
local, lancer la même commande dans un worktree de `origin/release/1.8`.

Deux exceptions dans le gate, toutes deux liées au runner et non au delta, et
listées explicitement dans les workflows :

- `CoreUtilExtensionTests.GetDetailedExceptionMessage_WebRequest` interroge
  `https://0.1.2.3` en attendant un « unreachable network » immédiat ; sans
  route sortante la connexion pend jusqu'au timeout `HttpClient` (100 s) ;
- `ResourceValidationTests.TestStringResourcesTryGetLocaleParam` attend
  `CultureNotFoundException` sur `"invalid-"` : NLS (Windows) la lève, ICU
  (Linux) accepte tout tag BCP-47 bien formé.

Les trois suites sont lancées même si l'une échoue, pour voir tous les échecs
d'un coup.

## Publication

Feed NuGet Forgejo, un feed par propriétaire :

```
https://forgejo.gdelaunay.fr/api/packages/gdelaunay/nuget/index.json
```

```bash
dotnet nuget push "artifacts/*.nupkg" \
  --source https://forgejo.gdelaunay.fr/api/packages/gdelaunay/nuget/index.json \
  --api-key "$FORGEJO_TOKEN"
```

Côté consommateur : `nuget.config` avec ce feed + nuget.org et un
`<packageSourceMapping>` routant `Pp.PowerFx.*` vers Forgejo, `*` vers
nuget.org ; référence épinglée (`[1.8.1-pp.1]`), jamais de range — une
préversion n'est retenue par NuGet que nommée explicitement.

Ne jamais publier une version du fork sans suffixe `-pp.N` : tous les `-pp.N`
trieraient dessous.

## CI

`.github/workflows/` (GitHub le lit nativement, Forgejo en repli) :

- `ci.yml` — sur push et pull request : build des trois libs et suite de tests
  upstream, sur Linux uniquement (les tests dépendent de la culture système) ;
- `release.yml` — sur étiquette `v*` : gate (tag == version calculée, puis les
  mêmes tests), pack, et `dotnet nuget push` vers le feed Forgejo
  (secret `FORGEJO_TOKEN`, permission *package write*).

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
6. Bump des versions chez les consommateurs (revue de diff, pas automatique).

## Reste hors périmètre

La sémantique canvas, l'assemblage du modèle d'app et le produit `Pp.Canvas`
vivent dans `Pp.Canvas`, pas ici. Toute divergence de comportement avec
upstream est un bug upstream ou une couche au-dessus.
