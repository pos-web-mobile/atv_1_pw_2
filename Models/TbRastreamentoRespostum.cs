using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbRastreamentoResposta")]
[Index("IdPergunta", Name = "IX_tbRastreamentoResposta_IdPergunta")]
public partial class TbRastreamentoRespostum
{
    [Key]
    public int IdRastreamentoResposta { get; set; }

    public int IdPergunta { get; set; }

    public int VlrRespota { get; set; }

    public int IdParteCorpo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string Obs { get; set; } = null!;

    [ForeignKey("IdPergunta")]
    [InverseProperty("TbRastreamentoResposta")]
    public virtual TbPerguntum IdPerguntaNavigation { get; set; } = null!;

    [InverseProperty("IdRastreamentoRespostaNavigation")]
    public virtual ICollection<TbRastreamentoMetabolico> TbRastreamentoMetabolicos { get; set; } = new List<TbRastreamentoMetabolico>();
}
