using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace senpro
{
    public class AbstractRepository 
    {
        protected string cs = "Host = localhost; Port = 5432; Database = praktikum; Username = postgres; Password = zahira";
        public abstract void LoadData(DataTable dt);
        public abstract void InsertData(developer dev);
        public abstract void UpdateData(developer dev);
        public abstract void DeleteData(developer dev);
    }
}
