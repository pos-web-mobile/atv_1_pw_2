using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Models;

[Table("tbPlano")]
public partial class TbPlano
{
    [Key]
    public int IdPlano { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    public int Validade { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Valor { get; set; }

    [InverseProperty("IdPlanoNavigation")]
    public virtual ICollection<TbContrato> TbContratos { get; set; } = new List<TbContrato>();
}
