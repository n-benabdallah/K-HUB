# Git :

	- Utilisation de git flow
	- Branche master = production
		○ Merge sur la branche depuis la branche release lors qu'une mise en production est validée
	- Branche develop = recette
	- Branches features/ pour les développements de nouvelles fonctionnalités
		○ Pull request sur la branche develop
	- Branches hotfix/ pour les corrections urgentes pour la production
		○ Merge sur la branche develop
		○ Pull request sur la branche master
	- Branches releases/ pour candidater à la mise en production
		○ Merge des fix sur la branche develop
		○ Pull request de la release sur la branche master une fois
		○ Si plusieurs releases, voir pour une release develop
	- Si conflit de chronologie de features, mettre en place les tags
	- Lorsqu'un tag est créé, toutes les branches devront être rebase sur le tag
	- Sémantique SEMVER pour les tags :
		○ MAJOR + 1 si nouveau projet dans la solution
		○ MINOR + 1 à chaque nouvelle release
		○ PATCH + 1 à chaque hotfix de release
	- Rebase de la branche features/ sur develop avant la pull request (pour tests et build)