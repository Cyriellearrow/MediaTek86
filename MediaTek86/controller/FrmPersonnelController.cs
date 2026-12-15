using System.Collections.Generic;
using MediaTek86.dal;
using MediaTek86.model;

namespace MediaTek86.controller
{
    /// <summary>
    /// Contrôleur de FrmPersonnel
    /// </summary>
    public class FrmPersonnelController
    {
        /// <summary>
        /// objet d'accès aux opérations possibles sur Personel
        /// </summary>
        private readonly PersonnelAccess personnelAccess;

        /// <summary>
        /// Récupère les données sur le personnels
        /// </summary>
        public FrmPersonnelController()
        {
            personnelAccess = new PersonnelAccess();
        }

        /// <summary>
        /// Récupère et retourne les infos du personnel
        /// </summary>
        /// <returns>liste du personnel</returns>
        public List<Personnel> GetLesPersonnels() 
        { 
            return personnelAccess.GetLesPersonnels(); 
        }

        /// <summary>
        /// Récupère et retourne les infos des services
        /// </summary>
        /// <returns>liste des services</returns>
        public List<Service> GetLesServices() 
        { 
            return personnelAccess.GetLesServices(); 
        }

        /// <summary>
        /// Demande d'ajout d'un personnel
        /// </summary>
        /// <param name="Personnel">objet personnel à ajouter</param>
        public void AddPersonnel(Personnel p) 
        { 
            personnelAccess.AddPersonnel(p);
        }

        /// <summary>
        /// Demande de mettre a jour un personnel dans la base de données
        /// </summary>
        /// <param name="Personnel">objet personnel à mettre a jour</param>
        public void UpdPersonnel(Personnel p) 
        { 
            personnelAccess.UpdPersonnel(p); 
        }

        /// <summary>
        /// Demande de supprimer un personnel dans la base de données
        /// </summary>
        /// <param name="Personnel">objet personnel à supprimer</param>
        public void DelPersonnel(Personnel p) 
        { 
            personnelAccess.DelPersonnel(p); 
        }
    }
}