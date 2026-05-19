namespace SistemaDeNominas
{
    public class EmpleadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; }
        public decimal TarifaComision { get; }

        public EmpleadoPorComision(string nombre, string apellido, string ssn, decimal ventas, decimal tarifa)
            : base(nombre, apellido, ssn)
        {
            VentasBrutas = ventas;
            TarifaComision = tarifa;
        }

        public override decimal CalcularIngresos() =>
            VentasBrutas * TarifaComision;
    }
}
