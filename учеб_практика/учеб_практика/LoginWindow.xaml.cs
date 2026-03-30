using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace учеб_практика
{
	public partial class LoginWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";
		private string currentCaptcha;
		private int loginAttempts = 0;
		private const int MaxAttempts = 3;
		private DispatcherTimer blockTimer;
		private int secondsRemaining = 10;

		public LoginWindow()
		{
			InitializeComponent();
			GenerateCaptcha();
		}

		private void GenerateCaptcha()
		{
			const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			var random = new Random();
			currentCaptcha = new string(Enumerable.Repeat(chars, 4)
				.Select(s => s[random.Next(s.Length)]).ToArray());

			tbCaptchaDisplay.Text = currentCaptcha;
		}

		private string GetUserRole(string idNumber, string password)
		{
			try
			{
				// Проверяем по очереди в каждой таблице
				string[] roles = { "Organizator", "Moderator", "Zhuri", "Uchastnik" };
				string[] tables = { "Organizatori", "Moderatori", "Zhuri", "Uchastniki" };

				for (int i = 0; i < roles.Length; i++)
				{
					string role = CheckUserInTable(idNumber, password, tables[i]);
					if (role != null)
					{
						return roles[i];
					}
				}
				return null;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при проверке учетных данных: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
				return null;
			}
		}

		private string CheckUserInTable(string idNumber, string password, string tableName)
		{
			string query = $"SELECT Id FROM {tableName} WHERE Id = @IdNumber AND Parol = @Password";

			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				connection.Open();
				using (SqlCommand command = new SqlCommand(query, connection))
				{
					if (int.TryParse(idNumber, out int userId))
					{
						command.Parameters.AddWithValue("@IdNumber", userId);
					}
					else
					{
						command.Parameters.AddWithValue("@IdNumber", idNumber);
					}

					command.Parameters.AddWithValue("@Password", password);

					using (SqlDataReader reader = command.ExecuteReader())
					{
						if (reader.Read())
						{
							return tableName; // Пользователь найден в этой таблице
						}
					}
				}
			}
			return null;
		}

		private void btnLogin_Click(object sender, RoutedEventArgs e)
		{
			if (blockOverlay.Visibility == Visibility.Visible)
			{
				MessageBox.Show("Система заблокирована. Подождите.", "Блокировка",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			string idNumber = txtIdNumber.Text.Trim();
			string password = txtPassword.Password;
			string captcha = txtCaptcha.Text.Trim();

			if (string.IsNullOrEmpty(idNumber) || string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Введите ID Number и пароль", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (captcha != currentCaptcha)
			{
				MessageBox.Show("Неверная CAPTCHA", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
				GenerateCaptcha();
				txtCaptcha.Clear();
				return;
			}

			string userRole = GetUserRole(idNumber, password);

			if (userRole != null)
			{
				// Успешная авторизация
				loginAttempts = 0;

				MessageBox.Show($"Успешный вход! Роль: {userRole}", "Успех",
							  MessageBoxButton.OK, MessageBoxImage.Information);

				// Переход на соответствующее окно
				OpenRoleWindow(userRole);
				this.DialogResult = true;
				this.Close();
			}
			else
			{
				// Неудачная попытка входа
				loginAttempts++;

				if (loginAttempts >= MaxAttempts)
				{
					BlockSystem();
				}
				else
				{
					MessageBox.Show($"Неверные учетные данные. Осталось попыток: {MaxAttempts - loginAttempts}",
								  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
				}

				GenerateCaptcha();
				txtCaptcha.Clear();
				txtPassword.Clear();
			}
		}

		private void OpenRoleWindow(string role)
		{
			Window roleWindow = null;
			string idNumber = txtIdNumber.Text.Trim();
			string password = txtPassword.Password;

			// Получаем ID пользователя
			int userId = GetUserId(idNumber, password, role);

			switch (role)
			{
				case "Organizator":
					roleWindow = new OrganizatorWindow(userId); // Передаем userId
					break;
				case "Moderator":
					roleWindow = new ModeratorWindow(); // Если нужно, добавьте параметр
					break;
				case "Jury":
					roleWindow = new JuryWindow(); // Если нужно, добавьте параметр
					break;
				case "Uchastnik":
					roleWindow = new UchastnikWindow(); // Если нужно, добавьте параметр
					break;
			}

			if (roleWindow != null)
			{
				// Закрываем главное окно и открываем окно роли
				Application.Current.MainWindow?.Close();
				Application.Current.MainWindow = roleWindow;
				roleWindow.Show();
			}
		}

		// Метод для получения ID пользователя
		private int GetUserId(string idNumber, string password, string role)
		{
			try
			{
				string tableName = GetTableNameByRole(role);

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = $"SELECT Id FROM {tableName} WHERE Id = @IdNumber AND Parol = @Password";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						if (int.TryParse(idNumber, out int userId))
						{
							command.Parameters.AddWithValue("@IdNumber", userId);
						}
						else
						{
							command.Parameters.AddWithValue("@IdNumber", idNumber);
						}

						command.Parameters.AddWithValue("@Password", password);

						var result = command.ExecuteScalar();
						return result != null ? Convert.ToInt32(result) : 0;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при получении ID пользователя: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
				return 0;
			}
		}

		// Метод для получения имени таблицы по роли
		private string GetTableNameByRole(string role)
		{
			switch (role)
			{
				case "Organizator": return "Organizatori";
				case "Moderator": return "Moderatori";
				case "Jury": return "Zhuri";
				case "Uchastnik": return "Uchastniki";
				default: return "";
			}
		}

		private void BlockSystem()
		{
			blockOverlay.Visibility = Visibility.Visible;
			btnLogin.IsEnabled = false;
			btnRefreshCaptcha.IsEnabled = false;
			secondsRemaining = 10;

			blockTimer = new DispatcherTimer();
			blockTimer.Interval = TimeSpan.FromSeconds(1);
			blockTimer.Tick += BlockTimer_Tick;
			blockTimer.Start();
		}

		private void BlockTimer_Tick(object sender, EventArgs e)
		{
			secondsRemaining--;
			tbBlockTimer.Text = $"Система заблокирована на {secondsRemaining} секунд";

			if (secondsRemaining <= 0)
			{
				blockTimer.Stop();
				blockOverlay.Visibility = Visibility.Collapsed;
				btnLogin.IsEnabled = true;
				btnRefreshCaptcha.IsEnabled = true;
				loginAttempts = 0;
				GenerateCaptcha();
			}
		}

		private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
		{
			GenerateCaptcha();
			txtCaptcha.Clear();
		}

		private void btnCancel_Click(object sender, RoutedEventArgs e)
		{
			this.DialogResult = false;
			this.Close();
		}

		private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
		{
			// Дополнительная логика если нужна
		}

		protected override void OnClosed(EventArgs e)
		{
			blockTimer?.Stop();
			base.OnClosed(e);
		}
	}
}