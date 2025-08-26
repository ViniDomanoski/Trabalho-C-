// Models/Estoque.cs
namespace GerenciadorEstoque.Modelos
{
    public class Estoque
    {
        private List<Produto> produtos;

        // O construtor agora carrega os produtos do arquivo
        public Estoque()
        {
            produtos = GerenciadorDeArquivo.CarregarProdutos();
        }

        private void SalvarAlteracoes()
        {
            GerenciadorDeArquivo.SalvarProdutos(produtos);
        }

        public void AdicionarProduto(Produto produto)
        {
            if (produtos.Any(p => p.Id == produto.Id))
            {
                throw new ArgumentException($"Já existe um produto com o ID {produto.Id}.");
            }
            if (produtos.Any(p => p.Nome.Equals(produto.Nome, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException($"Já existe um produto com o nome \"{produto.Nome}\".");
            }

            produtos.Add(produto);
            SalvarAlteracoes(); // Salva após adicionar
        }

        public Produto? ObterProdutoPorId(int id)
        {
            return produtos.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Produto> ObterTodosProdutos()
        {
            return produtos.AsReadOnly();
        }

        public bool RemoverProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                produtos.Remove(produto);
                SalvarAlteracoes(); // Salva após remover
                return true;
            }
            return false;
        }

        public bool AtualizarProduto(int id, string novoNome, decimal novoValor)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null)
            {
                if (!produto.Nome.Equals(novoNome, StringComparison.OrdinalIgnoreCase) &&
                    produtos.Any(p => p.Id != id && p.Nome.Equals(novoNome, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ArgumentException($"Já existe um produto com o nome \"{novoNome}\".");
                }
                produto.AtualizarNome(novoNome);
                produto.AtualizarValor(novoValor);
                SalvarAlteracoes(); // Salva após atualizar
                return true;
            }
            return false;
        }
    }
}