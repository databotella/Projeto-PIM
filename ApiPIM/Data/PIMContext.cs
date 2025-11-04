using System;
using System.Collections.Generic;
using ApiPIM.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPIM.Data;

public partial class PIMContext : DbContext
{
    public PIMContext()
    {
    }

    public PIMContext(DbContextOptions<PIMContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<Chamado> Chamados { get; set; }

    public virtual DbSet<ChatMensagem> ChatMensagems { get; set; }

    public virtual DbSet<ChatSessao> ChatSessaos { get; set; }

    public virtual DbSet<Solucao> Solucaos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VChamadosCriticosAberto> VChamadosCriticosAbertos { get; set; }

    public virtual DbSet<VRelatorioKpi> VRelatorioKpis { get; set; }

    public virtual DbSet<VSumarioAtendente> VSumarioAtendentes { get; set; }

    public virtual DbSet<VSumarioCategoria> VSumarioCategorias { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__categori__CD54BC5ACBD1AA45");

            entity.ToTable("categoria");

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome");
        });

        modelBuilder.Entity<Chamado>(entity =>
        {
            entity.HasKey(e => e.IdChamado).HasName("PK__chamado__FB9E7C1E0B563A6D");

            entity.ToTable("chamado");

            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.DataAbertura)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("data_abertura");
            entity.Property(e => e.Descricao)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.FkAtendenteIdUsuario).HasColumnName("fk_atendente_id_usuario");
            entity.Property(e => e.FkCategoriaIdCategoria).HasColumnName("fk_categoria_id_categoria");
            entity.Property(e => e.FkClienteIdUsuario).HasColumnName("fk_cliente_id_usuario");
            entity.Property(e => e.Prioridade)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prioridade");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Aberto")
                .HasColumnName("status");

            entity.HasOne(d => d.FkAtendenteIdUsuarioNavigation).WithMany(p => p.ChamadoFkAtendenteIdUsuarioNavigations)
                .HasForeignKey(d => d.FkAtendenteIdUsuario)
                .HasConstraintName("FK_chamado_atendente");

            entity.HasOne(d => d.FkCategoriaIdCategoriaNavigation).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.FkCategoriaIdCategoria)
                .HasConstraintName("FK_chamado_categoria");

            entity.HasOne(d => d.FkClienteIdUsuarioNavigation).WithMany(p => p.ChamadoFkClienteIdUsuarioNavigations)
                .HasForeignKey(d => d.FkClienteIdUsuario)
                .HasConstraintName("FK_chamado_cliente");
        });

        modelBuilder.Entity<ChatMensagem>(entity =>
        {
            entity.HasKey(e => e.IdMensagem).HasName("PK__ChatMens__663A74B360359738");

            entity.ToTable("ChatMensagem");

            entity.Property(e => e.IdMensagem).HasColumnName("id_mensagem");
            entity.Property(e => e.DataEnvio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_envio");
            entity.Property(e => e.FkSessaoIdSessao).HasColumnName("fk_sessao_id_sessao");
            entity.Property(e => e.Remetente)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("remetente");
            entity.Property(e => e.Texto)
                .IsUnicode(false)
                .HasColumnName("texto");

            entity.HasOne(d => d.FkSessaoIdSessaoNavigation).WithMany(p => p.ChatMensagems)
                .HasForeignKey(d => d.FkSessaoIdSessao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChatMensagem_ChatSessao");
        });

        modelBuilder.Entity<ChatSessao>(entity =>
        {
            entity.HasKey(e => e.IdSessao).HasName("PK__ChatSess__D45775D438F6EBF8");

            entity.ToTable("ChatSessao");

            entity.Property(e => e.IdSessao).HasColumnName("id_sessao");
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_criacao");
            entity.Property(e => e.FkClienteIdUsuario).HasColumnName("fk_cliente_id_usuario");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("titulo");

            entity.HasOne(d => d.FkClienteIdUsuarioNavigation).WithMany(p => p.ChatSessaos)
                .HasForeignKey(d => d.FkClienteIdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChatSessao_Usuario");
        });

        modelBuilder.Entity<Solucao>(entity =>
        {
            entity.HasKey(e => e.IdSolucao).HasName("PK__solucao__B9157F5B40098BC3");

            entity.ToTable("solucao");

            entity.Property(e => e.IdSolucao).HasColumnName("id_solucao");
            entity.Property(e => e.DataResolucao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("data_resolucao");
            entity.Property(e => e.Descricao)
                .IsUnicode(false)
                .HasColumnName("descricao");
            entity.Property(e => e.FkChamadoIdChamado).HasColumnName("fk_chamado_id_chamado");

            entity.HasOne(d => d.FkChamadoIdChamadoNavigation).WithMany(p => p.Solucaos)
                .HasForeignKey(d => d.FkChamadoIdChamado)
                .HasConstraintName("FK_solucao_chamado");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__4E3E04AD99E72DB3");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Email, "UQ__Usuario__AB6E6164B1228CDB").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("senha");
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_usuario");

            entity.HasMany(d => d.FkCategoriaIdCategoria).WithMany(p => p.FkUsuarioIdUsuarios)
                .UsingEntity<Dictionary<string, object>>(
                    "AtendenteEspecialidade",
                    r => r.HasOne<Categorium>().WithMany()
                        .HasForeignKey("FkCategoriaIdCategoria")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_especialidade_categoria"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("FkUsuarioIdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_especialidade_usuario"),
                    j =>
                    {
                        j.HasKey("FkUsuarioIdUsuario", "FkCategoriaIdCategoria").HasName("PK__Atendent__EA5BF55A5A6C1B61");
                        j.ToTable("Atendente_Especialidade");
                        j.IndexerProperty<int>("FkUsuarioIdUsuario").HasColumnName("fk_usuario_id_usuario");
                        j.IndexerProperty<int>("FkCategoriaIdCategoria").HasColumnName("fk_categoria_id_categoria");
                    });
        });

        modelBuilder.Entity<VChamadosCriticosAberto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_chamados_criticos_abertos");

            entity.Property(e => e.DataAbertura).HasColumnName("data_abertura");
            entity.Property(e => e.DiasEmAberto).HasColumnName("dias_em_aberto");
            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.NomeAtendenteResponsavel)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome_atendente_responsavel");
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_categoria");
            entity.Property(e => e.NomeCliente)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome_cliente");
            entity.Property(e => e.Prioridade)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prioridade");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<VRelatorioKpi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_relatorio_kpis");

            entity.Property(e => e.DataAbertura).HasColumnName("data_abertura");
            entity.Property(e => e.DataResolucao).HasColumnName("data_resolucao");
            entity.Property(e => e.DiasParaResolver).HasColumnName("dias_para_resolver");
            entity.Property(e => e.IdAtendente).HasColumnName("id_atendente");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.IdChamado).HasColumnName("id_chamado");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdSolucao).HasColumnName("id_solucao");
            entity.Property(e => e.NomeAtendenteResponsavel)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome_atendente_responsavel");
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_categoria");
            entity.Property(e => e.NomeCliente)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome_cliente");
            entity.Property(e => e.Prioridade)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("prioridade");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");
        });

        modelBuilder.Entity<VSumarioAtendente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_sumario_atendentes");

            entity.Property(e => e.IdAtendente).HasColumnName("id_atendente");
            entity.Property(e => e.MediaDiasResolucao).HasColumnName("media_dias_resolucao");
            entity.Property(e => e.NomeAtendente)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nome_atendente");
            entity.Property(e => e.TotalAbertos).HasColumnName("total_abertos");
            entity.Property(e => e.TotalAtribuidos).HasColumnName("total_atribuidos");
            entity.Property(e => e.TotalFechados).HasColumnName("total_fechados");
        });

        modelBuilder.Entity<VSumarioCategoria>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_sumario_categorias");

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.MediaDiasResolucao).HasColumnName("media_dias_resolucao");
            entity.Property(e => e.NomeCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome_categoria");
            entity.Property(e => e.TotalAbertos).HasColumnName("total_abertos");
            entity.Property(e => e.TotalChamados).HasColumnName("total_chamados");
            entity.Property(e => e.TotalFechados).HasColumnName("total_fechados");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
