namespace GerenciadorEstoque.Modelos

{
    public class Produto
    {
        public int Id { get; }
        public string Nome { get; private set; }
        public int Quantidade { get; private set; }
        public decimal Valor { get; private set; } 

        public Produto(int id, string nome, int quantidade, decimal valor)
        {
            Id = id;
            Nome = nome;
            Quantidade = quantidade;
            Valor = valor;
        }

        public void AdicionarEstoque(int quantidade)
        {
            if (quantidade < 0)
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade a adicionar não pode ser negativa.");
            Quantidade += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            if (quantidade < 0)
                throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade a remover não pode ser negativa.");
            if (quantidade > Quantidade)
                throw new InvalidOperationException("Quantidade insuficiente em estoque.");
            Quantidade -= quantidade;
        }

        public void AtualizarValor(decimal novoValor)
        {
            if (novoValor < 0)
                throw new ArgumentException("O valor do produto não pode ser negativo.");
            Valor = novoValor;
        }

        public void AtualizarNome(string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
                throw new ArgumentException("O nome não pode ser vazio.");
            Nome = novoNome;
        }
    }
}