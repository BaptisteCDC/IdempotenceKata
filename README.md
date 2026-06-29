# 🥋 IdempotenceKata

Un kata C#/.NET pour apprendre, par la pratique, ce qui rend l'**EPD** (Empirical Product Development) possible : **découper, sécuriser la reprise, isoler le métier**. On part d'un traitement opaque et on le transforme en code idempotent, testable et réutilisable.

> Complément du **KubeKata** : ici on muscle le worker pour qu'il soit rejouable et reprenable — condition d'un scale-out serein et souverain.

## Pourquoi ce kata
L'EPD repose sur le découpage en tâches atomiques et une réflexion en amont de chaque tâche. C'est un travail d'**intelligence collective** : trois amigos, revue, mur de feedback. Ce kata est le terrain d'entraînement.

## Le scénario
`RegisterAdmin` enregistre un admin en 3 actions : persistance, envoi d'email de bienvenue, publication d'un événement. Le code de départ mélange tout, log peu, et **n'est pas rejouable** : relancé, il duplique l'admin et renvoie 2 emails.

## Les 4 étapes
1. **Étape 1 — Le point de départ** : un traitement en 3 actions, peu de logs, code embrouillé. → `src/start/`
2. **Étape 2 — Découper** : extraire les 3 actions en méthodes/composants clairs.
3. **Étape 3 — Idempotence** : rejouable sans doublon, reprise sûre (clé d'idempotence + journal).
4. **Étape 4 — Isoler le métier** : sortir la logique dans une lib dédiée (`Domain`), testable seule.

Le détail pas à pas : [KATA.md](./KATA.md).

## Démarrage
```bash
cd src/start && dotnet run        # observe le bug : relance = doublon
cd ../../tests && dotnet test     # objectif : tout vert après refactor
```

## Pré-requis
- .NET 8+
- Idéalement avoir fait le KubeKata avant.
