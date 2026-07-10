using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;


using ZXing.Net.Mobile.Forms;
using System.Globalization;
using System.Linq;
using System;
using System.Text;
using Xamarin.Forms.Xaml;
using System.Threading;

namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class InserirValidadeProduto : ContentPage
    {
        Models_DB.Opcoes opc = new Models_DB.Opcoes();
        Models_DB.T_LOGIN lgn = new Models_DB.T_LOGIN();
        static Models_API.SERVER svr = new Models_API.SERVER();
        public static T_PRODUTO_CONSULTA pr = new T_PRODUTO_CONSULTA();
        static List<T_PRODUTO_CONSULTA> prL = new List<T_PRODUTO_CONSULTA>();
        public DateTime dtVal = DateTime.Now;
        public static int index = 0;
        public static Thread trd;
        public static bool aux = false;


        public InserirValidadeProduto()
        {
            InitializeComponent();
            lbl_version.Text = App.versao;
            opc = App.Database.Get_OPCOES(1);
            lgn = App.Database.Get_OPCOES_USUARIO(1);
            imagemProduto.Source = App.img_Empresa;
            
            Device.BeginInvokeOnMainThread(async () =>
            {

                try
                {

                    svr = await API.API_Server.GetServer("http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/Servidor");
                    lbl_server.Text = svr.nomeServidor + " " + svr.nomeBancoDados;

                }
                catch (Exception) { }


            });


        }


        private void Entr_codBarras(object sender, EventArgs e)
        {
            Limpar();
            var result = ((Entry)sender).Text;


            string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
            preencherCampos(URI);


        }
        private async void Pesquisar(object sender, EventArgs e)
        {
            Limpar();
            if (entr_codBarras.Text == null)
            {
                await DisplayAlert("SwValidade", "Insira um codigo de produto!", "Ok");
            }
            else
            {
                string result = entr_codBarras.Text;


                string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
                preencherCampos(URI);
            }

        }
        private void OpenScanner(object sender, EventArgs e)
        {
            Limpar();
            Scanner();
        }
        private async void Scanner()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                //status = false;
                lbl_desc.Text = "CARREGANDO...";
            });

            var ScannerPage = new ZXingScannerPage();
            Device.BeginInvokeOnMainThread(() =>
            {
                //status = false;
                lbl_desc.Text = "CARREGANDO...";
            });

            ScannerPage.OnScanResult += (result) =>
            {
                // Parar de escanear
                ScannerPage.IsScanning = false;
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PopAsync();

                    try
                    {
                        string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
                        entr_codBarras.Text = result.Text;
                       preencherCampos(URI);
                        await Navigation.PopAsync();

                    }
                    catch (Exception)
                    {
                        lbl_desc.Text = "Erro!";
                        await DisplayAlert("SwValidade", "Erro ao Scanear Produto!", "Ok");
                        await Navigation.PopAsync();
                    }

                });


            };


            await Navigation.PushAsync(ScannerPage);

            //lbl_loading.Text = "";

        }
        private void TaskCarregar()
        {
            while (aux == true)
            {
                Thread.Sleep(1000);

            }
            CarregarInformacoes(pr);

        }
        public async void preencherCampos(string URI)
        {
            try
            {
                dtp_Validade.IsVisible = true;
                prL = await API.API_Produto.GetProdutosConsulta(URI);
                if (prL.Count == 0)
                {
                    await DisplayAlert("SwValidade", "Codigo não encontrado!", "Ok");
                }
                else
                {
                    if (prL.Count > 1)
                    {
                        aux = true;

                        Thread trd = new Thread(new ThreadStart(this.TaskCarregar));
                        trd.Start();
                        await Navigation.PushModalAsync(new ModalItens(prL));

                    }
                    else
                    {
                        pr = prL[0];
                        CarregarInformacoes(pr);
                    }
                }

            }
            catch (Exception)
            {

            }

        }
        public async void CarregarInformacoes(T_PRODUTO_CONSULTA pr)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {

                string imagemaux = "";
                string URI2 = "http://" + opc.server + ":"+ App.Porta() + "/api/FotoProduto/CodBar/" + pr.VD_COD_BAR;
                var resposta = await API.API_Produto.AtualizarData(URI2);
                if (resposta == true)
                {
                    imagemaux = "http://" + opc.server + ":"+ App.Porta() + "/api/FotoProduto/CodBar/" + pr.VD_COD_BAR;
                }
                else
                {
                    imagemaux = "G_sem_foto.png";
                }
                int qtd = (int)Convert.ToDecimal(pr.VD_QTD_EST);
                lbl_desc.Text = pr.PR_DESCRIÇÃO;
                lbl_qtd.Text = qtd.ToString();
                lbl_cod.Text = pr.PR_COD;
                lbl_codBar.Text = pr.VD_COD_BAR;
                lbl_for.Text = pr.PR_COD_FOR;
                lbl_mod_for.Text = pr.PR_MOD_FOR;
                lbl_un.Text = pr.UN_COD;
                if (pr.pR_DAT_VALIDADE == null)
                {
                    dtVal = DateTime.Now;
                }
                else
                {
                    dtVal = Convert.ToDateTime(pr.pR_DAT_VALIDADE);
                }
                lbl_pR_DAT_VALIDADE.Text = pr.pR_DAT_VALIDADE == null ? null : dtVal.ToString("dd/MM/yyyy");
                imagemProduto.Source = imagemaux;

                dtp_Validade.Date = dtVal;

               
            });
        }
        public void Limpar()
        {
            dtp_Validade.IsVisible = false;
            Device.BeginInvokeOnMainThread(() =>
            {
                
                lbl_qtd.Text = "";
                lbl_cod.Text = "";
                lbl_codBar.Text = "";
                lbl_mod_for.Text = "";
                lbl_for.Text = "";
                lbl_un.Text = "";
                lbl_desc.Text = "";
                //entr_codBarras.Text = "";
                lbl_pR_DAT_VALIDADE.Text = "";
                imagemProduto.Source = "G_sem_foto.png";
                index = 0;

            });
        }
        private void InserirDataValidade(object sender, EventArgs e)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    if (entr_codBarras.Text == null || entr_codBarras.Text == "")
                    {
                        await DisplayAlert("SwValidade", "Entre com um produto", "Ok");
                    }
                    else
                    {
                        string URI3 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Validade/" + lgn.uS_NOME;
                        var response1 = await API.API_Produto.PermitirAcesso(URI3);
                        if (response1.retorno == "S")
                        {
                            string URLaux = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/Estoque/AtualizaDataValidade/" + pr.PR_COD + "/";
                            DateTime dtaux = Convert.ToDateTime(dtp_Validade.Date);
                            DateTime dthoje = DateTime.Now;
                            string NovaValidade = dtaux.ToString("yyyy-MM-dd");
                            string URI = URLaux + NovaValidade;
                            if (dtp_Validade.Date <= dthoje)
                            {
                                await DisplayAlert("DATA ERRADA", "Coloque uma data superior a data atual!", "OK");
                            }
                            else
                            {
                                var response = await API.API_Produto.AtualizarData(URI);
                                if (response == true)
                                {
                                    await DisplayAlert("SwValidade", "Data atualizada com sucesso", "OK");
                                    string result = entr_codBarras.Text;


                                    string URI2 = "http://" + opc.server + ":" + App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
                                    preencherCampos(URI2);
                                    //Limpar();
                                }
                                else
                                {
                                    await DisplayAlert("ERRO", "Aconteceu algum erro na atualização", "OK");
                                }
                            }
                        }
                        else
                        {
                            await DisplayAlert("Sw", "Você não possui permissão para realizar esta ação (Alterar Validade)!", "OK");

                        }
                    }
                }
                catch (Exception)
                {

                }
            });
        }
    }
}