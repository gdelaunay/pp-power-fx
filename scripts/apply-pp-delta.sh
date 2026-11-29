#!/usr/bin/env bash
# Delta Pp.PowerFx, partie mécanique : à rejouer après chaque rebase upstream.
#
# Upstream signe ses assemblies et déclare ses InternalsVisibleTo avec une clé
# publique (`..., PublicKey=...`). Or une assembly non signée ne satisfait pas
# un tel ami (CS1726). Directory.Build.targets coupe SignAssembly, ce script
# retire donc la clé : il reste un InternalsVisibleTo nu, valable entre
# assemblies non signées.
#
# Idempotent : relancer le script sur un arbre déjà traité ne change rien.
set -euo pipefail

cd "$(dirname "$0")/.."

files=()
while IFS= read -r file; do
  files+=("$file")
done < <(find src -name AssemblyProperties.cs -type f | sort)

for file in "${files[@]}"; do
  sed -i -E 's/, PublicKey=[0-9a-fA-F]+//g' "$file"
done

echo "${#files[@]} AssemblyProperties.cs traités (PublicKey retirés)."
