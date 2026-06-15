using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbGruposReceitasDespesas")]
public partial class TbGruposReceitasDespesa
{
    [Key]
    public int IdReceitaDespesa { get; set; }

    public int Tipo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [InverseProperty("IdReceitaDespesaNavigation")]
    public virtual ICollection<TbLancarReceitasDespesa> TbLancarReceitasDespesas { get; set; } = new List<TbLancarReceitasDespesa>();
}
