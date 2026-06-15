using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbPergunta")]
[Index("IdProfissional", Name = "IX_tbPergunta_IdProfissional")]
public partial class TbPerguntum
{
    [Key]
    public int IdPergunta { get; set; }

    public int IdProfissional { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    public bool Ativo { get; set; }

    [ForeignKey("IdProfissional")]
    [InverseProperty("TbPergunta")]
    public virtual TbProfissional IdProfissionalNavigation { get; set; } = null!;

    [InverseProperty("IdPerguntaNavigation")]
    public virtual ICollection<TbRastreamentoRespostum> TbRastreamentoResposta { get; set; } = new List<TbRastreamentoRespostum>();
}
