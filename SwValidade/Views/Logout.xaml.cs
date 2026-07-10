using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using ZXing.Net.Mobile.Forms;
using System.Globalization;
using System.Linq;
using System;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms.Xaml;

namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Logout : ContentPage
    {
        
        public Logout()
        {
            Logoutf();
            InitializeComponent();
            
        }

        private async void Logoutf()
        {
            Models_DB.T_LOGIN lgn = App.Database.Get_OPCOES_USUARIO(1);
            String nome = " ";
            String senha = " ";
            lgn.uS_NOME = nome;
            lgn.uS_SENHA = senha;
            try
            {
                bool result = App.Database.Update_Opcoes_USUARIO(lgn);
                if (result)
                {
                    await Navigation.PushModalAsync(new Login());
                }
                else
                {
                    await DisplayAlert("Login", "Erro ao acessar Banco de dados", "OK");
                }
                 
            }
            catch (Exception b)
            {
            }
        }
    }
    
}