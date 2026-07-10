using SQLite;
using System;

namespace SwValidade
{
    public class T_PRODUTO_CONSULTA
    {
        [PrimaryKey, AutoIncrement]
        public string PR_COD { get; set; }
        public string UN_COD { get; set; }
        public string PR_DESCRIÇÃO { get; set; }
        public string PR_DAT_ALTER { get; set; }
        public Decimal? VD_VLR_UNIT { get; set; }
        public Decimal? VD_QTD_EST { get; set; }
        public Decimal? PR_DESC_MAX { get; set; }
        public Decimal? VLR_AVISTA_TAB1 { get; set; }
        public string PR_COD_FOR { get; set; }
        public string PR_MOD_FOR { get; set; }
        public string PM_DAT_INICIO { get; set; }
        public string PM_DAT_FIM { get; set; }
        public Decimal? IM_VLR_UNIT { get; set; }
        public string DATA_ESTOQUE { get; set; }
        public string VD_COD_BAR { get; set; }
        public Decimal? vD_QTD_EMB { get; set; }
        public string vD_VENDIDO { get; set; }
        public string datA_ULT_ALT_LOG_PREÇO { get; set; }
        public string pR_DAT_VALIDADE { get; set; }
        public string preçO_DUPLO { get; set; }

    }
}