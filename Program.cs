internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Calculadora IMC");

        Console.WriteLine("Ingrese su nombre");
        String nombre = Console.ReadLine();

        Console.WriteLine("Ingrese su apellido");
        String apellido = Console.ReadLine();

        Console.WriteLine("Ingrese su edad");
        byte edad = Byte.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su cedula");
        int cedula = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su correo electronico");
        String correo = Console.ReadLine();

        Console.WriteLine("Ingrese su numero de telefono");
        int telefono = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su peso (Kg)");
        Double peso = Double.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese su altura (m)");
        Double altura = Double.Parse(Console.ReadLine());

        Persona persona = new Persona(nombre, apellido, edad, cedula, correo, telefono, peso, altura);
         
        calculo_IMC calculadora = new calculo_IMC();
        calculadora.clasificacion(persona);
    }
}