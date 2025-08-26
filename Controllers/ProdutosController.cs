using Microsoft.AspNetCore.Mvc;
using GerenciadorEstoque.Modelos;

namespace GerenciadorEstoque.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly Estoque _estoque;

        public ProdutosController()
        {
            _estoque = new Estoque();
        }

        [HttpGet]
        public IActionResult ObterProdutos()
        {
            return Ok(_estoque.ObterTodosProdutos());
        }

        [HttpGet("{id}")]
        public IActionResult ObterProduto(int id)
        {
            var produto = _estoque.ObterProdutoPorId(id);
            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        [HttpPost]
        public IActionResult AdicionarProduto([FromBody] Produto produto)
        {
            try
            {
                _estoque.AdicionarProduto(produto);
                return CreatedAtAction(nameof(ObterProduto), new { id = produto.Id }, produto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarProduto(int id, [FromBody] Produto produtoAtualizado)
        {
            try
            {
                bool atualizado = _estoque.AtualizarProduto(id, produtoAtualizado.Nome, produtoAtualizado.Valor);
                if (atualizado)
                    return NoContent();
                else
                    return NotFound("Produto não encontrado.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult RemoverProduto(int id)
        {
            bool removido = _estoque.RemoverProduto(id);
            if (removido)
                return NoContent();
            else
                return NotFound("Produto não encontrado.");
        }
    }
}
