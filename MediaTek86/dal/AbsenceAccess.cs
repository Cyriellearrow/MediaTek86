using System;
using System.Collections.Generic;
using MediaTek86.model;

namespace MediaTek86.dal
{
    /// <summary>
    /// Classe permettant de gérer les demandes concernant les tables absence et motif
    /// </summary>
    public class AbsenceAccess
    {
        /// <summary>
        /// Instance unique de l'accès aux données
        /// </summary>
        private readonly Access access = null;

        /// <summary>
        /// Constructeur pour créer l'accès aux données
        /// </summary>
        public AbsenceAccess()
        {
            access = Access.GetInstance();
        }

        /// <summary>
        /// Liste des motifs
        /// </summary>
        /// <returns>Liste des motifs</returns>
        public List<Motif> GetLesMotifs()
        {
            List<Motif> lesMotifs = new List<Motif>();
            foreach (object[] r in access.Manager.ReqSelect("select idmotif, libelle from motif order by libelle"))
            {
                lesMotifs.Add(new Motif(Convert.ToInt32(r[0]), Convert.ToString(r[1])));
            }
            return lesMotifs;
        }

        /// <summary>
        /// Absences d'un personnel, de la plus récente à la plus ancienne
        /// </summary>
        /// <returns>Liste des absences</returns>
        public List<Absence> GetLesAbsences(int idPersonnel)
        {
            string req = "select a.idpersonnel, a.datedebut, a.datefin, a.idmotif, m.libelle ";
            req += "from absence a join motif m on a.idmotif = m.idmotif ";
            req += "where a.idpersonnel=@idpersonnel order by a.datedebut desc";
            List<Absence> lesAbsences = new List<Absence>();
            foreach (object[] r in access.Manager.ReqSelect(req, new Dictionary<string, object> { { "@idpersonnel", idPersonnel } }))
            {
                lesAbsences.Add(new Absence(
                    Convert.ToInt32(r[0]), Convert.ToDateTime(r[1]), Convert.ToDateTime(r[2]),
                    Convert.ToInt32(r[3]), Convert.ToString(r[4])));
            }
            return lesAbsences;
        }
        
        /// <summary>
        /// Ajoute une absence à la base de données
        /// </summary>
        /// <param name="absence">objet absence à ajouter</param>
        public void AddAbsence(Absence absence)
        {
            string req = "insert into absence(idpersonnel, datedebut, datefin, idmotif) ";
            req += "values (@idpersonnel, @datedebut, @datefin, @idmotif)";
            access.Manager.ReqUpdate(req, new Dictionary<string, object>
            {
                { "@idpersonnel", absence.IdPersonnel },
                { "@datedebut", absence.DateDebut },
                { "@datefin", absence.DateFin },
                { "@idmotif", absence.IdMotif }
            });
        }

        /// <summary>
        /// Modifie une absence (identifiée par le personnel et son ancienne date de début)
        /// </summary>
        /// <param name="absence">objet absence à modifier</param>
        /// <param name="ancienneDateDebut">ancienne date de l'absence à modifier</param>
        public void UpdAbsence(Absence absence, DateTime ancienneDateDebut)
        {
            string req = "update absence set datedebut=@datedebut, datefin=@datefin, idmotif=@idmotif ";
            req += "where idpersonnel=@idpersonnel and datedebut=@ancienne";
            access.Manager.ReqUpdate(req, new Dictionary<string, object>
            {
                { "@idpersonnel", absence.IdPersonnel },
                { "@datedebut", absence.DateDebut },
                { "@datefin", absence.DateFin },
                { "@idmotif", absence.IdMotif },
                { "@ancienne", ancienneDateDebut }
            });
        }

        /// <summary>
        /// Supprime une absence d'un personnel
        /// </summary>
        /// <param name="absence"></param>
        public void DelAbsence(Absence absence)
        {
            string req = "delete from absence where idpersonnel=@idpersonnel and datedebut=@datedebut";
            access.Manager.ReqUpdate(req, new Dictionary<string, object>
            {
                { "@idpersonnel", absence.IdPersonnel },
                { "@datedebut", absence.DateDebut }
            });
        }

        /// <summary>
        /// Vrai si une autre absence du personnel chevauche la période donnée.
        /// </summary>
        /// /// <param name="idPersonnel">ID du personnel</param>
        /// <param name="debut">date de début de la période à vérifier</param>
        /// <param name="fin">date de fin de la période à vérifier</param>
        /// <param name="ancienneDateDebut">Ancienne date de l'absence à modifier</param>
        public bool ChevauchementExiste(int idPersonnel, DateTime debut, DateTime fin, DateTime? ancienneDateDebut)
        {
            string req = "select count(*) from absence where idpersonnel=@idpersonnel ";
            req += "and datedebut <= @fin and datefin >= @debut";
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "@idpersonnel", idPersonnel },
                { "@debut", debut },
                { "@fin", fin }
            };
            if (ancienneDateDebut.HasValue)
            {
                req += " and datedebut <> @ancienne";
                parameters.Add("@ancienne", ancienneDateDebut.Value);
            }
            List<object[]> res = access.Manager.ReqSelect(req, parameters);
            return Convert.ToInt32(res[0][0]) > 0;
        }
    }
}