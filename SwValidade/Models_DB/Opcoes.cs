using SQLite;

namespace SwValidade.Models_DB
{
    public class Opcoes
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }
        public string server { get; set; }
        public string ip { get; set; }
        public string ip_ativo { get; set; }
        public string Pinicio { get; set; }
        public string Pintervalo { get; set; }
        public string loja_controle { get; set; }
    }
}