using SwValidade.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MainShell : Shell
    {
        Models_DB.Opcoes opc = new Models_DB.Opcoes();
        Models_DB.T_LOGIN lgn = new Models_DB.T_LOGIN();
        public string usuario { get; set; }
        public string img_Empresa { get; set; }
        static Models_API.SERVER svr = new Models_API.SERVER();
        public MainShell()
        {
            InitializeComponent();
            //lbl_version.Text = App.versao;
            
            Device.BeginInvokeOnMainThread(async () =>
            {
               await App.Database.ALTERTABLE_T_Opcoes();
                string ddns = App.modo_server;
                
                await App.Database.Insert_Opcoes(ddns," ","N","7","15","semloja");
                
            });
            opc = App.Database.Get_OPCOES(1);
            lgn = App.Database.Get_OPCOES_USUARIO(1);
            Device.BeginInvokeOnMainThread(async () =>
            {
                await App.Database.Insert_Opcoes_USUARIO(" ", " ");
                opc = App.Database.Get_OPCOES(1);
                App.modo_server = opc.server;
                lgn = App.Database.Get_OPCOES_USUARIO(1);               
                usuario = lgn.uS_NOME;
                App.checa_Imagem_Empresa(opc);
                img_Empresa = App.img_Empresa;
                BindingContext = this;
                
                try
                {
                    if (opc.ip == " ")
                    {
                        await DisplayAlert("SwConsulta", "Insira o IP do servidor", "OK");
                        await Navigation.PushAsync(new Views.Opcoes());
                    }
                    else
                    {
                        if (lgn.uS_NOME == " ")
                        {
                            await Navigation.PushModalAsync(new Login());
                        }
                        else { }
                    }
                }
                catch (Exception) { }
                
                
            });
        }
        protected override bool OnBackButtonPressed()
        {
            //if (Shell.Current.CurrentItem == AttProduto)
            //{
            //    Device.BeginInvokeOnMainThread(async () =>
            //    {
            //        await Navigation.PopAsync();
            //    });
            //}
            //else
            //{
                if (Shell.Current.FlyoutIsPresented == false)
                {
                    Shell.Current.FlyoutIsPresented = true;
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        var result = await this.DisplayAlert("SwConsulta", "Deseja fechar o aplicativo?", "SIM", "NÃO");
                        if (result)
                        {
                            App.Database.Close();
                            var process = System.Diagnostics.Process.GetCurrentProcess();
                            process.Kill();
                        }
                    });
                }
            //}
            return true;
        }

        
    }
}