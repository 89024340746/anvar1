using System.Windows;

namespace учеб_практика
{
	public partial class ModeratorWindow : Window
	{
		public ModeratorWindow()
		{
			InitializeComponent();
		}

		private void BtnBack_Click(object sender, RoutedEventArgs e)
		{
			// Закрываем текущее окно
			this.Close();

			// Показываем окно авторизации
			LoginWindow loginWindow = new LoginWindow();
			loginWindow.Show();
		}

		protected override void OnClosed(System.EventArgs e)
		{
			// При закрытии окна показываем главное окно, если нет других окон
			if (Application.Current.Windows.Count == 1)
			{
				MainWindow mainWindow = new MainWindow();
				mainWindow.Show();
			}
			base.OnClosed(e);
		}
	}
}