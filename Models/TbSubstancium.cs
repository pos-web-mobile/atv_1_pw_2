using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbSubstancia")]
public partial class TbSubstancium
{
    [Key]
    public int IdSubstancia { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(5000)]
    [Unicode(false)]
    public string? InformacaoComplementar { get; set; }
}
