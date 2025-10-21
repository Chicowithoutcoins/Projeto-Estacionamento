// ...existing code...
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Veiculo> veiculos = new();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("1 - Cadastrar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            string? opc = Console.ReadLine();

            if (opc == "1")
            {
                Console.Write("Digite o modelo: ");
                string? modelo = Console.ReadLine();
                Console.Write("Digite a placa: ");
                string? placa = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(modelo) && !string.IsNullOrWhiteSpace(placa))
                {
                    veiculos.Add(new Veiculo(modelo!.Trim(), placa!.Trim()));
                    Console.WriteLine("Veículo cadastrado.");
                }
                else
                {
                    Console.WriteLine("Modelo ou placa inválidos.");
                }
                Console.WriteLine("Pressione Enter para continuar...");
                Console.ReadLine();
            }
            else if (opc == "2")
            {
                Console.Write("Digite a placa a remover: ");
                string? placa = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(placa))
                {
                    int removed = veiculos.RemoveAll(v => v.Placa.Equals(placa!.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (removed > 0)
                        Console.WriteLine("Veículo(s) removido(s).");
                    else
                        Console.WriteLine("Veículo não encontrado.");
                }
                else
                {
                    Console.WriteLine("Placa inválida.");
                }
                Console.WriteLine("Pressione Enter para continuar...");
                Console.ReadLine();
            }
            else if (opc == "3")
            {
                if (veiculos.Count == 0)
                {
                    Console.WriteLine("Nenhum veículo cadastrado.");
                }
                else
                {
                    Console.WriteLine("Veículos cadastrados:");
                    foreach (var v in veiculos)
                        Console.WriteLine($"{v.Modelo} -> {v.Placa}");
                }
                Console.WriteLine("Pressione Enter para continuar...");
                Console.ReadLine();
            }
            else if (opc == "4")
            {
                break;
            }
        }
    }
}
// ...existing code...