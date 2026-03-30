using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;

namespace учеб_практика
{
	public partial class ParticipantsWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";

		public ParticipantsWindow()
		{
			InitializeComponent();
			LoadParticipants();
		}

		private void LoadParticipants()
		{
			try
			{
				List<ParticipantData> participants = new List<ParticipantData>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = @"
                        SELECT 
                            Id, FIO, Pochta, Data_Rozhdeniya, 
                            Telefon, Parol, Foto, Id_pola 
                        FROM Uchastniki";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								ParticipantData participant = new ParticipantData
								{
									Id = Convert.ToInt32(reader["Id"]),
									FIO = reader["FIO"].ToString(),
									Pochta = reader["Pochta"].ToString(),
									Data_Rozhdeniya = reader.IsDBNull(reader.GetOrdinal("Data_Rozhdeniya")) ?
										DateTime.MinValue : Convert.ToDateTime(reader["Data_Rozhdeniya"]),
									Telefon = reader["Telefon"].ToString(),
									Parol = reader["Parol"].ToString(),
									Foto = reader["Foto"].ToString(),
									Id_pola = reader.IsDBNull(reader.GetOrdinal("Id_pola")) ?
										0 : Convert.ToInt32(reader["Id_pola"])
								};

								participants.Add(participant);
							}
						}
					}
				}

				dgParticipants.ItemsSource = participants;
				statusItem.Content = $"Всего участников: {participants.Count}";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке участников: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnAdd_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("Добавление нового участника", "Добавить",
						  MessageBoxButton.OK, MessageBoxImage.Information);
		}

		private void BtnEdit_Click(object sender, RoutedEventArgs e)
		{
			if (dgParticipants.SelectedItem != null)
			{
				var selectedParticipant = dgParticipants.SelectedItem as ParticipantData;
				MessageBox.Show($"Редактирование участника: {selectedParticipant.FIO}", "Редактировать",
							  MessageBoxButton.OK, MessageBoxImage.Information);
			}
			else
			{
				MessageBox.Show("Выберите участника для редактирования", "Внимание",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}

		private void BtnDelete_Click(object sender, RoutedEventArgs e)
		{
			if (dgParticipants.SelectedItem != null)
			{
				var selectedParticipant = dgParticipants.SelectedItem as ParticipantData;
				MessageBoxResult result = MessageBox.Show(
					$"Вы уверены, что хотите удалить участника '{selectedParticipant.FIO}'?",
					"Подтверждение удаления",
					MessageBoxButton.YesNo,
					MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					// Код для удаления участника
					MessageBox.Show("Участник удален", "Успех",
								  MessageBoxButton.OK, MessageBoxImage.Information);
				}
			}
			else
			{
				MessageBox.Show("Выберите участника для удаления", "Внимание",
							  MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}


		private void BtnBack_Click(object sender, RoutedEventArgs e)
		{
			// Закрываем текущее окно и возвращаемся на главное
			this.Close();
		}

		public class ParticipantData
		{
			public int Id { get; set; }
			public string FIO { get; set; }
			public string Pochta { get; set; }
			public DateTime Data_Rozhdeniya { get; set; }
			public string Telefon { get; set; }
			public string Parol { get; set; }
			public string Foto { get; set; }
			public int Id_pola { get; set; }
		}
	}
}