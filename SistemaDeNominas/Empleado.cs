namespace SistemaDeNominas
{
    public abstract class Empleado
    {
        public string Nombre { get; }
        public string Apellido { get; }
        public string SeguroSocial { get; }

        protected Empleado(string nombre, string apellido, string ssn)
        {
            Nombre = nombre;
            Apellido = apellido;
            SeguroSocial = ssn;
        }

        public abstract decimal CalcularIngresos();

        public override string ToString() =>
            $"{Nombre} {Apellido} - SSN: {SeguroSocial}";
    }
}