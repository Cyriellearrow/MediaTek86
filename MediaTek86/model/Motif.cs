namespace MediaTek86.model
{
    /// <summary>
    /// Motif d'une absence
    /// </summary>
    public class Motif
    {
        public int Id { get; }
        public string Libelle { get; }

        /// <summary>
        /// Valorise les propriétés
        /// </summary>
        /// <param name="id"></param>
        /// <param name="libelle"></param>
        public Motif(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        /// <summary>
        /// Obtenir le libellé du motif
        /// </summary>
        /// <returns>le libellé du motif</returns>
        public override string ToString()
        {
            return Libelle;
        }
    }
}