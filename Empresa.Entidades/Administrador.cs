namespace Empresa.Entidades
{
    public class Administrador : Usuario
    {
        public string NivelAcceso { get; set; } = "Total";

        public Administrador()
        {
            Rol = "Administrador";
        }
    }
}