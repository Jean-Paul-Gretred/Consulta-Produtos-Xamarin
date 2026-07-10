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
	public partial class ModalItens : ContentPage
	{
		int index = 0;
		List<T_PRODUTO_CONSULTA> prLL = new List<T_PRODUTO_CONSULTA>();
		public ModalItens(List<T_PRODUTO_CONSULTA> prL)
		{

			InitializeComponent();

			try
			{
				Device.BeginInvokeOnMainThread(async () =>
				{
					Lista.ItemsSource = prL;
				});
			}
			catch (Exception e) { }
			prLL = prL;
			
		}

		private async void Lista_ItemSelected(object sender, SelectedItemChangedEventArgs e)
		{
			index = e.SelectedItemIndex;
			Views.ConsultarProduto.pr = prLL[index];
			ConsultarProduto.index = index;
			InserirValidadeProduto.pr = prLL[index];
			await Navigation.PopModalAsync();
			ConsultarProduto.aux = false;
			InserirValidadeProduto.aux = false;

		}

	}
}