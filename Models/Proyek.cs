using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResponsiJunpro.Models
{
    public class Proyek
    {
        public string id_proyek { get; set; }
        public string nama_proyek { get; set; }
        public string client { get; set; }
        public decimal budget { get; set; }
    }
}
