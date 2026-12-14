using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfraStructure.ViewModels
{
    public class HomeSearchVm
    {
        public string location { get; set; }
        public int typeId { get; set; }
        public int choiseId { get; set; }
        public decimal? minPrice { get; set; }
        public decimal? maxPrice { get; set; }

    }
}
