using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace учеб_практика
{
	public partial class EventsWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";

		public EventsWindow()
		{
			InitializeComponent();
			LoadEvents();
		}

		private void LoadEvents()
		{
			try
			{
				List<EventData> events = new List<EventData>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = @"
                        SELECT 
                            Id, Logotip, Nazvaniye, Napravleniye, 
                            Data, Dni, Id_goroda, Id_uchastnika_pobeditelya 
                        FROM Meropriyatiya";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								EventData eventItem = new EventData
								{
									Id = Convert.ToInt32(reader["Id"]),
									Nazvaniye = reader["Nazvaniye"].ToString(),
									Napravleniye = reader["Napravleniye"]?.ToString() ?? "Не указано",
									Data = reader.IsDBNull(reader.GetOrdinal("Data")) ?
										DateTime.MinValue : Convert.ToDateTime(reader["Data"]),
									Dni = reader.IsDBNull(reader.GetOrdinal("Dni")) ?
										0 : Convert.ToInt32(reader["Dni"]),
									Id_goroda = reader.IsDBNull(reader.GetOrdinal("Id_goroda")) ?
										0 : Convert.ToInt32(reader["Id_goroda"]),
									Id_uchastnika_pobeditelya = reader.IsDBNull(reader.GetOrdinal("Id_uchastnika_pobeditelya")) ?
										null : (int?)Convert.ToInt32(reader["Id_uchastnika_pobeditelya"])
								};

								// Загрузка логотипа
								if (!reader.IsDBNull(reader.GetOrdinal("Logotip")))
								{
									string logoUrl = reader["Logotip"].ToString();
									eventItem.LogoImage = LoadImageFromUrl(logoUrl);
								}

								events.Add(eventItem);
							}
						}
					}
				}

				dgEvents.ItemsSource = events;
				statusItem.Content = $"Всего мероприятий: {events.Count}";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке мероприятий: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private BitmapImage LoadImageFromUrl(string url)
		{
			try
			{
				return new BitmapImage(new Uri(url));
			}
			catch
			{
				return new BitmapImage(new Uri("/Images/default_event.png", UriKind.Relative));
			}
		}

		private void BtnAdd_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("Добавление нового мероприятия", "Добавить",
						  MessageBoxButton.OK, MessageBoxImage.Information);
		}

		private void BtnEdit_Click(object sender, RoutedEventArgs e)
		{
			if (dgEvents.SelectedItem != null)
			{
				var selectedEvent = dgEvents.SelectedItem as EventData;
				MessageBox.Show($"Редактирование мероприятия: {selectedEvent.Nazvaniye}", "Редактировать",
							  MessageBoxButton.OK, MessageBoxImage.Information);
			}
			else
			{
				MessageBox.Show("Выберите мероприятие для редактирования", "Внимание",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}

		private void BtnDelete_Click(object sender, RoutedEventArgs e)
		{
			if (dgEvents.SelectedItem != null)
			{
				var selectedEvent = dgEvents.SelectedItem as EventData;
				MessageBoxResult result = MessageBox.Show(
					$"Вы уверены, что хотите удалить мероприятие '{selectedEvent.Nazvaniye}'?",
					"Подтверждение удаления",
					MessageBoxButton.YesNo,
					MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					// Код для удаления мероприятия
					MessageBox.Show("Мероприятие удалено", "Успех",
								  MessageBoxButton.OK, MessageBoxImage.Information);
				}
			}
			else
			{
				MessageBox.Show("Выберите мероприятие для удаления", "Внимание",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}


		private void BtnBack_Click(object sender, RoutedEventArgs e)
		{
			// Закрываем текущее окно и возвращаемся на главное
			this.Close();
		}

		public class EventData
		{
			public int Id { get; set; }
			public BitmapImage LogoImage { get; set; }
			public string Nazvaniye { get; set; }
			public string Napravleniye { get; set; }
			public DateTime Data { get; set; }
			public int Dni { get; set; }
			public int Id_goroda { get; set; }
			public int? Id_uchastnika_pobeditelya { get; set; }
		}
	}
}