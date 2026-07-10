using System;
using System.Collections.Generic;
using System.Text;

namespace SwValidade.Models
{
    public class PROD_DAT_VALIDADE
    {
       
        public string PR_COD { get; set; }
        public string descrição { get; set; }
        public string PR_DESCRIÇÃO { get; set; }
        public string VD_DESCRIÇÃO { get; set; }
        public Decimal? VD_QTD_EST { get; set; }
        public string PR_DAT_VALIDADE { get; set; }
    }
}
