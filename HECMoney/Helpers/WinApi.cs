using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HECMoney.Helpers
{
    public class WinApi
    {
            [DllImport("user32.dll")]
            public static extern bool GetCaretPos(out System.Drawing.Point lpPoint);
       
    }
}
