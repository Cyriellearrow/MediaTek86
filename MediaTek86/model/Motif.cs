namespace MediaTek86.model
{
    /// <summary>
    /// Motif d'une absence
    /// </summary>
    public class Motif
    {
        public int Id { get; }
        public string Libelle { get; }

        public Motif(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        public override string ToString()
        {
            return Libelle;
        }
    }
}