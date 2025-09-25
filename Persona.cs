using System;

public class Persona
{

   public string Nombre { get; set; }
    public string Apellido { get; set; }
    public byte Edad { get; set; }
    public int Cedula { get; set; }
    public string Correo { get; set; }
    public int Telefono { get; set; }
    public double Peso { get; set; }
    public double Altura { get; set; }

    public Persona(String nombre, String apellido, byte edad, int cedula, String correo,
    int telefono, double peso, double altura)
    {
        Nombre = nombre;
        Apellido = apellido;
        Edad = edad;
        Cedula = cedula;
        Correo = correo;
        Telefono = telefono;
        Peso = peso;
        Altura = altura;
    }
}