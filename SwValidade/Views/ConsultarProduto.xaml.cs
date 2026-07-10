using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using ZXing.Net.Mobile.Forms;
using System.Globalization;
using System.Linq;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

using Xamarin.Forms.Xaml;
using SwValidade.Models_DB;

namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ConsultarProduto : ContentPage
    {
        Models_DB.Opcoes opc = new Models_DB.Opcoes();
        Models_DB.T_LOGIN lgn = new Models_DB.T_LOGIN();
        static Models_API.SERVER svr = new Models_API.SERVER();        
        static List<T_PRODUTO_CONSULTA> prL = new List<T_PRODUTO_CONSULTA>();
        public static T_PRODUTO_CONSULTA pr = new T_PRODUTO_CONSULTA();
        public static List<T_PRODUTO_ETIQUETA> prE = new List<T_PRODUTO_ETIQUETA>();
        public static int index = 0;
        public static Thread trd;
        public static bool aux = false;

        public ConsultarProduto()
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


        private async void Entr_codBarras(object sender, EventArgs e)
        {
            Limpar();
            var result = ((Entry)sender).Text;


            string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
           
            PreencheCampos(URI);


        }
        public static string cultInfo(Decimal? vlr) 
        { return string.Format(new CultureInfo("pt-BR"), "{0:C2}", vlr);
        }
        //CultureInfo.GetCultureInfo("pt-BR"),
        private async void Pesquisar(object sender, EventArgs e)
        {
            
            Limpar();
            Device.BeginInvokeOnMainThread(async () =>
            {
                if (entr_codBarras.Text == null)
                {
                    await DisplayAlert("SwValidade", "Insira um codigo de produto!", "Ok");
                }
                else
                {
                    string result = entr_codBarras.Text;
                    string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + result;
                   
                    PreencheCampos(URI);
                }
            });

        }
        private void OpenScanner(object sender, EventArgs e)
        {
            Limpar();
            Scanner();
        }
        private async void Scanner()
        {
            

            var ScannerPage = new ZXingScannerPage();
           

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
                        
                        PreencheCampos(URI);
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
            while(aux == true)
            {
                Thread.Sleep(1000);
                
            }
            CarregarInformacoes(pr);
            
        }

        private async void PreencheCampos(string URI)
        {
            Limpar();
            try
            {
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
                    else {
                        pr = prL[0];
                        CarregarInformacoes(pr);
                    }
                    

                }

            }
            catch (Exception)
            {

            }
        }
       
        public  async void CarregarInformacoes( T_PRODUTO_CONSULTA pr) { 
            Device.BeginInvokeOnMainThread(async () =>
            {
                checkbox.IsChecked = false;
                string URI5 = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/CodBar/" + pr.PR_COD;
                prE= await API.API_Produto.GetProdutosEtiqueta(URI5);
                string imagemaux = "";                
                string URI2 = "http://" + opc.server + ":" + App.Porta() + "/api/FotoProduto/CodBar/" + pr.VD_COD_BAR;
                var resposta = await API.API_Produto.AtualizarData(URI2);
                if (resposta == true)
                {
                    imagemaux = "http://" + opc.server + ":" + App.Porta() + "/api/FotoProduto/CodBar/" + pr.VD_COD_BAR;
                }
                else
                {
                    imagemaux = "G_sem_foto.png";
                }
                int qtd = (int)Convert.ToDecimal(pr.VD_QTD_EST);
                int qtd_emb = (int)Convert.ToDecimal(pr.vD_QTD_EMB);
                lbl_desc.Text = pr.PR_DESCRIÇÃO;
                lbl_qtd.Text = qtd.ToString();
                lbl_cod.Text = pr.PR_COD;
                lbl_codBar.Text = pr.VD_COD_BAR;
                lbl_for.Text = pr.PR_COD_FOR;
                lbl_mod_for.Text = pr.PR_MOD_FOR;
                lbl_un.Text = pr.UN_COD;
                DateTime dtVal = Convert.ToDateTime(pr.pR_DAT_VALIDADE);
                lbl_pR_DAT_VALIDADE.Text = pr.pR_DAT_VALIDADE == null ? null : dtVal.ToString("dd/MM/yyyy");
                DateTime dt = Convert.ToDateTime(pr.datA_ULT_ALT_LOG_PREÇO);
                lbl_qtd_emb.Text = qtd_emb.ToString();
                lbl_nvPreco.Text = "Valor";
                lbl_preço.Text = cultInfo(pr.VD_VLR_UNIT);
                //lbl_preço.Text = pr.preçO_DUPLO;
                imagemProduto.Source = imagemaux;
                lbl_ULT_PRECO.Text = pr.datA_ULT_ALT_LOG_PREÇO == null ? null : dt.ToString("dd/MM/yyyy HH:mm:ss");
                if (opc.server == "ER.ddns.net" || opc.server == "192.168.100.59" || opc.server == "192.168.3.2" || opc.server == "192.168.0.200")
                {
                    entr_desc.Text = pr.PR_DESC_MAX.HasValue ? pr.PR_DESC_MAX.Value.ToString("F0") : string.Empty;
                    entr_desc.Placeholder = pr.PR_DESC_MAX.HasValue ? pr.PR_DESC_MAX.Value.ToString("F0") : string.Empty;
                    stk_desc.IsVisible = true;
                }                
                
                string URI3 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Pre%C3%A7o/" + lgn.uS_NOME;
                var response = await API.API_Produto.PermitirAcesso(URI3);
                if (response.retorno == "S")
                {
                    imgPreco.IsVisible = true;
                }
                string URI4 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Estoque/" + lgn.uS_NOME;
                var response1 = await API.API_Produto.PermitirAcesso(URI4);
                if (response1.retorno == "S")
                {
                    imgEstoque.IsVisible = true;
                }             
                    
                
                else
                {
                    
                }
                checkbox.IsChecked = false;
                stck_etiqueta.IsVisible = true;
            });           
        }
        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (decimal.Parse(entr_desc.Text) > pr.PR_DESC_MAX)
            {
                await DisplayAlert("Sw", "Desconto maior que o permitido", "ok");
            }
            else
            {
                var desconto = pr.VD_VLR_UNIT * ((100 - decimal.Parse(entr_desc.Text)) / 100);
                lbl_nvPreco.Text = cultInfo(desconto);
            }
        }
        public void Limpar()
        {

            lbl_nvPreco.Text = "";
            lbl_desc.Text = "";
                lbl_qtd.Text = "";
                lbl_cod.Text = "";
                lbl_codBar.Text = "";
                lbl_for.Text = "";
                lbl_mod_for.Text = "";
                lbl_un.Text = "";                
                lbl_pR_DAT_VALIDADE.Text = "";                
                lbl_qtd_emb.Text = "";
                //lbl_preço.Text = "";
                lbl_preço.Text = "";
            lbl_ULT_PRECO.Text = "";
            entr_desc.Text = "";
                imagemProduto.Source = "G_sem_foto.png";
            imgEstoque.IsVisible = false;
            imgPreco.IsVisible = false;
            fPreco.IsVisible = false;
            fEstoque.IsVisible = false;
            stck_etiqueta.IsVisible = false;
            checkbox.IsChecked = false;
            stk_desc.IsVisible = false;
            index = 0;

        }
        protected override void OnAppearing()
        {
            opc = App.Database.Get_OPCOES(1);
            Device.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    svr = await API.API_Server.GetServer("http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/Servidor");
                    lbl_server.Text = svr.nomeServidor + " " + svr.nomeBancoDados;
                }
                catch (Exception)

                {
                }


            });
            base.OnAppearing();


        }

        private async void AlterarPreco(object sender, EventArgs e)
        {
            
            if (prL.Count != 0)
            {
                if(entr_Preco.Text != null && entr_Preco.Text != "")
                {
                    string URI3 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Pre%C3%A7o/" + lgn.uS_NOME;
                    var response = await API.API_Produto.PermitirAcesso(URI3);
                    if (response.retorno == "S")
                    {
                        string URI4 = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/Estoque/AtualizaPreco/" + pr.PR_COD + "/" + pr.UN_COD + "/0/vd_vlr_unit/"+ lgn.uS_NOME+ "?vd_vlr_unit=" + entr_Preco.Text.Replace(',', '.');
                         var response1 = await API.API_Produto.AtualizarPreco(URI4);
                        if (response1)
                        {
                            entr_Preco.Text = "";
                            string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + pr.PR_COD;
                            prL = await API.API_Produto.GetProdutosConsulta(URI);
                            CarregarInformacoes(prL[index]);
                            await DisplayAlert("Sw", "Preço alterado com sucesso!", "ok");
                            fPreco.IsVisible = false;
                        }
                        else
                        {
                            await DisplayAlert("Sw", "Falha ao alterar preço!", "ok");
                        }

                    }
                    else
                    {
                        await DisplayAlert("Sw", "Você não possui permissão para realizar esta ação (Alterar Preco)!", "ok");
                    }

                }
                else
                {
                    await DisplayAlert("Sw", "Digite o novo preço!", "ok");
                }
            }
            else
            {
                await DisplayAlert("Sw", "Pesquise o produto desejado!", "ok");
            }

        }

        private async void AlterarEstoque(object sender, EventArgs e)
        {
            if (prL.Count != 0)
            {
                if (entr_Estoque.Text != null && entr_Estoque.Text != "")
                {
                    string URI3 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Estoque/" + lgn.uS_NOME;
                    var response = await API.API_Produto.PermitirAcesso(URI3);
                    if (response.retorno == "S")
                    {
                        string URI4 = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/Estoque/AtualizaQtdEstoque/" + pr.PR_COD + "/" + pr.UN_COD + "/" + entr_Estoque.Text.Replace(',', '.') + "/" + lgn.uS_NOME;
                        var response2 = await API.API_Produto.AtualizarEstoque(URI4);
                        if (response2)
                        {
                            entr_Estoque.Text = "";
                            string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/ConsultaCodBar/" + pr.PR_COD;
                            prL = await API.API_Produto.GetProdutosConsulta(URI);

                            CarregarInformacoes(prL[index]);
                            await DisplayAlert("Sw", "Estoque alterado com sucesso!", "ok");
                            fEstoque.IsVisible = false;
                        }
                        else
                        {
                            await DisplayAlert("Sw", "Falha ao alterar estoque!", "ok");
                        }


                    }
                    else
                    {
                        await DisplayAlert("Sw", "Você não possui permissão para realizar esta ação(Alterar Estoque)!", "ok");
                    }

                }
                else
                {
                    await DisplayAlert("Sw", "Digite o novo estoque!", "ok");
                }
            }
            else
            {
                await DisplayAlert("Sw", "Pesquise o produto desejado!", "ok");
            }

        }

        private void imgPreco_Clicked(object sender, EventArgs e)
        {
            if(fPreco.IsVisible == false)
            {
                fPreco.IsVisible = true;
            }
            else
            {
                fPreco.IsVisible = false;
            }

        }

        private void imgEstoque_Clicked(object sender, EventArgs e)
        {
            if (fEstoque.IsVisible == false)
            {
                fEstoque.IsVisible = true;
            }
            else
            {
                fEstoque.IsVisible = false;
            }
        }

        private async void checkbox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                
                
                    if (checkbox.IsChecked == true)
                    {
                        string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/MarcarEtiqueta/" + prE[0].VD_COD_BAR + "/" + lgn.uS_NOME;
                        var result = await API.API_Produto.MarcarEtiqueta(URI);
                        if (result == true)
                        {
                            await DisplayAlert("Sw", "Etiqueta Marcada", "ok");
                        }
                        else
                        {
                            await DisplayAlert("Sw", "Erro ao marcar etiqueta", "ok");
                        }
                    }
                    else
                    {

                    }
                
            }
            catch (Exception) { }

        }

        
    }
}