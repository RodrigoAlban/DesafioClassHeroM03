Console.Write("Digite uma letra (A, B, C, D, F) referente ao conceito escolar: ");
string input = Console.ReadLine() ?? "";
input = input.ToUpper();

switch (input)
{
  case "A":
    Console.WriteLine("A - Excelente");
    break;
  case "B":
    Console.WriteLine("B - Bom");
    break;
  case "C":
    Console.WriteLine("C - Regular");
    break;
  case "D":
    Console.WriteLine("D - Insuficiente");
    break;
  case "F":
    Console.WriteLine("F - Reprovado");
    break;
  default:
    Console.WriteLine("Nota inválida.");
    break;
}
