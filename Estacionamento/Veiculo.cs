// ...existing code...
public class Veiculo
{
    public string Placa { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;

    public Veiculo() { }
    public Veiculo(string modelo, string placa)
    {
        Modelo = modelo;
        Placa = placa;
    }

    public override string ToString()
    {
        return $"{Modelo};{Placa}";
    }

    public static Veiculo? FromString(string linha)
    {
        if (string.IsNullOrWhiteSpace(linha))
            return null;

        var partes = linha.Split(';');
        if (partes.Length < 2)
            return null;

        var modelo = partes[0].Trim();
        var placa = partes[1].Trim();

        if (string.IsNullOrEmpty(placa))
            return null;

        return new Veiculo(modelo, placa);
    }
}
// ...existing code...