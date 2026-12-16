using System;
using GestionEvaluation;

namespace ProjetsEtudiants.Application
{
    /// <summary>Vérifie les identifiants du professeur (simulation).</summary>
    public class ServiceConnexion
    {
        private readonly string _courriel;
        private readonly string _motDePasse; // jamais en clair dans un vrai système

        /// <summary>Définit le compte accepté.</summary>
        public ServiceConnexion(string courriel, string motDePasse)
        {
            _courriel = courriel;
            _motDePasse = motDePasse;
        }

        /// <summary>Retourne true si le courriel et le mot de passe correspondent.</summary>
        public bool SeConnecter(string courriel, string motDePasse) =>
            courriel == _courriel && motDePasse == _motDePasse;
    }

    /// <summary>Scénario de correction d'un projet selon le diagramme de séquence.</summary>
    public class ScenarioCorrection
    {
        private readonly ServiceConnexion _connexion;
        private readonly SystemeEvaluationProjet _systeme;

        /// <summary>Reçoit le service de connexion et le système d'évaluation existant.</summary>
        public ScenarioCorrection(ServiceConnexion connexion, SystemeEvaluationProjet systeme)
        {
            _connexion = connexion;
            _systeme = systeme;
        }

        /// <summary>Connecte le professeur, puis consulte, note et publie le projet.</summary>
        public void Executer(string courriel, string motDePasse, int idProjet, float note, string commentaire)
        {
            // alt : connexion refusée, le scénario s'arrête
            if (!_connexion.SeConnecter(courriel, motDePasse))         // Msg 1
            {
                Console.WriteLine("Connexion invalide, réessayer");    // Msg 9
                return;
            }
            Console.WriteLine("Tu es connecté");                       // Msg 2

            if (!_systeme.ConsulterProjet(idProjet)) return;                        // Msg 3-5
            var evaluation = _systeme.SoumettreEvaluation(note, commentaire); // Msg 6-7

            // La publication a lieu seulement si l'évaluation a été acceptée
            if (evaluation != null)
                _systeme.PublierEvaluation(evaluation.IdEvaluation);   // Msg 8
        }
    }
}
