# Ecom · Atelier de développement web

Une boutique en français, avec un catalogue Angular 17, une API ASP.NET Core 8 et une base SQL Server. La solution est à la racine de ce dossier.

## Démarrer sur Windows

Installez le SDK .NET 8 x64, SQL Server Express LocalDB et Node.js 20 (20.9 ou ultérieur de la branche 20). Visual Studio 2022 ou 2026 avec la charge « Développement web et ASP.NET » permet aussi de lancer la solution. Vérifiez les outils dans PowerShell.

```powershell
dotnet --list-sdks
sqllocaldb info
node -v
npm.cmd -v
```

**Terminal 1**, depuis le dossier `Ecom`, lancez l’API.

```powershell
dotnet run --project .\Ecom.API --launch-profile http
```

Swagger est disponible sur [localhost:5059/swagger](http://localhost:5059/swagger). En développement, les migrations créent la base `EcomStudent` sur `(localdb)\MSSQLLocalDB`. Au premier démarrage, la boutique reçoit trois catégories, neuf produits avec leurs photos et deux modes de livraison. Dans Visual Studio, ouvrez `Ecom.sln`, choisissez `Ecom.API` comme projet de démarrage et lancez le profil `http`.

**Terminal 2**, depuis le même dossier, lancez le front.

```powershell
cd .\front
npm.cmd ci
npm.cmd start
```

La boutique s’ouvre sur [localhost:4200](http://localhost:4200). Le proxy transmet `/api` et `/Images` à l’API sur le port 5059. Les appels et le cookie HttpOnly partagent ainsi la même origine dans le navigateur. Pour les lancements suivants, seule la commande `npm.cmd start` est nécessaire dans `front`.

## Tester le rôle administrateur

Les inscriptions publiques créent des comptes clients. Pour créer le compte administrateur local, arrêtez l’API, puis exécutez ces commandes dans le dossier `Ecom`. Saisissez votre propre mot de passe à l’invite (au moins six caractères, une majuscule, une minuscule, un chiffre et un symbole).

```powershell
$env:Admin__Email = Read-Host 'Adresse e-mail administrateur'
$secret = Read-Host 'Mot de passe administrateur' -AsSecureString
$env:Admin__Password = [System.Net.NetworkCredential]::new('', $secret).Password
dotnet run --project .\Ecom.API --launch-profile http
```

Connectez-vous avec ce compte pour ouvrir **Administration**. Si l’adresse appartient déjà à un client, le démarrage vérifie son mot de passe avant de lui attribuer le rôle. Après la création du compte, fermez ce terminal. Le rôle et le mot de passe haché restent dans Identity. Un nouvel accès nécessite une nouvelle connexion pour recevoir le rôle dans le JWT.

## Vérifier l’atelier

Depuis `Ecom`, les tests xUnit exécutent les règles métier et appellent l’API avec une base SQLite en mémoire isolée. La base de la boutique utilise les migrations SQL Server.

```powershell
dotnet build .\Ecom.sln
dotnet test .\Ecom.sln --no-build
cd .\front
npm.cmd run build
```

| Parcours dans la boutique | Résultat à observer |
| --- | --- |
| Filtrer par catégorie, rechercher, changer le tri et passer à la page suivante | Le nombre de résultats et les produits correspondent aux filtres. |
| Ouvrir une fiche et ajouter deux exemplaires | Le panier affiche deux unités. Modifier la quantité ou retirer un article recalcule le sous-total. |
| Passer commande depuis le panier avant connexion | La boutique ouvre la connexion. Après inscription ou connexion, elle revient à la commande. |
| Saisir l’adresse, choisir la livraison et confirmer | Le panier se vide. La commande apparaît dans « Mes commandes », avec les prix du catalogue, la livraison et le statut « En attente ». |
| Publier un avis sur une fiche | Le commentaire apparaît et la note moyenne est arrondie à la demi-étoile. Chaque client peut déposer un avis par produit. |
| Avec le compte administrateur, ajouter une catégorie puis un produit avec une photo | Le produit apparaît dans le catalogue. Les modifications du catalogue exigent le rôle Admin côté API. |

Dans Swagger, un appel anonyme à `GET /api/Orders/get-orders-for-user` renvoie **401**. Après connexion comme client, le même appel renvoie **200**. Ce client reçoit **403** sur `POST /api/Categories/add-category`. Le compte administrateur reçoit **200** avec un formulaire valide.

## Où se trouve chaque couche

| Dossier | Responsabilité dans le parcours de commande |
| --- | --- |
| `front/src/app` | Pages, formulaires, services HTTP typés et gardes de navigation. |
| `Ecom.API` | Contrôleurs, authentification du cookie, autorisations, validation des DTO et réponses HTTP. |
| `Ecom.Core` | Entités, contrats des services, DTO, calcul du total et arrondi des notes. |
| `Ecom.infrastructure` | Requêtes EF Core, migrations SQL Server, Identity, JWT, panier en mémoire et orchestration des commandes. |
| `Ecom.Tests` | Tests unitaires et parcours HTTP isolés couvrant notamment les prix, les droits et les avis. |

Les journaux de l’API associent chaque requête d’écriture à son action, son statut HTTP et un identifiant de trace.

Le panier reste disponible trois jours au maximum dans le processus de l’API et se vide à son redémarrage. Les comptes, commandes et avis sont enregistrés en base. Le parcours de commande de l’atelier fonctionne sans Stripe, Redis ni compte de messagerie.

## Configuration et publication facultative

En développement, l’API génère une clé JWT éphémère si `Token:Secret` est absent. Les utilisateurs doivent se reconnecter après un redémarrage. Pour garder la session, configurez une clé aléatoire privée d’au moins 32 octets avec les secrets utilisateur .NET. En production, fournissez `Token__Secret` et `ConnectionStrings__EcomDatabase` via les paramètres de l’hébergeur ou un coffre de secrets.

La commande suivante compile Angular et inclut la boutique dans le dossier `wwwroot` de l’API publiée.

```powershell
dotnet publish .\Ecom.API -c Release -p:PublishAngular=true
```

Le dossier publié peut être hébergé sur Azure App Service avec une connexion Azure SQL et HTTPS. Prévoyez un stockage persistant pour les photos ajoutées depuis l’administration. Pour diagnostiquer un lancement local, vérifiez d’abord le profil `http`, les ports 4200 et 5059, puis la présence de LocalDB avec `sqllocaldb info`.
