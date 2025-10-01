using crudEmpresa.Data;
using crudEmpresa.Models.Dtos;
using MeuProjeto.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace crudEmpresa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresasController : ControllerBase
    {
        private readonly AppDbContext _context;
        // Lista de UFs Brasileiras para validação
        private readonly List<string> _ufs = new List<string> {
            "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO",
            "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI",
            "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"
        };

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        // --- READ: Listar e Pesquisar (GET /api/empresas) ---
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpresaListagemDto>>> GetEmpresas(
            [FromQuery] string? termoPesquisa)
        {
            var query = _context.Empresas.AsQueryable();

            // Pesquisa por Razão Social, Nome Fantasia ou CNPJ
            if (!string.IsNullOrWhiteSpace(termoPesquisa))
            {
                var termo = termoPesquisa.Trim().ToUpper();
                query = query.Where(e =>
                    e.RazaoSocial.ToUpper().Contains(termo) ||
                    e.NomeFantasia.ToUpper().Contains(termo) ||
                    e.CNPJ.Replace(".", "").Replace("/", "").Replace("-", "").Contains(termo.Replace(".", "").Replace("/", "").Replace("-", ""))
                );
            }

            // Seleciona APENAS os campos requeridos para a listagem (usando DTO)
            var empresasDto = await query
                .Select(e => new EmpresaListagemDto
                {
                    Id = e.Id,
                    RazaoSocial = e.RazaoSocial,
                    NomeFantasia = e.NomeFantasia,
                    CNPJ = e.CNPJ,
                    Telefone = e.Telefone,
                    Email = e.Email
                })
                .ToListAsync();

            if (!empresasDto.Any())
            {
                return NotFound("Nenhuma empresa encontrada com os critérios de pesquisa.");
            }

            return Ok(empresasDto);
        }

        // --- READ: Obter por ID (GET /api/empresas/5) ---
        [HttpGet("{id}")]
        public async Task<ActionResult<Empresa>> GetEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa == null)
            {
                return NotFound("Empresa não encontrada.");
            }

            return empresa;
        }

        // --- CREATE: Criar nova empresa (POST /api/empresas) ---
        [HttpPost]
        public async Task<ActionResult<Empresa>> PostEmpresa(Empresa empresa)
        {
            // Validações adicionais (CNPJ único, Estado UF)
            if (await _context.Empresas.AnyAsync(e => e.CNPJ == empresa.CNPJ))
            {
                return BadRequest("O CNPJ informado já está cadastrado.");
            }

            if (!_ufs.Contains(empresa.EstadoUF.ToUpper()))
            {
                return BadRequest("O Estado (UF) informado é inválido. Deve ser uma UF brasileira válida.");
            }

            // Garante que a data de cadastro seja gerada na criação
            empresa.DataCadastro = DateTime.Now;

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpresa), new { id = empresa.Id }, empresa);
        }

        // --- UPDATE: Atualizar empresa (PUT /api/empresas/5) ---
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpresa(int id, Empresa empresa)
        {
            if (id != empresa.Id)
            {
                return BadRequest("O ID na URL não corresponde ao ID da empresa no corpo da requisição.");
            }

            // Validações adicionais (CNPJ único, Estado UF)
            // Verifica se o CNPJ existe em OUTRA empresa
            if (await _context.Empresas.AnyAsync(e => e.CNPJ == empresa.CNPJ && e.Id != id))
            {
                return BadRequest("O CNPJ informado já está cadastrado em outra empresa.");
            }

            if (!_ufs.Contains(empresa.EstadoUF.ToUpper()))
            {
                return BadRequest("O Estado (UF) informado é inválido. Deve ser uma UF brasileira válida.");
            }

            _context.Entry(empresa).State = EntityState.Modified;

            // Exclui a modificação na Data de Cadastro
            _context.Entry(empresa).Property(e => e.DataCadastro).IsModified = false;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpresaExists(id))
                {
                    return NotFound("Empresa não encontrada.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // --- DELETE: Deletar empresa (DELETE /api/empresas/5) ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null)
            {
                return NotFound("Empresa não encontrada.");
            }

            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmpresaExists(int id)
        {
            return _context.Empresas.Any(e => e.Id == id);
        }
    
}
}
