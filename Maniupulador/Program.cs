namespace Maniupulador;

class Program
{

    static void Main(string[] args)
    {

        Calculadora();
        Corrector();
        Analizador();
    }

    public static void Calculadora()
    {
        Console.WriteLine("Ingrese su fecha de nacimiento (formato: yyyy,MM,dd):");
        string input = Console.ReadLine();

        DateTime birthday = DateTime.Parse(input);

        DateTime hoy = DateTime.Now;
        int edad = hoy.Year - birthday.Year;

        if (hoy < birthday.AddYears(edad))
        {
            edad--;
        }

        Console.WriteLine($"Tu edad es: {edad}");
    }


    public static void Corrector( )
    {
        Console.WriteLine("Ingrese su nombre: ");
        string Nombre = Console.ReadLine();
        Nombre = Nombre.ToUpper().Trim();
        Console.WriteLine(Nombre);

    }

    public static void Analizador()
    {
        Console.WriteLine("Ingrese su correo electrónico:");
        string correo = Console.ReadLine();

        string[] partes = correo.Split('@');

        Console.WriteLine(partes[1]);
    }
}