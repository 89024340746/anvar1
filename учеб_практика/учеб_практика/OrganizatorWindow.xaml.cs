using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace учеб_практика
{
	public partial class OrganizatorWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";
		private int currentUserId;

		public OrganizatorWindow(int userId)
		{
			InitializeComponent();
			currentUserId = userId;
			LoadUserData();
			UpdateGreeting();
		}

		

		private void LoadUserData()
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = "SELECT FIO, Foto FROM Organizatori WHERE Id = @UserId";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						command.Parameters.AddWithValue("@UserId", currentUserId);

						using (SqlDataReader reader = command.ExecuteReader())
						{
							if (reader.Read())
							{
								// Загружаем ФИО
								string fio = reader["FIO"].ToString();
								tbUserName.Text = fio;

								// Загружаем фото если есть
								string photoPath = reader["Foto"]?.ToString();
								if (!string.IsNullOrEmpty(photoPath))
								{
									LoadUserPhoto(photoPath);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке данных пользователя: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void LoadUserPhoto(string photoFileName)
		{
			try
			{
				if (string.IsNullOrEmpty(photoFileName))
				{
					// Если фото не указано, используем стандартное
					SetDefaultPhoto();
					return;
				}

				// Пытаемся загрузить фото из папки Images проекта
				string photoPath = $"/Images/{photoFileName}";
				var uri = new Uri(photoPath, UriKind.Relative);
				var bitmap = new BitmapImage(uri);
				imgUserPhoto.Source = bitmap;
			}
			catch (Exception ex)
			{
				// В случае ошибки используем стандартное фото
				SetDefaultPhoto();
				System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото {photoFileName}: {ex.Message}");
			}
		}

		private void SetDefaultPhoto()
		{
			imgUserPhoto.Source = new BitmapImage(new Uri("/Images/user_photo.png", UriKind.Relative));
		}

		private void UpdateGreeting()
		{
			int hour = DateTime.Now.Hour;
			string greeting;

			if (hour >= 5 && hour < 12)
				greeting = "Доброе утро!";
			else if (hour >= 12 && hour < 18)
				greeting = "Добрый день!";
			else if (hour >= 18 && hour < 23)
				greeting = "Добрый вечер!";
			else
				greeting = "Доброй ночи!";

			tbGreeting.Text = greeting;
		}

		// Обработчики кнопок
		private void BtnProfile_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("Открытие профиля организатора", "Профиль",
						  MessageBoxButton.OK, MessageBoxImage.Information);
		}

		// Добавьте эти методы в класс OrganizatorWindow:

		private void BtnEvents_Click(object sender, RoutedEventArgs e)
		{
			EventsWindow eventsWindow = new EventsWindow();
			eventsWindow.Owner = this;
			eventsWindow.Show();
		}

		private void BtnParticipants_Click(object sender, RoutedEventArgs e)
		{
			ParticipantsWindow participantsWindow = new ParticipantsWindow();
			participantsWindow.Owner = this;
			participantsWindow.Show();
		}

		private void BtnJury_Click(object sender, RoutedEventArgs e)
		{
			JuryWindow2 juryWindow2 = new JuryWindow2();
			juryWindow2.Owner = this;
			juryWindow2.Show();
		}
		

		protected override void OnClosed(EventArgs e)
		{
			// При закрытии окна организатора показываем главное окно
			MainWindow mainWindow = new MainWindow();
			mainWindow.Show();
			base.OnClosed(e);
		}


	}
}