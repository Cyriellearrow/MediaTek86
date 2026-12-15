namespace MediaTek86.model
{
    /// <summary>
    /// Service d'affectation d'un personnel
    /// </summary>
    public class Service
    {
        public int Id { get; }
        public string Nom { get; }

        /// <summary>
        /// Valoriser les propriétés du service
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nom"></param>
        public Service(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }

        /// <summary>
        /// Affichage dans les listes déroulantes
        /// </summary>
        /// <returns>le nom du service</returns>
        public override string ToString()
        {
            return Nom;
        }
    }
}