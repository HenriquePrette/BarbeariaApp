using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace BarbeariaApp.Models
{
    public class Agendamento
    {
        public int Id { get; set; } // chave primaria
        public string NomeCliente { get; set; }
        public string Servico {  get; set; }
        public DateTime DataHora { get; set; }
    }
}
