using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace minimal.Model
{
    public class Usuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set;} = default!;

        public string Nome {get; set;} = default!;

        public int Idade { get; set; } = default!;

        [Required]
        [StringLength(250)]
        public string Email { get; set; } = default!;

        [StringLength(10)]
        public string Senha { get; set; } = default!;
    }
}
