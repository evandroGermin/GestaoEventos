using GestaoEventos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoEventos.Data;

public class ApplicationDbContext : IdentityDbContext
{
    //Passo 2: Appos criar model, declara-la no Context
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Aqui nós declaramos Model

    public DbSet<Categoria> Categorias { get; set; }

    public DbSet<Local> Locais { get; set; }

    //Passo 3: Criar Migration que será responsável por criar uma estrutura em SQL, baseando-se na Model
    //Comandos: add-migration AddCategorias ; Update-database


}
