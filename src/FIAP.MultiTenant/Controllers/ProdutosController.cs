using FIAP.MultiTenant.API.Extensions;
using FIAP.MultiTenant.Data.Context;
using FIAP.MultiTenant.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FIAP.MultiTenant.API.Controllers;

[ApiController]
[Route("api/produto")]
[Authorize]
public class ProdutosController : ControllerBase
{
    private readonly MultiTenantDbContext _context;

    public ProdutosController(MultiTenantDbContext context)
    {
        _context = context;
    }

    // GET: api/produto
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> ObterTodosAsync()
    {
        var clienteId = User.ClienteId();
        return await _context.Produtos.ToListAsync();
    }
}
