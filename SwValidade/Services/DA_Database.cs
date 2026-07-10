using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SwValidade.Services
{
    public class DA_Database
    {
        //DEFINA UMA CONEXAO E O  NOME DO BANCO DE DADOS
        public static SQLiteAsyncConnection sqliteconnection;
        public static SQLiteConnection sqliteconnection_No_Async;
        public static string DbFileName = "BSIG2_INVENTARIO.db3";

        public DA_Database(string dbPath)
        {
            //CRIA UMA PASTA BASE LOCAL PARA O DISPOSITIVO
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(DbFileName, CreationCollisionOption.OpenIfExists);
            //ABRE O BD
            sqliteconnection = new SQLiteAsyncConnection(arquivo.Path);
            sqliteconnection_No_Async = new SQLiteConnection(arquivo.Path); // NÃO ASSINCRONO
        }

        public void Close() { sqliteconnection.CloseAsync(); }

        public async Task<bool> Insert_Opcoes(string server,string ip, string ip_ativo, string Pinicio, string Pintervalo, string loja)
        {
            await sqliteconnection.QueryAsync<Models_DB.Opcoes>("INSERT OR IGNORE INTO OPCOES (id, server,ip,ip_ativo,loja_controle,Pinicio,Pintervalo) VALUES(1, '" + server + "','" + ip + "','" + ip_ativo + "','" + loja + "','"  + Pinicio + "','" + Pintervalo + "')");
            return true;
        }

        public bool Update_Opcoes(Models_DB.Opcoes opc)
        {
            try
            {
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET server = '" + opc.server + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET ip_ativo = '" + opc.ip_ativo + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET ip = '" + opc.ip + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET loja_controle = '" + opc.loja_controle + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET Pinicio = '" + opc.Pinicio + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.Opcoes>("UPDATE OPCOES SET Pintervalo = '" + opc.Pintervalo + "' WHERE id = '" + opc.id.ToString() + "'");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> ALTERTABLE_T_Opcoes()
        {
            try
            {
                await sqliteconnection.ExecuteAsync("alter table OPCOES add loja_controle varchar(30)");

                return true;
            }
            catch (Exception) { return false; }
        }
        public Models_DB.Opcoes Get_OPCOES(int id)
        {

            try
            {
                return sqliteconnection_No_Async.Table<Models_DB.Opcoes>().Where(i => i.id == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return null;
            }

        }
        public string GetServer(int id)
        {
            try
            {
                var opcoes = sqliteconnection_No_Async.Table<Models_DB.Opcoes>().Where(i => i.id == id).FirstOrDefault();
                if (opcoes != null)
                {
                    return opcoes.server; // Retorna o campo server
                }
                else
                {
                    return null; // Retorna null se não encontrar o registro
                }
            }
            catch (Exception ex)
            {
                // Trate a exceção conforme necessário
                Console.WriteLine($"Erro ao buscar o servidor: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> Insert_Opcoes_USUARIO(string usuario, string senha)
        {
            await sqliteconnection.QueryAsync<Models_DB.T_LOGIN>("INSERT OR IGNORE INTO T_LOGIN (id,uS_NOME,uS_SENHA) VALUES(1, '" + usuario + "','" + senha  + "')");
            return true;
        }

        public bool Update_Opcoes_USUARIO(Models_DB.T_LOGIN opc)
        {
            try
            {
                sqliteconnection_No_Async.Query<Models_DB.T_LOGIN>("UPDATE T_LOGIN SET uS_NOME = '" + opc.uS_NOME + "' WHERE id = '" + opc.id.ToString() + "'");
                sqliteconnection_No_Async.Query<Models_DB.T_LOGIN>("UPDATE T_LOGIN SET uS_SENHA = '" + opc.uS_SENHA + "' WHERE id = '" + opc.id.ToString() + "'");
               
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        public Models_DB.T_LOGIN Get_OPCOES_USUARIO(int id)
        {

            try
            {
                return sqliteconnection_No_Async.Table<Models_DB.T_LOGIN>().Where(i => i.id == id).FirstOrDefault();
            }
            catch (Exception)
            {
                return null;
            }

        }
    }
}
