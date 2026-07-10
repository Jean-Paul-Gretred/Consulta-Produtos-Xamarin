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
    public partial class Opcoes : ContentPage
    {
        public SwValidade.Models_DB.Opcoes opc = new SwValidade.Models_DB.Opcoes();
        Models_DB.T_LOGIN lgn = new Models_DB.T_LOGIN();
        public Opcoes()
        {
            
            InitializeComponent();

            opc = App.Database.Get_OPCOES(1);
            entr_Pinicio.Placeholder = opc.Pinicio;
            entr_Pintervalo.Placeholder = opc.Pintervalo;
            lgn = App.Database.Get_OPCOES_USUARIO(1);
            Device.BeginInvokeOnMainThread(async () =>
            {
                opc = App.Database.Get_OPCOES(1);

                if (opc.ip_ativo == "Y")
                {
                    btn_ip_ativo.IsToggled = true;
                    btn_salvar.IsEnabled = true;
                    entr_nomeserver.IsEnabled = true;
                }
                else
                {
                    btn_ip_ativo.IsToggled = false;
                    btn_salvar.IsEnabled = false;
                    entr_nomeserver.IsEnabled = false;
                }

                // VERIFICA LOJAS MONTMOR
                if (opc.ip == "192.168.3.2" || opc.ip == "192.168.0.31")
                {
                pkLoja.IsVisible = true;

                if (opc.loja_controle == "semloja")
                {
                        pkLoja.Focus();

                }
                else
                {
                    if (opc.loja_controle == "Montmor")
                    {
                        pkLoja.SelectedIndex = 0;
                    }
                    else
                    {
                        pkLoja.SelectedIndex = 1;
                    }
                }
            }
            else { }

            });
        }
        private void Info_IP(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await DisplayAlert("Sw", "IP Interno\n\nUtilize o botão seletor para ativar ou desativar o IP interno.\n\nEssa opção serve para utilizar o aplicativo dentro da empresa, usando o Wi-Fi, na mesma rede local em que o Servidor da empresa está conectado, você precisa solicidar essa informação a alguém que conhece a rede da empresa. \n\nObs: Isso é necessário porque o aplicativo funciona com uma tecnologia chamada DDNS, com ela só é possivel estabelecer conexão externa ou 3G e 4G", "Ok");
            });
        }
        
        private async void SalvarIP(object sender, EventArgs e)
        {
            if (entr_nomeserver.Text == null)
            {
                await DisplayAlert("SwConsulta", "Insira o ip do servidor!", "Ok");
            }
            else
            {
                
                opc.ip = entr_nomeserver.Text;
                opc.server=entr_nomeserver.Text;
                App.Modo_server = entr_nomeserver.Text;
                App.Database.Update_Opcoes(opc);
                App.checa_Imagem_Empresa(opc);
                App.Database.Update_Opcoes(opc);
                await DisplayAlert("Sw", "O endereço " + entr_nomeserver.Text + " foi salvo!", "Ok");
                if (opc.ip == "192.168.3.2" || opc.ip == "192.168.0.31")
                {
                    pkLoja.IsVisible = true;

                    if (opc.loja_controle == "semloja")
                    {
                        pkLoja.Focus();

                    }
                    else
                    {
                        if (opc.loja_controle == "Montmor")
                        {
                            pkLoja.SelectedIndex = 0;
                        }
                        else
                        {
                            pkLoja.SelectedIndex = 1;
                        }
                        if (lgn.uS_NOME == " ")
                        {
                            await Navigation.PushModalAsync(new Login());

                        }
                    }
                }
                else
                {
                    if (lgn.uS_NOME == " ")
                    {
                        await Navigation.PushModalAsync(new Login());

                    }
                }
                
            }

        }
        protected override void OnAppearing()
        {
            opc = App.Database.Get_OPCOES(1);
            entr_Pinicio.Text = null;
            entr_Pintervalo.Text = null;
            entr_Pinicio.Placeholder = opc.Pinicio;
            entr_Pintervalo.Placeholder = opc.Pintervalo;


            base.OnAppearing();
        }
        private void btn_ip_ativo_Toggled(object sender, ToggledEventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (btn_ip_ativo.IsToggled)
                {
                    entr_nomeserver.IsEnabled = true;                   
                    btn_salvar.IsEnabled = true;

                    if (opc.ip != " ")
                    {
                        entr_nomeserver.Text=opc.ip;
                        opc.server = opc.ip;
                    }
                    opc.ip_ativo = "Y";
                    
                    App.Database.Update_Opcoes(opc);
                }
                else
                {
                    entr_nomeserver.IsEnabled = false;
                    btn_salvar.IsEnabled = false;
                    opc.server = App.modo_server;                    
                    opc.ip_ativo = "N";
                    App.Database.Update_Opcoes(opc);
                }
            });



        }

        

        private async void Pinicio_click(object sender, EventArgs e)
        {
            try
            {
                
                    opc.Pinicio = entr_Pinicio.Text;
                    ConsultarDataValidade.opc.Pinicio = entr_Pinicio.Text;
                var a = App.Database.Update_Opcoes(opc);
                    if (a == true)
                    {
                        await DisplayAlert("SW", "Parametro alterado com sucesso!", "OK!");
                    }
                    else
                    {
                        await DisplayAlert("SW", "Falha ao alterar Parametro!", "OK!");
                    }
               

            }
            catch {
                await DisplayAlert("SW", "ERRO", "OK!");
            }
            
        }
        private async void Pintervalo_click(object sender, EventArgs e)
        {
            try
            {
                    opc.Pintervalo = entr_Pintervalo.Text;
                ConsultarDataValidade.opc.Pintervalo = entr_Pintervalo.Text;
                var a = App.Database.Update_Opcoes(opc);
                    if (a == true)
                    {
                        await DisplayAlert("SW", "Parametro alterado com sucesso!", "OK!");
                    }
                    else
                    {
                        await DisplayAlert("SW", "Falha ao alterar Parametro!", "OK!");
                    }
               
            }
            catch {
                await DisplayAlert("SW", "ERRO", "OK!");
            }

        }

        private async void pkLoja_SelectedIndexChanged(object sender, EventArgs e)
        {
            var picker = (Picker)sender;
            if (picker.SelectedItem.ToString() != opc.loja_controle)
            {
                opc.loja_controle = picker.SelectedItem.ToString();

                var a = App.Database.Update_Opcoes(opc);
                if (lgn.uS_NOME == " ")
                {
                    await Navigation.PushModalAsync(new Login());

                }
                else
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
            else { }
        }
    }
}