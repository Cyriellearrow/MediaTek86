namespace MediaTek86.model
{
    /// <summary>
    /// Responsable du personnel (utilisateur de l'application)
    /// </summary>
    public class Responsable
    {
        public string Login { get; }
        public string Pwd { get; }

        public Responsable(string login, string pwd)
        {
            Login = login;
            Pwd = pwd;
        }
    }
}