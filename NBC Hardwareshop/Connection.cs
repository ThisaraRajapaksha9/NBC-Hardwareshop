using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NBC_Hardwareshop
{
    internal class Connection
    {
        internal DataSet Dset = new DataSet();
        internal SqlDataAdapter sqlda = new SqlDataAdapter();
        internal SqlCommand cmd = new SqlCommand();
        internal SqlConnection conn = new SqlConnection();

        private string sqlDs = "Data Source=TMICKY\\SQLEXPRESS01;Initial Catalog=NBCHardwareDataBase;Integrated Security=True";

        public string getDs()
        {
            return sqlDs;
        }
    }
}
