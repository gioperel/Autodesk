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
                get//Conexion local
                {

                    return @"Data Source=CNTCR-GPEREZ\SQLEXPRESS;Initial Catalog=Autodesk;User ID=sa;Password=G10p3r3l;";
                }
                //get //conexion Server
                //{

                //    return @"Data Source=WIN-6N5SV5KQ95O;Initial Catalog=Autodesk;User ID=sa;Password=Conti2025$;";
                //}

            }
        }
    }

}
