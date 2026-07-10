using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using PCLExt.FileStorage;
using PCLExt.FileStorage.Folders;
using SQLite;
using SwValidade.Droid;
using SwValidade.Services;
using Xamarin.Forms;

[assembly: Dependency(typeof(SQLite_Android))]
namespace SwValidade.Droid
{
     class SQLite_Android : ISQLite
    {
        public SQLiteConnection GetConnection()
        {
            string fileName = "MySampleDatabase.db3";
            var pasta = new LocalRootFolder();
            //cria o arquivo
            var arquivo = pasta.CreateFile(fileName, CreationCollisionOption.OpenIfExists);
            SQLiteConnection con = new SQLiteConnection(arquivo.Path);

            
            return con;
        }
        
    }
}