using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gerenciamento_de_petshop.entidades
{
    using System.Collections.Generic;
    using System.Drawing;

    public class Cliente : Pessoa
    {
        public string Telefone { get; set; }

        public string Email { get; set; }

        public List<Pet> Pets { get; set; }
    }
    
    }

