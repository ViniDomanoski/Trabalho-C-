// GerenciadorDeArquivo.cs
using GerenciadorEstoque.Modelos;
using System.Text.Json;

public static class GerenciadorDeArquivo
{
    private static readonly string _caminhoArquivo = "estoque.json";

    // Carrega os produtos do arquivo JSON
    public static List<Produto> CarregarProdutos()
    {
        if (!File.Exists(_caminhoArquivo))
        {
            return new List<Produto>(); // Retorna lista vazia se o arquivo não existe
        }

        var json = File.ReadAllText(_caminhoArquivo);
        // Se o arquivo estiver vazio, retorna uma lista vazia para evitar erros
        if (string.IsNullOrWhiteSpace(json))
        {
             return new List<Produto>();
        }

        return JsonSerializer.Deserialize<List<Produto>>(json) ?? new List<Produto>();
    }

    // Salva a lista de produtos no arquivo JSON
    public static void SalvarProdutos(IEnumerable<Produto> produtos)
    {
        var options = new JsonSerializerOptions { WriteIndented = true }; // Para o JSON ficar formatado
        var json = JsonSerializer.Serialize(produtos, options);
        File.WriteAllText(_caminhoArquivo, json);
    }
}