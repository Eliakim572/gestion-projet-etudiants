// =====================================================================================
//  Système d'évaluation de projets : implémentation simple (console)
//
//  Ce code suit :
//    - le DIAGRAMME DE CLASSES : Professeur, Etudiant, Projet, Livrable, Evaluation,
//      et l'énumération StatutProjet ;
//    - le DIAGRAMME DE SÉQUENCE « Évaluer un projet » : les commentaires "Msg N"
//      renvoient aux numéros de messages du diagramme.
//
//  Simplifications volontaires : base de données en mémoire (listes), pas d'interface
//  graphique, pas d'authentification.
// =====================================================================================

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionEvaluation
{
    // ---------------------------------------------------------------------------------
    //  ÉNUMÉRATION
    // ---------------------------------------------------------------------------------

    /// <summary>Statut d'un projet (enum StatutProjet du diagramme de classes).</summary>
    public enum StatutProjet
    {
        Soumis,
        EnCoursEvaluation,
        Evalue
    }

    // ---------------------------------------------------------------------------------
    //  CLASSES MÉTIER (diagramme de classes)
    // ---------------------------------------------------------------------------------

    /// <summary>Professeur qui évalue les projets.</summary>
    public class Professeur
    {
        public int IdProfesseur { get; }
        public string Nom { get; }
        public string Prenom { get; }
        public string Email { get; }

        public Professeur(int idProfesseur, string nom, string prenom, string email)
        {
            IdProfesseur = idProfesseur;
            Nom = nom;
            Prenom = prenom;
            Email = email;
        }
    }

    /// <summary>Étudiant qui consulte les évaluations publiées de ses projets.</summary>
    public class Etudiant
    {
        public int IdEtudiant { get; }
        public string Nom { get; }
        public string Prenom { get; }
        public string Matricule { get; }

        public Etudiant(int idEtudiant, string nom, string prenom, string matricule)
        {
            IdEtudiant = idEtudiant;
            Nom = nom;
            Prenom = prenom;
            Matricule = matricule;
        }

        /// <summary>
        /// Consulte une évaluation. Elle n'est visible que si le professeur l'a publiée.
        /// </summary>
        /// <returns>Le texte de l'évaluation, ou un message si elle n'est pas publiée.</returns>
        public string ConsulterEvaluation(Evaluation evaluation)
        {
            return evaluation.EstPubliee
                ? $"Note : {evaluation.NoteFinale}/{Evaluation.NoteMax} - {evaluation.Commentaire}"
                : "Évaluation non publiée.";
        }
    }

    /// <summary>Fichier remis par l'étudiant dans le cadre d'un projet.</summary>
    public class Livrable
    {
        public int IdLivrable { get; }
        public string NomFichier { get; }
        public DateTime DateDepot { get; }
        public string TypeMime { get; }

        public Livrable(int idLivrable, string nomFichier, DateTime dateDepot, string typeMime)
        {
            IdLivrable = idLivrable;
            NomFichier = nomFichier;
            DateDepot = dateDepot;
            TypeMime = typeMime;
        }

        /// <summary>Simule le téléchargement du fichier (ici : un simple message).</summary>
        public string Telecharger()
        {
            return $"Fichier \"{NomFichier}\" ({TypeMime}) téléchargé.";
        }
    }

    /// <summary>
    /// Projet soumis par un étudiant. Il CONTIENT ses livrables (composition) : sans projet,
    /// un livrable n'existe pas.
    /// </summary>
    public class Projet
    {
        private readonly List<Livrable> livrables = new List<Livrable>();

        public int IdProjet { get; }
        public string Titre { get; }
        public string Description { get; }
        public DateTime DateSoumission { get; }
        public StatutProjet Statut { get; private set; }

        public Projet(int idProjet, string titre, string description, DateTime dateSoumission)
        {
            IdProjet = idProjet;
            Titre = titre;
            Description = description;
            DateSoumission = dateSoumission;
            Statut = StatutProjet.Soumis; // Tout projet commence au statut "Soumis".
        }

        /// <summary>Ajoute un livrable au projet (utilisé lors de la création des données).</summary>
        public void AjouterLivrable(Livrable livrable) => livrables.Add(livrable);

        /// <summary>Retourne la liste (lecture seule) des livrables du projet.</summary>
        public IReadOnlyList<Livrable> GetLivrables() => livrables;

        /// <summary>Change le statut du projet.</summary>
        public void MettreAJourStatut(StatutProjet nouveauStatut) => Statut = nouveauStatut;
    }

    /// <summary>Évaluation d'un projet faite par un professeur.</summary>
    public class Evaluation
    {
        /// <summary>Barème : la note doit être comprise entre NoteMin et NoteMax.</summary>
        public const float NoteMin = 0f;
        public const float NoteMax = 100f;

        /// <summary>Attribué par la base de données lors de l'enregistrement (0 = pas encore enregistrée).</summary>
        public int IdEvaluation { get; set; }
        public int IdProjet { get; }
        public int IdProfesseur { get; }
        public float NoteFinale { get; }
        public string Commentaire { get; }
        public DateTime DateEvaluation { get; }

        /// <summary>Vrai quand le professeur a publié l'évaluation (visible par l'étudiant).</summary>
        public bool EstPubliee { get; private set; }

        public Evaluation(int idProjet, int idProfesseur, float note, string commentaire)
        {
            IdProjet = idProjet;
            IdProfesseur = idProfesseur;
            NoteFinale = note;
            Commentaire = commentaire;
            DateEvaluation = DateTime.Now;
            EstPubliee = false; // Non publiée par défaut.
        }

        /// <summary>Vérifie que la note respecte le barème.</summary>
        public bool Valider() => NoteFinale >= NoteMin && NoteFinale <= NoteMax;

        /// <summary>Rend l'évaluation visible pour l'étudiant.</summary>
        public void Publier() => EstPubliee = true;
    }

    // ---------------------------------------------------------------------------------
    //  BASE DE DONNÉES (participant « :Base de données » du diagramme de séquence)
    // ---------------------------------------------------------------------------------

    /// <summary>
    /// Base de données simulée en mémoire. Chaque méthode correspond à un message envoyé
    /// par le système vers la base dans le diagramme de séquence.
    /// </summary>
    public class BaseDeDonnees
    {
        private readonly List<Projet> projets = new List<Projet>();
        private readonly List<Evaluation> evaluations = new List<Evaluation>();
        private int prochainIdEvaluation = 1; // Simule l'auto-incrément d'une vraie base.

        /// <summary>Ajoute un projet (utilisé pour préparer les données de test).</summary>
        public void AjouterProjet(Projet projet) => projets.Add(projet);

        /// <summary>Msg 2 : vérifierDisponibilité(idProjet). Vrai si le projet existe.</summary>
        public bool VerifierDisponibilite(int idProjet) => projets.Any(p => p.IdProjet == idProjet);

        /// <summary>Retourne le projet demandé, ou null s'il n'existe pas.</summary>
        public Projet? RecupererProjet(int idProjet) => projets.FirstOrDefault(p => p.IdProjet == idProjet);

        /// <summary>Msg 7 : récupérerLivrable(idLivrable). Retourne null si introuvable.</summary>
        public Livrable? RecupererLivrable(int idLivrable) =>
            projets.SelectMany(p => p.GetLivrables()).FirstOrDefault(l => l.IdLivrable == idLivrable);

        /// <summary>Msg 14 : enregistrerÉvaluation(note, commentaire). Attribue un identifiant.</summary>
        public bool EnregistrerEvaluation(Evaluation evaluation)
        {
            evaluation.IdEvaluation = prochainIdEvaluation++;
            evaluations.Add(evaluation);
            return true; // Msg 15 : confirmation.
        }

        /// <summary>Msg 16 : mettreÀJourStatut(idProjet, statut).</summary>
        public bool MettreAJourStatut(int idProjet, StatutProjet statut)
        {
            Projet? projet = RecupererProjet(idProjet);
            if (projet == null)
            {
                return false;
            }

            projet.MettreAJourStatut(statut);
            return true; // Msg 17 : confirmation.
        }

        /// <summary>Retourne une évaluation par son identifiant, ou null.</summary>
        public Evaluation? RecupererEvaluation(int idEvaluation) =>
            evaluations.FirstOrDefault(e => e.IdEvaluation == idEvaluation);

        /// <summary>Msg 19 : marquerPubliée(idÉvaluation).</summary>
        public bool MarquerPubliee(int idEvaluation)
        {
            Evaluation? evaluation = RecupererEvaluation(idEvaluation);
            if (evaluation == null)
            {
                return false;
            }

            evaluation.Publier();
            return true; // Msg 20 : confirmation.
        }
    }

    // ---------------------------------------------------------------------------------
    //  SYSTÈME D'ÉVALUATION (participant « :Système Évaluation »)
    // ---------------------------------------------------------------------------------

    /// <summary>
    /// Contrôleur principal : reçoit les demandes du professeur (messages 1, 6, 11, 18),
    /// interroge la base de données et répond au professeur (affichages).
    /// </summary>
    public class SystemeEvaluationProjet
    {
        private readonly BaseDeDonnees baseDeDonnees;
        private readonly Professeur professeur;

        /// <summary>
        /// Projet actuellement consulté. Le diagramme ne repasse pas l'idProjet à
        /// soumettreÉvaluation : le système le mémorise donc après consulterProjet.
        /// </summary>
        private Projet? projetCourant;

        public SystemeEvaluationProjet(BaseDeDonnees baseDeDonnees, Professeur professeur)
        {
            this.baseDeDonnees = baseDeDonnees;
            this.professeur = professeur;
        }

        // ---- Msg 1 à 5 : consulter un projet ----------------------------------------

        /// <summary>
        /// Msg 1 : consulterProjet(idProjet).
        /// Vérifie que le projet existe (Msg 2-3). S'il n'existe pas, affiche une erreur
        /// (Msg 4) ; sinon, affiche les détails de ses livrables (Msg 5).
        /// </summary>
        /// <returns>Vrai si le projet a été trouvé.</returns>
        public bool ConsulterProjet(int idProjet)
        {
            // Msg 2-3 : vérifierDisponibilité → résultatDisponibilité.
            if (!baseDeDonnees.VerifierDisponibilite(idProjet))
            {
                projetCourant = null;
                AfficherErreur("Projet inexistant"); // Msg 4 (branche alt « projet inexistant »)
                return false;
            }

            // Branche alt « projet trouvé ».
            projetCourant = baseDeDonnees.RecupererProjet(idProjet);

            // Msg 5 : afficherDétailsLivrables.
            Console.WriteLine($"Projet : {projetCourant!.Titre} (statut : {projetCourant.Statut})");
            foreach (Livrable livrable in projetCourant.GetLivrables())
            {
                Console.WriteLine($"  - Livrable {livrable.IdLivrable} : {livrable.NomFichier}");
            }

            return true;
        }

        // ---- Msg 6 à 10 : télécharger un livrable (optionnel) -----------------------

        /// <summary>
        /// Msg 6 : téléchargerLivrable(idLivrable). Étape optionnelle (fragment opt) :
        /// le professeur peut évaluer sans rien télécharger.
        /// </summary>
        /// <returns>Vrai si le livrable a été trouvé et téléchargé.</returns>
        public bool TelechargerLivrable(int idLivrable)
        {
            // Msg 7-8 : récupérerLivrable → résultatVérification.
            Livrable? livrable = baseDeDonnees.RecupererLivrable(idLivrable);

            if (livrable == null)
            {
                AfficherErreur("Erreur livrable"); // Msg 9 (branche alt « livrable introuvable »)
                return false;
            }

            // Msg 10 : confirmerTéléchargement.
            Console.WriteLine(livrable.Telecharger());
            return true;
        }

        // ---- Msg 11 à 17 : soumettre l'évaluation -----------------------------------

        /// <summary>
        /// Msg 11 : soumettreÉvaluation(note, commentaire).
        /// Valide la note (Msg 12). Si elle est hors barème, affiche une erreur (Msg 13) ;
        /// sinon enregistre l'évaluation (Msg 14-15), passe le projet au statut « Evalue »
        /// (Msg 16-17) puis affiche une confirmation (Msg 21).
        /// </summary>
        /// <returns>L'évaluation enregistrée, ou null en cas d'erreur.</returns>
        public Evaluation? SoumettreEvaluation(float note, string commentaire)
        {
            // Garde-fou : il faut avoir consulté un projet avant d'évaluer.
            if (projetCourant == null)
            {
                AfficherErreur("Aucun projet sélectionné");
                return null;
            }

            // Msg 12 : validerNote(note), un auto-message du système.
            Evaluation evaluation = new Evaluation(projetCourant.IdProjet, professeur.IdProfesseur, note, commentaire);
            if (!evaluation.Valider())
            {
                AfficherErreur("Note invalide"); // Msg 13 (branche alt « note hors barème »)
                return null;
            }

            // Branche alt « note valide ».
            // Msg 14-15 : enregistrerÉvaluation → confirmation.
            if (!baseDeDonnees.EnregistrerEvaluation(evaluation))
            {
                AfficherErreur("Échec de l'enregistrement");
                return null;
            }

            // Msg 16-17 : mettreÀJourStatut(idProjet, EVALUE) → confirmation.
            baseDeDonnees.MettreAJourStatut(projetCourant.IdProjet, StatutProjet.Evalue);

            // Msg 21 : afficherConfirmation.
            // Remarque : dans le diagramme, la publication (Msg 18-20) est une étape
            // optionnelle ; ici elle est un appel séparé (PublierEvaluation).
            Console.WriteLine($"Évaluation enregistrée (id {evaluation.IdEvaluation}), projet au statut {projetCourant.Statut}.");
            return evaluation;
        }

        // ---- Msg 18 à 20 : publier l'évaluation (optionnel) -------------------------

        /// <summary>
        /// Msg 18 : publierÉvaluation(idÉvaluation). Étape optionnelle (fragment opt) :
        /// rend l'évaluation visible pour l'étudiant (Msg 19-20).
        /// </summary>
        /// <returns>Vrai si l'évaluation a été publiée.</returns>
        public bool PublierEvaluation(int idEvaluation)
        {
            // Msg 19-20 : marquerPubliée → confirmation.
            if (!baseDeDonnees.MarquerPubliee(idEvaluation))
            {
                AfficherErreur("Évaluation introuvable");
                return false;
            }

            Console.WriteLine($"Évaluation {idEvaluation} publiée.");
            return true;
        }

        // ---- Affichage --------------------------------------------------------------

        /// <summary>afficherErreur(message) : affiche un message d'erreur au professeur.</summary>
        private static void AfficherErreur(string message)
        {
            Console.WriteLine($"[ERREUR] {message}");
        }
    }

    // ---------------------------------------------------------------------------------
    //  PROGRAMME PRINCIPAL : joue le scénario du diagramme de séquence
    // ---------------------------------------------------------------------------------

    public static class Program
    {
        public static void Main()
        {
            // --- Préparation des données de test (ce qui existe avant le scénario) ---
            Professeur professeur = new Professeur(1, "Tremblay", "Marie", "marie.tremblay@exemple.ca");
            Etudiant etudiant = new Etudiant(1, "Diallo", "Amadou", "E2024001");

            Projet projet = new Projet(1, "Application de gestion de bibliothèque", "Projet de fin de session", DateTime.Now);
            projet.AjouterLivrable(new Livrable(1, "rapport.pdf", DateTime.Now, "application/pdf"));
            projet.AjouterLivrable(new Livrable(2, "code_source.zip", DateTime.Now, "application/zip"));

            BaseDeDonnees baseDeDonnees = new BaseDeDonnees();
            baseDeDonnees.AjouterProjet(projet);

            SystemeEvaluationProjet systeme = new SystemeEvaluationProjet(baseDeDonnees, professeur);

            // --- Scénario nominal : tout se passe bien ---
            Console.WriteLine("=== Scénario nominal ===");
            systeme.ConsulterProjet(1);                  // Msg 1-5
            systeme.TelechargerLivrable(1);              // Msg 6-10 (optionnel)
            Evaluation? evaluation = systeme.SoumettreEvaluation(85f, "Très bon travail."); // Msg 11-17, 21

            if (evaluation != null)
            {
                systeme.PublierEvaluation(evaluation.IdEvaluation); // Msg 18-20 (optionnel)
                Console.WriteLine("Vue étudiant : " + etudiant.ConsulterEvaluation(evaluation));
            }

            // --- Scénarios d'erreur (branches alt du diagramme) ---
            Console.WriteLine();
            Console.WriteLine("=== Projet inexistant ===");
            systeme.ConsulterProjet(99);                 // Msg 4

            Console.WriteLine();
            Console.WriteLine("=== Livrable introuvable ===");
            systeme.ConsulterProjet(1);
            systeme.TelechargerLivrable(42);             // Msg 9

            Console.WriteLine();
            Console.WriteLine("=== Note hors barème ===");
            systeme.SoumettreEvaluation(150f, "Note trop élevée."); // Msg 13
        }
    }
}
