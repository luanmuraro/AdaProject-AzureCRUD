using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;

public class CrudProdutos
{
    private readonly AppDbContext _context;

    public CrudProdutos(AppDbContext context)
    {
        _context = context;
    }

    // 1. GetAll - GET - products
    [Function("GetAll")]
    public async Task<HttpResponseData> GetAll([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products")] HttpRequestData req)
    {
        var produtos = await _context.Produtos.ToListAsync();
        
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(produtos);
        return response;
    }

    // 2. GetById - GET - products/{id}
    [Function("GetById")]
    public async Task<HttpResponseData> GetById([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/{id}")] HttpRequestData req, int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        
        // Retorna 404 caso o ID não exista no banco
        if (produto == null) return req.CreateResponse(HttpStatusCode.NotFound);

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(produto);
        return response;
    }

    // 3. Create - POST - products + body(json)
   [Function("Create")]
    public async Task<HttpResponseData> Create([HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "products")] HttpRequestData req)
    {
        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var produto = JsonSerializer.Deserialize<Produto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Nova checagem para evitar o aviso de nulo
        if (produto == null) return req.CreateResponse(HttpStatusCode.BadRequest);

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        var response = req.CreateResponse(HttpStatusCode.Created);
        await response.WriteAsJsonAsync(produto);
        return response;
    }

    // 4. Update - PUT - products/{id} + body(json)
    [Function("Update")]
    public async Task<HttpResponseData> Update([HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "products/{id}")] HttpRequestData req, int id)
    {
        var produtoExistente = await _context.Produtos.FindAsync(id);
        if (produtoExistente == null) return req.CreateResponse(HttpStatusCode.NotFound);

        var body = await new StreamReader(req.Body).ReadToEndAsync();
        var dadosAtualizados = JsonSerializer.Deserialize<Produto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Nova checagem para evitar o aviso de nulo
        if (dadosAtualizados == null) return req.CreateResponse(HttpStatusCode.BadRequest);

        produtoExistente.Nome = dadosAtualizados.Nome;

        await _context.SaveChangesAsync();

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(produtoExistente);
        return response;
    }

    // 5. Delete - DELETE - products/{id}
    [Function("Delete")]
    public async Task<HttpResponseData> Delete([HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "products/{id}")] HttpRequestData req, int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return req.CreateResponse(HttpStatusCode.NotFound);

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        // Retorna 204 No Content (padrão REST para deleção bem-sucedida)
        return req.CreateResponse(HttpStatusCode.NoContent);
    }
}