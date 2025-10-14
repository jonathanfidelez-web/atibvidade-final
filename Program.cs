using System;

namespace CalculadoraConsole
{
    
    class Program
    {
        static void Main(string[] args)
        {
           
            Calculadora calc = new Calculadora();

            bool continuar = true;

            
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("===== CALCULADORA EM C# =====");
                Console.WriteLine("1 - Soma");
                Console.WriteLine("2 - Subtração");
                Console.WriteLine("3 - Multiplicação");
                Console.WriteLine("4 - Divisão");
                Console.WriteLine("5 - Potenciação");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

               
                switch (opcao)
                {
                    case "1":
                        calc.ExecutarOperacao("soma");
                        break;

                    case "2":
                        calc.ExecutarOperacao("subtracao");
                        break;

                    case "3":
                        calc.ExecutarOperacao("multiplicacao");
                        break;

                    case "4":
                        calc.ExecutarOperacao("divisao");
                        break;

                    case "5":
                        calc.ExecutarOperacao("potencia");
                        break;

                    case "0":
                        continuar = false;
                        Console.WriteLine("Encerrando o programa...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente!");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }

    
    class Calculadora
    {
      
        public void ExecutarOperacao(string operacao)
        {
            try
            {
              
                Console.Write("Digite o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Digite o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double resultado = 0;

               
                switch (operacao)
                {
                    case "soma":
                        resultado = Somar(num1, num2);
                        Console.WriteLine($"Resultado da soma: {resultado}");
                        break;

                    case "subtracao":
                        resultado = Subtrair(num1, num2);
                        Console.WriteLine($"Resultado da subtração: {resultado}");
                        break;

                    case "multiplicacao":
                        resultado = Multiplicar(num1, num2);
                        Console.WriteLine($"Resultado da multiplicação: {resultado}");
                        break;

                    case "divisao":
                        resultado = Dividir(num1, num2);
                        Console.WriteLine($"Resultado da divisão: {resultado}");
                        break;

                    case "potencia":
                        resultado = Potenciar(num1, num2);
                        Console.WriteLine($"Resultado da potenciação: {resultado}");
                        break;

                    default:
                        Console.WriteLine("Operação inválida!");
                        break;
                }
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Erro: Divisão por zero não é permitida!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Erro: Entrada inválida. Digite apenas números!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

       

        private double Somar(double a, double b)
        {
            return a + b;
        }

        private double Subtrair(double a, double b)
        {
            return a - b;
        }

        private double Multiplicar(double a, double b)
        {
            return a * b;
        }

        private double Dividir(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException();
            return a / b;
        }

        private double Potenciar(double a, double b)
        {
            return Math.Pow(a, b);
        }
    }
}