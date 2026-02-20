namespace Practica6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ejercicio 1
            //Console.WriteLine("Calculadora de días de vida.");
            //Console.Write("Ingrese su fecha de nacimiento (yyyy-MM-dd): ");
            //string fecha = Console.ReadLine();

            //DateTime fechaNacimiento = DateTime.Parse(fecha);
            //DateTime fechaActual = DateTime.Now;

            //TimeSpan diferencia = fechaActual - fechaNacimiento;

            //int diasVivo = (int)diferencia.TotalDays;

            //Console.WriteLine($"Tienes {diasVivo} días de vida");
            #endregion

            #region Ejercicio 2
            //Console.WriteLine("Ingresa tu nombre completo");

            //string nombre = Console.ReadLine()!;

            //string nombreSinEspacios = nombre.Trim();
            
            //string nombreMayuscula = nombreSinEspacios.ToUpper();

            //Console.WriteLine(nombreMayuscula);
            #endregion

            #region Ejercicio 3
            Console.WriteLine("Escribe tu correo electrónico");

            string email = Console.ReadLine()!;

            string dominioEmail = email.Split("@")[1];

            Console.WriteLine(dominioEmail);
            #endregion
        }
    }
}
