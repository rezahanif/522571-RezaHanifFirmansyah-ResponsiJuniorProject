using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResponsiJunpro.Models
{
    public class Developer
    {
        public int Id_dev { get; set; }
        public string nama_dev { get; set; }
        public string status_kontrak { get; set; }
        public int fitur_selesai { get; set; }
        public int jumlah_bug { get; set; } 
    }
}
