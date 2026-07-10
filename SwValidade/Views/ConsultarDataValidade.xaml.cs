using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;
using ZXing.Net.Mobile.Forms;
using System.Globalization;
using System.Linq;
using System;
using System.Text;
using Xamarin.Forms.Xaml;


namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ConsultarDataValidade : ContentPage
    {
        public static Models_DB.Opcoes opc = new Models_DB.Opcoes();
        static Models_API.SERVER svr = new Models_API.SERVER();
        static List<T_PRODUTO> prL = new List<T_PRODUTO>();
        public static List<T_ITENS> itensL = new List<T_ITENS>();        
        static T_PRODUTO pr = new T_PRODUTO();
        DateTime dt = DateTime.Now;


        public ConsultarDataValidade()
        {
            InitializeComponent();
            
            lbl_version.Text = App.versao;
            opc = App.Database.Get_OPCOES(1);
            try
            {
                dtInicio.Date = dt.AddDays(int.Parse(opc.Pinicio));
                dtFim.Date = dt.AddDays((int.Parse(opc.Pinicio) + int.Parse(opc.Pintervalo)));
            }
            catch { }
            Device.BeginInvokeOnMainThread(async () =>
            {

                try
                {

                    svr = await API.API_Server.GetServer("http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/Servidor");
                    lbl_server.Text = svr.nomeServidor + " " + svr.nomeBancoDados;

                }
                catch (Exception) { }


            });

            string imagem = "arq_imagem.png";
            imagemTeste.Source = imagem;

        }

        private void Btn_Pesquisar(object sender, EventArgs e)
        {

            itensL = new List<T_ITENS>();
            CarregarInformacoes(itensL);
        }


        private void CarregarInformacoes(List<T_ITENS> itensL)
        {
            try
            {
                string url = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/DataValidade/";
                DateTime dtaux = Convert.ToDateTime(dtInicio.Date);
                string dtIni = dtaux.ToString("yyyy-MM-dd");
                DateTime dtaux2 = Convert.ToDateTime(dtFim.Date);
                string dtf = dtaux2.ToString("yyyy-MM-dd");
                string url2 = url + dtIni + "/" + dtf;
                string imagemaux = null;



                Device.BeginInvokeOnMainThread(async () =>
                {

                    if (dtInicio.Date > dtFim.Date)
                    {
                        await DisplayAlert("SwValidade", "Erro com as datas selecionadas", "Ok");
                    }
                    else
                    {

                        try
                        {

                            prL = new List<T_PRODUTO>();
                            prL = await API.API_Produto.GetProdutos(url2);


                            foreach (var item in prL)
                            {
                                DateTime dtVal = Convert.ToDateTime(item.PR_DAT_VALIDADE);
                                string URI = "http://" + opc.server + ":"+ App.Porta() + "/api/FotoProduto/CodBar/" + item.VD_COD_BAR;
                                var result = await API.API_Produto.AtualizarData(URI);

                                if (result == true)
                                {
                                    imagemaux = "http://" + opc.server + ":"+ App.Porta() + "/api/FotoProduto/CodBar/" + item.VD_COD_BAR; 



                                }
                                else
                                {
                                    imagemaux = "sem_foto.png";
                                }

                                itensL.Add(new T_ITENS
                                {
                                    PR_COD = item.PR_COD,
                                    PR_DESCRIÇÃO = item.PR_DESCRIÇÃO,
                                    VD_COD_BAR = item.VD_COD_BAR,
                                    PR_DAT_VALIDADE = dtVal.ToString("dd/MM/yyyy"),
                                    VD_QTD_EST = decimal.Round(item.VD_QTD_EST),
                                    FOTO = imagemaux
                                });
                            }
                            ListItemEscolha.ItemsSource = itensL;




                            //lbl_qtdEstoque.Text =prL[0].VD_QTD_EST.ToString();
                            //lbl_prDesc.Text = prL[0].PR_DESCRIÇÃO;
                            //DateTime dtVal = Convert.ToDateTime(prL[0].PR_DAT_VALIDADE);
                            //lbl_dtValidade.Text = prL[0].PR_DAT_VALIDADE == null ? null : dtVal.ToString("dd/MM/yyyy");


                        }
                        catch (Exception)
                        {
                            if (svr.nomeServidor != null || opc.server != " ")
                            {
                                await DisplayAlert("SwValidade", "Houve um erro de conexão ou o produto não encontrado!\nPreencha o campo ou verifique se o código está correto e tente novamente.", "Ok");

                            }
                        }
                    }


                });

            }
            catch (Exception) { }


        }

        private async void ItemSelecionado(object sender, SelectedItemChangedEventArgs e)
        {


            var produto = e.SelectedItem as T_ITENS;
            var servidor = opc;
            await Navigation.PushAsync(new AtualizarProduto(produto, servidor));

        }
        protected override void OnAppearing()
        {
            if (opc.server != null && opc.server != " ")
            {
                itensL = new List<T_ITENS>();
                CarregarInformacoes(itensL);
            }

            



            Device.BeginInvokeOnMainThread(async () =>
            {

                try
                {
                    svr = await API.API_Server.GetServer("http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/Servidor");
                    lbl_server.Text = svr.nomeServidor + " " + svr.nomeBancoDados;
                    dtInicio.Date = dt.AddDays(int.Parse(opc.Pinicio));
                    dtFim.Date = dt.AddDays((int.Parse(opc.Pinicio) + int.Parse(opc.Pintervalo)));
                }
                catch (Exception) { }



            });


            base.OnAppearing();


        }

        private void dtInicio_DateSelected(object sender, DateChangedEventArgs e)
        {
            DateTime dt = DateTime.Now;
            dtFim.Date = dtInicio.Date.AddDays(int.Parse(opc.Pintervalo));
            TimeSpan ts = dtInicio.Date.AddDays(1) - dt;
            opc.Pinicio = ts.Days.ToString();
        }

        private void dtFim_DateSelected(object sender, DateChangedEventArgs e)
        {
           
            TimeSpan ts = dtFim.Date - dtInicio.Date;
            opc.Pintervalo = ts.Days.ToString();

        }
    }
}