// ...existing code...
using System;
using System.IO;
using System.Collections.Generic;

// Classe responsável por gerenciar os veículos e o arquivo
public class Estacionamento
{
    private readonly List<Veiculo> veiculos = new List<Veiculo>();
    private readonly string arquivo = Path.Combine(AppContext.BaseDirectory, "Estacionamento.txt");

    // Construtor: carrega veículos do arquivo, ignorando linhas inválidas
    public Estacionamento()
    {
        if (File.Exists(arquivo))
        {
            foreach (var linha in File.ReadAllLines(arquivo))
            {
                var v = Veiculo.FromString(linha);
                if (v != null)
                    veiculos.Add(v);
            }
        }
    }

    // Métodos originais
    public void Adicionar(Veiculo v)
    {
        if (v == null || string.IsNullOrWhiteSpace(v.Placa))
            return;

        veiculos.Add(v);
        Salvar();
    }

    public bool Remover(string placa)
    {
        var encontrado = veiculos.Find(x => string.Equals(x.Placa, placa, StringComparison.OrdinalIgnoreCase));
        if (encontrado == null) return false;
        veiculos.Remove(encontrado);
        Salvar();
        return true;
    }

    public IEnumerable<Veiculo> Listar() => veiculos;

    private void Salvar()
    {
        File.WriteAllLines(arquivo, veiculos.ConvertAll(v => v.ToString()));
    }

    // Wrappers com os nomes que o Program.cs espera
    public void AdicionarVeiculo(Veiculo v) => Adicionar(v);
    public bool RemoverVeiculo(string placa) => Remover(placa);
    public IEnumerable<Veiculo> ListarVeiculos() => Listar();
}
// ...existing code...