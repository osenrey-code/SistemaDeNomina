namespace SistemaDeNominas
{
    public class EmpleadoPorHoras : Empleado
    {
        public decimal PagoHora { get; }
        public decimal Horas { get; }

        public EmpleadoPorHoras(string nombre, string apellido, string ssn, decimal pagoHora, decimal horas)
            : base(nombre, apellido, ssn)
        {
            PagoHora = pagoHora;
            Horas = horas;
        }

        public override decimal CalcularIngresos()
        {
            if (Horas <= 40)
                return PagoHora * Horas;
            return (PagoHora * 40) + ((Horas - 40) * PagoHora * 1.5m);
        }
    }
}
