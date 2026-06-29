# KATA — Idempotence, découpage & reprise

## Objectifs pédagogiques
- Découper un traitement opaque en unités atomiques.
- Garantir l'idempotence : rejouer sans effet de bord ni doublon.
- Assurer la reprise après panne (chaque action vérifie son état).
- Isoler la logique métier dans une lib testable.

---

## Étape 1 — Le point de départ (fourni)
`src/start/Program.cs` exécute `RegisterAdmin` : 3 actions enchevêtrées, peu de logs.
Lance deux fois → l'admin est créé 2x et 2 emails partent. **Reproduis le bug.**

## Étape 2 — Découper
Sépare les 3 responsabilités : `SaveAdmin`, `SendWelcomeEmail`, `PublishEvent`.
Une méthode = une action. Ajoute des logs en entrée/sortie.

## Étape 3 — Valider l'idempotence
Introduis une **clé d'idempotence** (ex. email) + un journal des traitements.
Avant chaque action : « déjà fait ? » → skip. Rejouer = aucun doublon, aucun 2e mail.
Vérifie via `dotnet test` (rejeu).

## Étape 4 — Sortir le métier
Crée une lib `Domain` (règles : validation, dédup, événement) sans I/O.
`start` ne fait plus qu'orchestrer. Les tests ciblent `Domain` seul.

✅ Critère de réussite : tous les tests verts, traitement rejouable, métier réutilisable.
