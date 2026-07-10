using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using System.Threading.Tasks;

namespace SwValidade.Services
{
    public class CreatingDB
    {
        public static SQLiteAsyncConnection sqliteconnection;

        public void Database()
        {
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(Services.DA_Database.DbFileName, CreationCollisionOption.OpenIfExists);
            //ABRE O BD
            sqliteconnection = new SQLiteAsyncConnection(arquivo.Path);

            // CRIA AS TABELAS NO BD SE NÃO EXISTIREM
            // TABELAS DE USUARIOS
            Android_Metadata().Wait();
            Create_T_INVENTARIO().Wait();
            Create_OPCOES().Wait();
            Create_USUARIO().Wait();
        }

        private Task<int> Android_Metadata()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists android_metadata (locale TEXT);");
        }

        private Task<int> Create_T_INVENTARIO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_INVENTARIO ( " +
                                                    "IV_COD INTEGER PRIMARY KEY AUTOINCREMENT," +
                                                    "IV_DAT_INVENTARIO datetime NOT NULL," +
                                                    "IV_QTD_ESTOQUE int," +
                                                    "IV_COD_BARRA varchar(50)," +
                                                    "IV_COD_INTERNO varchar(50)" +
                                                    ");"
                                                 );
        }

        private Task<int> Create_OPCOES()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists OPCOES ( " +
                                                    "id INTEGER PRIMARY KEY NOT NULL," +
                                                    "server VARCHAR(30)," +
                                                    "ip VARCHAR(30)," +
                                                    "ip_ativo VARCHAR(30)," +
                                                    "loja_controle VARCHAR(30)," +
                                                    "Pinicio VARCHAR(30)," +
                                                    "Pintervalo VARCHAR(30)" +
                                                    ");"
                                                 );
        }
        private Task<int> Create_USUARIO()
        {
            return sqliteconnection.ExecuteAsync("CREATE TABLE if not exists T_LOGIN ( " +
                                                    "id INTEGER PRIMARY KEY NOT NULL," +
                                                    "uS_NOME VARCHAR(30)," +
                                                    "uS_SENHA VARCHAR(30)" +                                                    
                                                    ");"
                                                 );
        }
    }
}
