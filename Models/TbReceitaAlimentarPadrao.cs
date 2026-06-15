using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbReceitaAlimentarPadrao")]
[Index("IdProfissional", Name = "IX_tbReceitaAlimentarPadrao_IdProfissional")]
public partial class TbReceitaAlimentarPadrao
{
    [Key]
    public int IdReceitaAlimentarPadrao { get; set; }

    public int? IdProfissional { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(5000)]
    [Unicode(false)]
    public string? InformacaoComplementar { get; set; }

    [ForeignKey("IdProfissional")]
    [InverseProperty("TbReceitaAlimentarPadraos")]
    public virtual TbProfissional? IdProfissionalNavigation { get; set; }

    [InverseProperty("IdReceitaAlimentarPadraoNavigation")]
    public virtual ICollection<TbReceitaAlimentarPadraoXAlimento> TbReceitaAlimentarPadraoXAlimentos { get; set; } = new List<TbReceitaAlimentarPadraoXAlimento>();
}
