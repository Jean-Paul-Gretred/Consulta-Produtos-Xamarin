using SwValidade.Views;
using System;
using System.IO;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace SwValidade
{
    public partial class App : Application
    {

        //TODO: Replace with *.azurewebsites.net url after deploying backend to Azure
        //To debug on Android emulators run the web backend against .NET Core not IIS
        //If using other emulators besides stock Google images you may need to adjust the IP address
        public static string AzureBackendUrl =
            DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5000" : "http://localhost:5000";
        public static bool UseMockDataStore = true;
        public  static Models_DB.Opcoes opc = new Models_DB.Opcoes();
        public App()
        {
            Application.Current.UserAppTheme = OSAppTheme.Light;
            InitializeComponent();
            createDB.Database();
            opc = App.Database.Get_OPCOES(1);
            
            //try
            //{
            //    Database.Insert_Opcoes("");
            //}
            //catch (Exception)
            //{

            //}

            MainPage = new MainShell();
        }
        Services.CreatingDB createDB = new Services.CreatingDB();
        static Services.DA_Database database;

        public static void checa_Imagem_Empresa(Models_DB.Opcoes opc)
        {
            if (opc.server == "186.235.193.201" || opc.server == "192.168.15.110")
            {
                App.Img_Empresa = "JPK.png";
            }
            else if (opc.server == "swsoftware.ddns.net" || opc.server == "192.168.3.2")
            {
                App.Img_Empresa = "LogoNova.png";
            }
            else if (opc.server == "flashx23.ddns.net" || opc.server == "192.168.0.3")
            {
                App.Img_Empresa = "LogoFlash.jpg";
            }
            else if (opc.server == "foco.ddns.net" || opc.server == "192.168.0.200" || opc.server == "192.168.1.74")
            {
                App.Img_Empresa = "logoFoco.png";
            }
            else if (opc.server == "ER.ddns.net" || opc.server == "192.168.100.59")
            {
                App.Img_Empresa = "logoERD.png";
            }
            else if (opc.server == "Montmor.ddns.net" || opc.server == "192.168.0.31")
            {
                App.Img_Empresa = "logoMontmor.jpeg";
            }
            else if (modo_server == "popular.ddns.net" || modo_server == "192.168.0.6")
            {
                App.Img_Empresa = "logoPopular.png";
            }
            else if (opc.server == "impactox2023.ddns.net" || opc.server == "192.168.0.2")
            {
                App.Img_Empresa = "LogoImpacto.png";
            }
            else
            {
                App.Img_Empresa = "sem_foto.png";
            }

        }

        public static string Modo_server
        {
            get { return modo_server; }
            set { modo_server = value; }
        }
        public static string Versao
        {
            get { return versao; }
            set { versao = value; }
        }
        public static string PeriodoInicio
        {
            get { return periodoInicio; }
            set { periodoInicio = value; }
        }
        public static string PeriodoIntervalo
        {
            get { return periodoIntervalo; }
            set { periodoIntervalo = value; }
        }
        public static string Img_Empresa
        {
            get { return img_Empresa; }
            set { img_Empresa = value; }
        }
        public static string periodoInicio = "0";
        public static string periodoIntervalo = "0";
        public static string versao = "v3.1213";
        public static string img_Empresa = "sem_foto.png";
        public static Services.DA_Database Database
        {
            get
            {
                if (database == null)
                {
                    database = new Services.DA_Database(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), Services.DA_Database.DbFileName));
                }
                return database;
            }
        }
        // WEB API URIs
        // swsoftware.ddns.net - 192.168.15.3 - serversw
        //EXEMPLO: static string modo_server = "swsoftwarex19.ddns.net"; // ALTERNAR PARA MODO DDNS, IP ou NOME

        // ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        // SW ***********************
        //public static string modo_server = "192.168.15.3"; // ALTERNAR PARA MODO IP
        //public static string modo_server = "swsoftwarex19.ddns.net"; // ALTERNAR PARA MODO DDNS

        public static string modo_server = App.Database.GetServer(1); // MODO IP QUEIROGA

        public static string porta = Porta();

        public static string Porta()
        {
            if (modo_server == "186.235.193.201" || modo_server == "192.168.15.110")
            {
                return "8081";
            }
            else if (modo_server == "swsoftware.ddns.net" || modo_server == "192.168.3.2")
            {
                return "8085";
            }
            else if (modo_server == "popular.ddns.net" || modo_server == "192.168.0.6")
            {
                return "8084";
            }
            else if (modo_server == "impactox2023.ddns.net" || modo_server == "192.168.0.2")
            {
                return "8083";
            }
            else if (modo_server == "flashx23.ddns.net" || modo_server == "192.168.0.3")
            {
                return "8083";
            }
            else if (modo_server == "foco.ddns.net" || modo_server == "192.168.0.200" || modo_server == "192.168.1.74")
            {
                return "8081";
            }
            else if (modo_server == "ER.ddns.net" || modo_server == "192.168.100.59")
            {
                return "8082";
            }
            else if (modo_server == "Montmor.ddns.net" || modo_server == "192.168.0.31")
            {
                if (opc.loja_controle == "Araujo")
                {
                    return "8082";
                }
                else
                {
                    return "8083";
                }
            }
            else
            {
                return "8081";
            }
        }
        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }

    }

}
