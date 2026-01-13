//o C# sempre reconhece tudo como string
// o const serve para informar que o valor a ser comparado ou validado é fixo



using System;
					
public class Program
{
	public static void Main()
	{
		Console.WriteLine("Validação de Acesso");
		Console.WriteLine("Digite a sua senha atual: ");
		int senhaDigitada = Convert.ToInt32(Console.ReadLine());
		const int senhaValidada = 1234;
		
		if(senhaValidada == senhaDigitada){
			Console.WriteLine("Acesso Permitido");
		}else{
			Console.WriteLine("Acesso Negado");
		}
	}
}