# Guide de démarrage

## Outils

| Outils   | Version minimum |
| :------: |:---------------:|
| NodeJS   | v18.16.1        |
| Docker   | 7.0.306         |
| .NET SDK | v24.0.2         |

## Lancement du [Keycloak](https://github.com/keycloak/keycloak) d'authentificiation

```
docker compose -f docker-compose.Development.yaml up
```

### Identifiants administrateur Keycloak en développement
| Login | Mot de passe |
| :---: | :----------- |
| admin | admin        |

### Import du royaume Hoken au sein de Keycloak
Le royaumes définits les régles, client, configurations et groupes.
Il faut donc le réexporter dès que des modifications autres que les utilisateurs sont faites.

Fichier d'import du royaume : **realm-export.json**

Se rajouter en utilisateur

## Lancement du frontend individuellement via le **CLI**
```
// A faire au clone du projet et a chaque fois que 
// quelqu'un change le package.json ou le package-lock.json
npm install

// A faire pour démarrer le projet
npm run start
```
