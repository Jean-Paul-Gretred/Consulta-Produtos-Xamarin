using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace SwValidade.Models_DB
{ 
    public class T_LOGIN
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public string uS_NOME { get; set; }
        public string uS_SENHA { get; set; }

    }
}
