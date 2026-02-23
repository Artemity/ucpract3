using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract3.DB
{
    public partial class Product
    {
        public string PhotoFull
        {
            get
            {
                if (this.ProductPhoto == null)
                {
                    return null;
                }
                else
                {
                    string namePhoto = Directory.GetCurrentDirectory() + "\\image\\" + ProductPhoto;
                    return namePhoto;
                }
            }
        }
    }
}
