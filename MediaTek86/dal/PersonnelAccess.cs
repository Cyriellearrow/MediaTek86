using System;
using System.Collections.Generic;
using MediaTek86.model;

namespace MediaTek86.dal
{
    /// <summary>
    /// Classe permettant de gérer les demandes concernant les tables personnel et service
    /// </summary>
    public class PersonnelAccess
    {
        private readonly Access access = null;

        public PersonnelAccess()
        {
            access = Access.GetInstance();
        }

        /// <summary>
        /// Liste des services
        /// </summary>
        public List<Service> GetLesServices()
        {
            List<Service> lesServices = new List<Service>();
            foreach (object[] r in access.Manager.ReqSelect("select idservice, nom from service order by nom"))
            {
                lesServices.Add(new Service(Convert.ToInt32(r[0]), Convert.ToString(r[1])));
            }
            return lesServices;
        }

        /// <summary>
        /// Liste du personnel avec le nom de son service
        /// </summary>
        public List<Personnel> GetLesPersonnels()
        {
            string req = "select p.idpersonnel, p.nom, p.prenom, p.tel, p.mail, p.idservice, s.nom ";
            req += "from personnel p join service s on p.idservice = s.idservice ";
            req += "order by p.nom, p.prenom";
            List<Personnel> lesPersonnels = new List<Personnel>();
            foreach (object[] r in access.Manager.ReqSelect(req))
            {
                lesPersonnels.Add(new Personnel(
                    Convert.ToInt32(r[0]), Convert.ToString(r[1]), Convert.ToString(r[2]),
                    Convert.ToString(r[3]), Convert.ToString(r[4]),
                    Convert.ToInt32(r[5]), Convert.ToString(r[6])));
            }
            return lesPersonnels;
        }

        public void AddPersonnel(Personnel p)
        {
            string req = "insert into personnel(nom, prenom, tel, mail, idservice) ";
            req += "values (@nom, @prenom, @tel, @mail, @idservice)";
            access.Manager.ReqUpdate(req, new Dictionary<string, object>
            {
                { "@nom", p.Nom },
                { "@prenom", p.Prenom },
                { "@tel", p.Tel },
                { "@mail", p.Mail },
                { "@idservice", p.IdService }
            });
        }

        public void UpdPersonnel(Personnel p)
        {
            string req = "update personnel set nom=@nom, prenom=@prenom, tel=@tel, mail=@mail, idservice=@idservice ";
            req += "where idpersonnel=@idpersonnel";
            access.Manager.ReqUpdate(req, new Dictionary<string, object>
            {
                { "@idpersonnel", p.Id },
                { "@nom", p.Nom },
                { "@prenom", p.Prenom },
                { "@tel", p.Tel },
                { "@mail", p.Mail },
                { "@idservice", p.IdService }
            });
        }

        /// <summary>
        /// Supprime un personnel et ses absences
        /// </summary>
        public void DelPersonnel(Personnel p)
        {
            access.Manager.ReqUpdate("delete from absence where idpersonnel=@idpersonnel",
                new Dictionary<string, object> { { "@idpersonnel", p.Id } });
            access.Manager.ReqUpdate("delete from personnel where idpersonnel=@idpersonnel",
                new Dictionary<string, object> { { "@idpersonnel", p.Id } });
        }
    }
}