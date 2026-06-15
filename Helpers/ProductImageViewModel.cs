using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace PetPlace.Helpers
{
    public class ProductImageViewModel
    {
        public int Id { get; set; }
        public BitmapImage Source { get; set; }
        public bool IsMain { get; set; }
    }
}
