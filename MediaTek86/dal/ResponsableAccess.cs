using System.Collections.Generic;
using MediaTek86.model;

namespace MediaTek86.dal
{
    /// <summary>
    /// Classe permettant de gérer les demandes concernant la table responsable
    /// </summary>
    public class ResponsableAccess
    {
        /// <summary>
        /// Instance unique de l'accès aux données
        /// </summary>
        private readonly Access access = null;

        /// <summary>
        /// Constructeur : récupère l'instance unique d'accès aux données
        /// </summary>
        public ResponsableAccess()
        {
            access = Access.GetInstance();
        }

        /// <summary>
        /// Vérifie le login / mot de passe (mot de passe haché en SHA2-256 dans la BDD)
        /// </summary>
        /// <param name="responsable">login et mot de passe saisi (en clair)</param>
        /// <returns>vrai si les informations correspondent à un responsable</returns>
        public bool ControleAuthentification(Responsable responsable)
        {
            string req = "select * from responsable where login=@login and pwd=SHA2(@pwd, 256)";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@login", responsable.Login },
                { "@pwd", responsable.Pwd }
            };
            List<object[]> records = access.Manager.ReqSelect(req, parameters);
            return records != null && records.Count > 0;
        }
    }
}