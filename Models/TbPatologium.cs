using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbPatologia")]
public partial class TbPatologium
{
    [Key]
    public int IdPatologia { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(5000)]
    [Unicode(false)]
    public string? InformacaoComplementar { get; set; }

    [InverseProperty("IdPatologiaNavigation")]
    public virtual ICollection<TbGrupoPatologicoXPatologium> TbGrupoPatologicoXPatologia { get; set; } = new List<TbGrupoPatologicoXPatologium>();

    [InverseProperty("IdPatologiaNavigation")]
    public virtual ICollection<TbHistoriaPatologica> TbHistoriaPatologicas { get; set; } = new List<TbHistoriaPatologica>();

    [InverseProperty("IdPatologiaNavigation")]
    public virtual ICollection<TbHistoricoDoencaAtual> TbHistoricoDoencaAtuals { get; set; } = new List<TbHistoricoDoencaAtual>();
}
