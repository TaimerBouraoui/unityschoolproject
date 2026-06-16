# Mini-projet Unity IA

## Scenario

Le prototype met en scene un drone de securite IA qui protege un artefact magique.
L'utilisateur decrit une situation en texte, par exemple :

- `a visitor runs toward the artifact`
- `an intruder attacks the target`
- `the drone must signal an alarm with light`

Le drone interprete la situation et change son comportement dans Unity.

## Pipeline

1. Entree utilisateur : texte saisi dans le champ de la scene `GameBehaniorControllerLLM`.
2. Interpretation IA : le script `OllamaBehaviorInterpreter` envoie le contexte a Ollama avec un prompt qui demande un seul mode.
3. Modes possibles : `calm`, `fast`, `aggressive`, `chase`, `flee`, `orbit`, `giant`, `tiny`, `beacon`, `scan`, `shield`, `overload`.
4. Comportement Unity : `GameBehaviorController` applique le mode choisi avec un changement visible.
5. Retour visuel : le texte de l'interface affiche l'entree, la reponse IA et le mode applique.

## Comportements visibles

- `calm` : mouvement lent, couleur bleue.
- `fast` : vitesse plus elevee, couleur jaune.
- `aggressive` : mouvement rapide, couleur rouge.
- `chase` : poursuite de la cible.
- `flee` : fuite depuis la cible.
- `orbit` : rotation autour de la cible.
- `giant` : l'objet devient grand et lourd.
- `tiny` : l'objet devient petit et rapide.
- `beacon` : l'objet pulse, tourne et augmente la lumiere si une lumiere est assignee.
- `scan` : le drone tourne, flotte legerement et change vers une couleur bleue/cyan.
- `shield` : des orbes de protection tournent autour du drone.
- `overload` : le drone pulse rapidement avec des couleurs changeantes et une lumiere forte.

## Exemples de phrases

- `the drone scans the area for danger` -> `scan`
- `protect the artifact with a shield` -> `shield`
- `the drone enters unstable overload mode` -> `overload`

## Scene a presenter

Ouvrir `Assets/Cours03/GameBehaniorControllerLLM.unity`.

Pour tester avec Ollama :

1. Lancer Ollama localement.
2. Verifier que le modele `llama3.2` est disponible.
3. Lancer la scene dans Unity.
4. Saisir une situation et cliquer sur le bouton d'envoi.

Si Ollama n'est pas lance, le script applique un mode de secours a partir de mots-cles pour que le comportement Unity reste visible pendant la demonstration.
