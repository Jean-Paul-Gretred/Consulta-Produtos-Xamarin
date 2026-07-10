
using SQLite;
using System;

namespace SwValidade
{
    public class T_PRODUTO_ETIQUETA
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
        public string VD_COD_BAR { get; set; }
        public string pR_SAI_TAB_EXT { get; set; }
        public string vD_ETIQUETA { get; set; }
        public string gP_COD { get; set; }
        public string emB_MASTER { get; set; }

    }
}