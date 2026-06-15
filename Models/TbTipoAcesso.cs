using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbTipoAcesso")]
public partial class TbTipoAcesso
{
    [Key]
    public int IdTipoAcesso { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    public bool FlagAtivo { get; set; }

    [InverseProperty("IdTipoAcessoNavigation")]
    public virtual ICollection<TbProfissional> TbProfissionals { get; set; } = new List<TbProfissional>();
}
