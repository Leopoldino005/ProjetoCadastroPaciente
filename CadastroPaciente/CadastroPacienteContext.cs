using CadastroPaciente.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroPaciente
{
    public class CadastroPacienteContext : DbContext
    {
        public CadastroPacienteContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes
        {
            get; set;
        }
        public DbSet<Doenca> Doencas
        {
            get; set;
        }
        public DbSet<PacienteDoenca> PacienteDoencas
        {
            get; set;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura a chave composta da tabela ponte usando caminhos explícitos
            modelBuilder.Entity<CadastroPaciente.Models.PacienteDoenca>()
                .HasKey(pd => new { pd.PacienteId, pd.DoencaId });

            // Relação Paciente -> PacienteDoenca
            modelBuilder.Entity<CadastroPaciente.Models.PacienteDoenca>()
                .HasOne(pd => pd.Paciente)
                .WithMany(p => p.PacienteDoencas)
                .HasForeignKey(pd => pd.PacienteId);

            // Relação Doenca -> PacienteDoenca
            modelBuilder.Entity<CadastroPaciente.Models.PacienteDoenca>()
                .HasOne(pd => pd.Doenca)
                .WithMany(d => d.PacienteDoencas)
                .HasForeignKey(pd => pd.DoencaId);
        }
    }
}