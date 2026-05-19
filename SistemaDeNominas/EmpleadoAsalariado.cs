namespace SistemaDeNominas
{
    public class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; }

        public EmpleadoAsalariado(string nombre, string apellido, string ssn, decimal salario)
            : base(nombre, apellido, ssn)
        {
            SalarioSemanal = salario;
        }

        public override decimal CalcularIngresos() => SalarioSemanal;
    }
}
