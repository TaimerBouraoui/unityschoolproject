# IntIAB3Spring

Projet Unity pour les exercices/cours `IntIAB3Spring`.

## Version Unity

- Unity `6000.3.15f1`
- Pipeline URP
- Input System active

## Ouvrir le projet

1. Installer Unity `6000.3.15f1` avec Unity Hub.
2. Ouvrir ce dossier comme projet Unity.
3. Laisser Unity restaurer les packages depuis `Packages/manifest.json`.

## Versionnement Git

Le projet est prepare pour Git avec un `.gitignore` Unity et Git LFS pour les assets binaires lourds (`.fbx`, images, audio, video, etc.).

Avant de cloner/pousser depuis une nouvelle machine :

```powershell
git lfs install
```

Les dossiers generes par Unity comme `Library/`, `Temp/`, `Obj/`, `Logs/`, `.vs/` et les archives `.zip` ne sont pas suivis.
