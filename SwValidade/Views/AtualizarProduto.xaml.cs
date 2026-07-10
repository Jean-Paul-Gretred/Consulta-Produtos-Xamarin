using System.Collections.Generic;
using System.ComponentModel;
using Xamarin.Forms;

using System;
using System.Text;
using Xamarin.Forms.Xaml;
using SwValidade.Models_DB;

namespace SwValidade.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AtualizarProduto : ContentPage
    {
        Models_DB.T_LOGIN lgn = new Models_DB.T_LOGIN();
        public T_ITENS prod = new T_ITENS();
        public T_PRODUTO_ATUALIZAR prodATT = new T_PRODUTO_ATUALIZAR();
        public List<T_PRODUTO_CONSULTA> prodCONS = new List<T_PRODUTO_CONSULTA>();
        public string URLaux = "";
        Models_DB.Opcoes opc = new Models_DB.Opcoes();
        public DateTime dtVal = DateTime.Now;
        public AtualizarProduto(T_ITENS produto, Models_DB.Opcoes servidor)
        {
            lgn = App.Database.Get_OPCOES_USUARIO(1);
            if (produto == null)
                throw new ArgumentNullException();
             dtVal = Convert.ToDateTime(produto.PR_DAT_VALIDADE, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            int qtd = (int)Convert.ToDecimal(produto.VD_QTD_EST);
            string imagemaux = "";
            
            Device.BeginInvokeOnMainThread(async () =>
            {
                string URI = "http://" + servidor.server + ":" + App.Porta() +"/api/Produto/ConsultaCodBar/" + produto.PR_COD;
                prodCONS = await API.API_Produto.GetProdutosConsulta(URI);
                string URI2 = "http://" + servidor.server + ":" + App.Porta() +"/api/FotoProduto/CodBar/" + produto.VD_COD_BAR;
                var result = await API.API_Produto.AtualizarData(URI2);
                if (result == true)
                {
                    imagemaux = "http://" + servidor.server + ":" + App.Porta() +"/api/FotoProduto/CodBar/" + produto.VD_COD_BAR; ;
                }
                else
                {
                    imagemaux = App.img_Empresa;
                }
                foreach (var item in prodCONS)
                {
                    prodATT.PR_COD = produto.PR_COD;
                    prodATT.VD_COD_BAR =produto.VD_COD_BAR;
                    prodATT.UN_COD = item.UN_COD;
                    prodATT.PR_DESCRIÇÃO = produto.PR_DESCRIÇÃO;
                    prodATT.VD_QTD_EST = qtd;
                    prodATT.PR_COD_FOR = item.PR_COD_FOR;
                    prodATT.PR_DAT_VALIDADE = dtVal.ToString("dd/MM/yyyy");
                    prodATT.FOTO = imagemaux;
                }


               
                BindingContext = prodATT;
                
                dtp_Validade.Date = dtVal;
            });
            InitializeComponent();

            prod = produto;
            opc = servidor;


        }
        private void AlterarDataValidade(object sender, EventArgs e)
        {
            try
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                string URI3 = "http://" + opc.server + ":"+ App.Porta() + "/api/Consulta/PermitirAcesso/Alterar%20Validade/" + lgn.uS_NOME;
                var response1 = await API.API_Produto.PermitirAcesso(URI3);
                    if (response1.retorno == "S")
                    {
                        string URLaux = "http://" + opc.server + ":"+ App.Porta() + "/api/Produto/Estoque/AtualizaDataValidade/" + prod.PR_COD + "/";
                        DateTime ValProd = Convert.ToDateTime(prod.PR_DAT_VALIDADE, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
                        DateTime dtaux = Convert.ToDateTime(dtp_Validade.Date);
                        DateTime dthoje = DateTime.Now;
                        string NovaValidade = dtaux.ToString("yyyy-MM-dd");
                        string URI = URLaux + NovaValidade;
                        if (dtp_Validade.Date <= dtVal)
                        {
                            await DisplayAlert("DATA ERRADA", "Coloque uma data superior a data atual!", "OK");
                        }
                        else
                        {
                            var response = await API.API_Produto.AtualizarData(URI);
                            if (response == true)
                            {
                                await DisplayAlert("SwValidade", "Data atualizada com sucesso", "OK");
                                await Navigation.PopAsync();
                            }
                            else
                            {
                                await DisplayAlert("ERRO", "Aconteceu algum erro na atualização", "OK");
                            }
                        }
                    }
                    else
                    {
                        await DisplayAlert("Sw", "Você não possui permissão para realizar esta ação(Alterar Validade)!", "OK");
                    }

                });
            }
            catch { }


        }
        

    }
}