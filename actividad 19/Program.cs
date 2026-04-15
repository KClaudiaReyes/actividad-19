
class Estudiante
{
    private string nombre;
    private int edad;
    private double notaFinal;

	

	public string Nombre
	{
		get { return Nombre; }
		set { if (value.Length > 3)
				Nombre = value;
			else
				Console.WriteLine("el nombre debe tener 3 caracteres");
		}
	}
	
	public int Edad
	{
		get { return edad; }
		set { if (value > 0 && value <100)
				edad = value;
			else Console.WriteLine("debe ingresar una edad real");		
		}
	}



	public double Notafinal
	{
		get { return notaFinal; }
		set { if(value >=0 && value <=100)
			notaFinal = value; 
		else ConsoleConsole.WriteLine("la nota debe de estar entre 0 y 100"
		}
	}



}