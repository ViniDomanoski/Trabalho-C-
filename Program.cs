// Program.cs
using GerenciadorEstoque.Modelos;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços ao contêiner.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adiciona a classe Estoque como um Singleton
// Isso garante que a mesma instância seja usada em toda a aplicação
builder.Services.AddSingleton<Estoque>();


// Configura CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

// Ativa CORS
app.UseCors("AllowAll");

// Configura Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoints da API (agora recebendo 'Estoque' por injeção de dependência)

// Listar todos os produtos
app.MapGet("/produtos", (Estoque estoque) =>
{
    return Results.Ok(estoque.ObterTodosProdutos());
});

// Obter produto por ID
app.MapGet("/produtos/{id}", (int id, Estoque estoque) =>
{
    var produto = estoque.ObterProdutoPorId(id);
    return produto != null ? Results.Ok(produto) : Results.NotFound();
});

// Adicionar novo produto
app.MapPost("/produtos", (Produto novoProduto, Estoque estoque) =>
{
    try
    {
        estoque.AdicionarProduto(novoProduto);
        return Results.Created($"/produtos/{novoProduto.Id}", novoProduto);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Atualizar produto
app.MapPut("/produtos/{id}", (int id, Produto produtoAtualizado, Estoque estoque) =>
{
    try
    {
        var atualizado = estoque.AtualizarProduto(id, produtoAtualizado.Nome, produtoAtualizado.Valor);
        return atualizado ? Results.Ok() : Results.NotFound();
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

// Remover produto
app.MapDelete("/produtos/{id}", (int id, Estoque estoque) =>
{
    var removido = estoque.RemoverProduto(id);
    return removido ? Results.Ok() : Results.NotFound();
});

app.Run();