using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    using System.Configuration;

    namespace Data
    {
        public static class Conexion
        {
            public static string cn
            {
                get
                {
             
                return @"Data Source=CNT-JOBANDO\SQLEXPRESS;Initial Catalog=Autodesk;User ID=sa;Password=G10p3r3l;";
                }
            }
        }
    }

}
