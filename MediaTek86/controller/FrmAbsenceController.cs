using System;
using System.Collections.Generic;
using MediaTek86.dal;
using MediaTek86.model;

namespace MediaTek86.controller
{
    /// <summary>
    /// Contrôleur de FrmAbsence
    /// </summary>
    public class FrmAbsenceController
    {
        /// <summary>
        /// objet d'accès aux opérations possibles sur Absence
        /// </summary>
        private readonly AbsenceAccess absenceAccess;

        /// <summary>
        /// Récupère les acces aux données
        /// </summary>
        public FrmAbsenceController()
        {
            absenceAccess = new AbsenceAccess();
        }

        /// <summary>
        /// Récupère et retourne les infos des Absences d'un personnel
        /// </summary>
        /// <returns>liste des absences</returns>
        public List<Absence> GetLesAbsences(int idPersonnel) 
        { 
            return absenceAccess.GetLesAbsences(idPersonnel);
        }

        /// <summary>
        /// Récupère et retourne les infos du motif des absences
        /// </summary>
        /// <returns>liste des motifs</returns>
        public List<Motif> GetLesMotifs() 
        { 
            return absenceAccess.GetLesMotifs();
        }

        /// <summary>
        /// Demande de ajouter une absence dans la base de données
        /// </summary>
        /// <param name="Absence">objet absence à ajouter</param>
        public void AddAbsence(Absence a) 
        { 
            absenceAccess.AddAbsence(a); 
        }

        /// <summary>
        /// Demande d'actualiser une absence dans la base de données
        /// </summary>
        /// <param name="Absence, ancienneDateDebut">Mettre a jour la base de données des absences</param>
        public void UpdAbsence(Absence a, DateTime ancienneDateDebut) 
        { absenceAccess.UpdAbsence(a, ancienneDateDebut); 
        }

        /// <summary>
        /// Demande de suppression d'une absence dans la base de données
        /// </summary>
        /// <param name="Absence">objet absence à supprimer de la base de données</param>
        public void DelAbsence(Absence a) { absenceAccess.DelAbsence(a); }

        /// <summary>
        /// Demande de verification de chevauchement d'une absence dans la base de données
        /// </summary>
        /// <param name="idPersonnel,debut, fin, ancienneDateDebut ">objet absence à vérifier si chevauchement existe</param>
        public bool ChevauchementExiste(int idPersonnel, DateTime debut, DateTime fin, DateTime? ancienneDateDebut)
        {
            return absenceAccess.ChevauchementExiste(idPersonnel, debut, fin, ancienneDateDebut);
        }
    }
}