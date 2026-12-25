using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.Helpers
{
    public class ResourceHelper
    {


        public static Image GetResourceImage(string name)
        {
            //var r = Assembly.GetExecutingAssembly().GetManifestResourceNames();

            Stream imgStream = Assembly.GetExecutingAssembly().GetManifestResourceStream( $"HECMoney.Resources.{name}");
            if (imgStream != null)
                return new Bitmap(imgStream);
            else
                throw new FileNotFoundException("Imgage {name} not found in resources");
        }
    }
}
