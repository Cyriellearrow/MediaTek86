namespace MediaTek86.model
{
    /// <summary>
    /// Service d'affectation d'un personnel
    /// </summary>
    public class Service
    {
        public int Id { get; }
        public string Nom { get; }

        public Service(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }

        /// <summary>
        /// Affichage dans les listes déroulantes
        /// </summary>
        public override string ToString()
        {
            return Nom;
        }
    }
}