using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbProfissional")]
[Index("IdCidade", Name = "IX_tbProfissional_IdCidade")]
[Index("IdContrato", Name = "IX_tbProfissional_IdContrato")]
[Index("IdTipoAcesso", Name = "IX_tbProfissional_IdTipoAcesso")]
public partial class TbProfissional
{
    [Key]
    public int IdProfissional { get; set; }

    public int? IdTipoProfissional { get; set; }

    public int IdContrato { get; set; }

    public int? IdTipoAcesso { get; set; }

    public int IdCidade { get; set; }

    [StringLength(128)]
    public string IdUser { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [Column("CPF")]
    [StringLength(15)]
    [Unicode(false)]
    public string Cpf { get; set; } = null!;

    [Column("CRM_CRN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? CrmCrn { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Especialidade { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Logradouro { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Numero { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Bairro { get; set; } = null!;

    [Column("CEP")]
    [StringLength(10)]
    [Unicode(false)]
    public string Cep { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Cidade { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [Column("DDD1")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Ddd1 { get; set; }

    [Column("DDD2")]
    [StringLength(2)]
    [Unicode(false)]
    public string? Ddd2 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Telefone1 { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? Telefone2 { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Salario { get; set; }

    [ForeignKey("IdCidade")]
    [InverseProperty("TbProfissionals")]
    public virtual TbCidade IdCidadeNavigation { get; set; } = null!;

    [ForeignKey("IdContrato")]
    [InverseProperty("TbProfissionals")]
    public virtual TbContrato IdContratoNavigation { get; set; } = null!;

    [ForeignKey("IdTipoAcesso")]
    [InverseProperty("TbProfissionals")]
    public virtual TbTipoAcesso? IdTipoAcessoNavigation { get; set; }

    [InverseProperty("IdProfissionalNavigation")]
    public virtual ICollection<TbHoraPacienteProfissional> TbHoraPacienteProfissionals { get; set; } = new List<TbHoraPacienteProfissional>();

    [InverseProperty("IdProfissionalNavigation")]
    public virtual ICollection<TbMedicoPaciente> TbMedicoPacientes { get; set; } = new List<TbMedicoPaciente>();

    [InverseProperty("IdProfissionalNavigation")]
    public virtual ICollection<TbPerguntum> TbPergunta { get; set; } = new List<TbPerguntum>();

    [InverseProperty("IdProfissionalNavigation")]
    public virtual ICollection<TbReceitaAlimentarPadrao> TbReceitaAlimentarPadraos { get; set; } = new List<TbReceitaAlimentarPadrao>();

    [InverseProperty("IdProfissionalNavigation")]
    public virtual ICollection<TbReceitaMedicaPadrao> TbReceitaMedicaPadraos { get; set; } = new List<TbReceitaMedicaPadrao>();
}
