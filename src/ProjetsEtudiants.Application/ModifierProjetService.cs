namespace ProjetsEtudiants.Application;

/// <summary>Statuts possibles d'un projet étudiant.</summary>
public enum StatutProjet
{
    Brouillon,
    Soumis,
    Valide,
    Refuse
}

/// <summary>Nouvelles données envoyées par l'étudiant (message 1 du diagramme).</summary>
public record NouvellesDonnees(string Titre, string Description);

/// <summary>Résultat de la modification renvoyé à l'étudiant (messages 5 et 6).</summary>
public record ResultatModification(bool Succes, string Message);

/// <summary>
/// Accès à la base de données (participant « Base de donnée » du diagramme).
/// </summary>
public interface IProjetRepository
{
    /// <summary>Messages 2 et 3: lit le statut actuel du projet.</summary>
    StatutProjet ObtenirStatut(int idProjet);

    /// <summary>Message 4 (Update Projet): enregistre les nouvelles données.</summary>
    void MettreAJour(int idProjet, NouvellesDonnees nouvellesDonnees);
}

/// <summary>
/// Cas d'utilisation « Modifier un projet » (participant « Système »).
/// Suit le diagramme de séquence Interaction1.
/// </summary>
public class ModifierProjetService
{
    // Statut qui autorise la modification, selon la garde [statut = SOUMIS] du diagramme.
    // À changer ici seulement si la conception est corrigée.
    private const StatutProjet StatutAutorisantModification = StatutProjet.Soumis;

    private readonly IProjetRepository _repository;

    /// <summary>Reçoit le dépôt par injection de dépendances.</summary>
    public ModifierProjetService(IProjetRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Message 1: modifierProjet(idProjet, nouvellesDonnees).
    /// Lit le statut (messages 2-3), puis applique le fragment « alt »:
    /// si le statut le permet, met à jour (message 4) et confirme (message 5);
    /// sinon refuse (message 6).
    /// </summary>
   public ResultatModification ModifierProjet(int idProjet, NouvellesDonnees nouvellesDonnees)
{
    // Refuse les données absentes avant toute interaction avec la base de données
    ArgumentNullException.ThrowIfNull(nouvellesDonnees);

    // Messages 2 et 3: interroger la base et récupérer le statut
    StatutProjet statut = _repository.ObtenirStatut(idProjet);

    // Fragment alt: [statut = SOUMIS] ou [statut différent de SOUMIS]
    if (statut == StatutAutorisantModification)
    {
        // Message 4: Update Projet
        _repository.MettreAJour(idProjet, nouvellesDonnees);

        // Message 5: Projet modifié
        return new ResultatModification(true, "Projet modifié");
    }

    // Message 6: Modification impossible
    return new ResultatModification(false, "Modification impossible");
}
}