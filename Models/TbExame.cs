using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbExame")]
public partial class TbExame
{
    [Key]
    public int IdExame { get; set; }

    public int Grupo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string? Descricao { get; set; }

    [InverseProperty("IdExameNavigation")]
    public virtual ICollection<TbExameXPaciente> TbExameXPacientes { get; set; } = new List<TbExameXPaciente>();
}
