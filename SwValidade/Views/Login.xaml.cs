using SwValidade.Models_DB;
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
    public partial class Login : ContentPage
    {
        static T_LOGIN Loglist = new T_LOGIN();

        static T_LOGIN listinha = new T_LOGIN();
        Models_DB.Opcoes opc = new Models_DB.Opcoes();
        public Login()
        {
            InitializeComponent();
            img_login.Source = App.Img_Empresa;
            opc = App.Database.Get_OPCOES(1);
        }

        

        private void Logar(object sender, EventArgs e)
        {

            string URL = "http://" + opc.server + ":"+App.Porta()+"/api/Consulta/Usuario/" + NomedeID.Text;

            

            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Loglist = await API.API_Produto.GetLogin(URL);
                    Loglist.id = 1;
                    if (Loglist != null)
                    {
                        if (Loglist.uS_SENHA == Ent_Senha.Text)
                        {
                            bool result =App.Database.Update_Opcoes_USUARIO(Loglist);
                            if (result)
                            {
                                App.Current.MainPage = new MainShell();
                                

                            }
                            else
                            {
                                await DisplayAlert("Login", "Erro ao acessar Banco de dados", "OK");
                            }
                        }
                        else
                        {
                            await DisplayAlert("Login", "Senha incorreta", "OK");
                        }
                    }
                    else
                    {
                        await DisplayAlert("Login", "Usuario incorreto", "OK");
                    }
                    
                }
                catch (Exception)
                {

                    await DisplayAlert("Login", "ERRO", "OK");

                }
                
            });
        }
        bool trocarVisibilidade = true;

        private void MudarVisibilidade(object sender, EventArgs e)
        {
            if (trocarVisibilidade)
            {
                trocarVisibilidade = false;
                imagemVisibilidade.Source = "visible.jpg";
                Ent_Senha.IsPassword = trocarVisibilidade;
            }
            else
            {
                trocarVisibilidade = true;
                imagemVisibilidade.Source = "invisible.jpg";
                Ent_Senha.IsPassword = trocarVisibilidade;
            }
        }
    }
}