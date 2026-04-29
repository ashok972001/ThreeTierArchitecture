using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class BLLclass
    {
        public int InsertData(string username, string password)
        {
            int i = 0;
            DALclass objd = new DALclass();
           objd.InsertData(username, password);
            return i;
        }
    }
}
