using SQLite;
using System;

namespace SwValidade
{
    public class T_PRODUTO_ATUALIZAR
    {
        [PrimaryKey, AutoIncrement]
        public string PR_COD { get; set; }
        public string VD_COD_BAR { get; set; }
        public string UN_COD { get; set; }
        public string PR_DESCRIÇÃO { get; set; }       
        public Decimal? VD_QTD_EST { get; set; }       
        public string PR_COD_FOR { get; set; }       
        public string PR_DAT_VALIDADE { get; set; }
        public string FOTO { get; set; }

    }
}