
using Microsoft.EntityFrameworkCore;
using DesafioSprint03_Web.Models;

namespace DesafioSprint03_Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lanche> Lanches { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedido { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        // COMBOS
        public DbSet<Combo> Combos { get; set; }
        public DbSet<ComboItem> ComboItens { get; set; }

        // COMBOS NOS PEDIDOS
        public DbSet<PedidoCombo> PedidoCombos { get; set; }
        public DbSet<PedidoComboItem> PedidoComboItens { get; set; }

        // RECUPERAÇÃO DE SENHA
        public DbSet<RecuperacaoSenha> RecuperacoesSenha { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // RELACIONAMENTO PEDIDO E USUARIO
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.usuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIONAMENTO PEDIDO E ITENS DO PEDIDO
            modelBuilder.Entity<ItemPedido>()
                .HasOne(i => i.Pedido)
                .WithMany(p => p.ItensPedido)
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // RELACIONAMENTO ITEM DO PEDIDO E LANCHE
            modelBuilder.Entity<ItemPedido>()
                .HasOne(i => i.Lanche)
                .WithMany(l => l.ItensPedido)
                .HasForeignKey(i => i.LancheId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIONAMENTO COMBO E ITENS DO COMBO
            modelBuilder.Entity<ComboItem>()
                .HasOne(ci => ci.Combo)
                .WithMany(c => c.Itens)
                .HasForeignKey(ci => ci.ComboId)
                .OnDelete(DeleteBehavior.Cascade);

            // RELACIONAMENTO PEDIDO E COMBOS
            modelBuilder.Entity<PedidoCombo>()
                .HasOne(pc => pc.Pedido)
                .WithMany(p => p.Combos)
                .HasForeignKey(pc => pc.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // RELACIONAMENTO PEDIDO COMBO E COMBO ORIGINAL
            modelBuilder.Entity<PedidoCombo>()
                .HasOne(pc => pc.Combo)
                .WithMany()
                .HasForeignKey(pc => pc.ComboId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIONAMENTO PEDIDO COMBO E SEUS PRODUTOS
            modelBuilder.Entity<PedidoComboItem>()
                .HasOne(pci => pci.PedidoCombo)
                .WithMany(pc => pc.Itens)
                .HasForeignKey(pci => pci.PedidoComboId)
                .OnDelete(DeleteBehavior.Cascade);

            // RELACIONAMENTO PRODUTOS ESCOLHIDOS E LANCHES
            modelBuilder.Entity<PedidoComboItem>()
                .HasOne(pci => pci.Lanche)
                .WithMany()
                .HasForeignKey(pci => pci.LancheId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIONAMENTO RECUPERAÇÃO DE SENHA E USUÁRIO
            modelBuilder.Entity<RecuperacaoSenha>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // ÍNDICE ÚNICO DO TOKEN HASH
            modelBuilder.Entity<RecuperacaoSenha>()
                .HasIndex(r => r.TokenHash)
                .IsUnique();

            // PRECISÃO DOS VALORES MONETÁRIOS
            modelBuilder.Entity<Lanche>()
                .Property(l => l.preco)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ItemPedido>()
                .Property(i => i.PrecoUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.ValorTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.TaxaEntrega)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pedido>()
                .Property(p => p.DistanciaKm)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Combo>()
                .Property(c => c.PrecoFixo)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Combo>()
                .Property(c => c.Desconto)
                .HasPrecision(10, 2);

            modelBuilder.Entity<PedidoCombo>()
                .Property(pc => pc.PrecoUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<PedidoComboItem>()
                .Property(pci => pci.PrecoUnitario)
                .HasPrecision(10, 2);
        }
    }
}
