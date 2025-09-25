

public class calculo_IMC
{
    public double CalcularIMC(Persona persona)
    {
        if (persona.Altura <= 0) return 0;
        return Math.Round(persona.Peso / (persona.Altura * persona.Altura),2);

    }

    public void clasificacion(Persona persona)
    {

        double imc = CalcularIMC(persona);
        if (imc <= 0)
        {
            Console.WriteLine("No se puede calcular el IMC con las datos ingresados");
            return;
        }

        String composicionCorporal = "";
        String riesgo = "";

        if (imc < 18.5)
        {
            composicionCorporal = "Bajo peso";
            riesgo = "Riesgo de deficiencias nutricionales, anemia y osteoporosis.";
        }
        else if (imc <= 24.9)
        {
            composicionCorporal = "Normal";
            riesgo = "Riesgo bajo; estado saludable.";
        }
        else if (imc <= 29.9)
        {
            composicionCorporal = "Sobrepeso";
            riesgo = "Riesgo aumentado de enfermedades cardiovasculares, hipertensión y diabetes.";
        }
        else if (imc <= 34.9)
        {
            composicionCorporal = "Obesidad tipo 1";
            riesgo = "Riesgo alto de diabetes tipo 2, hipertensión y problemas cardiovasculares.";
        }
        else if (imc <= 39.9)
        {
            composicionCorporal = "Obesidad tipo 2";
            riesgo = "Riesgo muy alto de complicaciones graves: infartos, apnea del sueño, artrosis.";
        }
        else
        {
            composicionCorporal = "Obesidad tipo 3";
            riesgo = "Riesgo extremadamente alto: enfermedades cardiovasculares, metabólicas y mayor mortalidad.";
        }


        Console.WriteLine("Su IMC es de " + imc);
        Console.WriteLine("Su composicion corporal es " + composicionCorporal);
        Console.WriteLine(riesgo);
    }

}