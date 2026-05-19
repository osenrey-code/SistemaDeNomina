using SistemaDeNominas;

namespace SistemaDeNominas
{
    public class EmpleadoBaseMasComision : EmpleadoPorComision
    {
        public decimal SalarioBase { get; }

        public EmpleadoBaseMasComision(string nombre, string apellido, string ssn,
            decimal ventas, decimal tarifa, decimal salarioBase)
            : base(nombre, apellido, ssn, ventas, tarifa)
        {
            SalarioBase = salarioBase;
        }

        public override decimal CalcularIngresos() =>
            (VentasBrutas * TarifaComision) + SalarioBase + (SalarioBase * 0.10m);
    }
}
