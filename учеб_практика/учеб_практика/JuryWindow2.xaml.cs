using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;

namespace учеб_практика
{
	public partial class JuryWindow2 : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";

		public JuryWindow2()
		{
			InitializeComponent();
			LoadJury();
		}

		private void LoadJury()
		{
			try
			{
				List<ZhuriData> juryMembers = new List<ZhuriData>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = @"
                        SELECT 
                            Id, FIO, Pochta, Data_Rozhdeniya, Telefon, 
                            Id_napravleniya, Parol, Foto, Id_pola 
                        FROM Zhuri";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								ZhuriData jury = new ZhuriData
								{
									Id = Convert.ToInt32(reader["Id"]),
									FIO = reader["FIO"].ToString(),
									Pochta = reader["Pochta"].ToString(),
									Data_Rozhdeniya = reader.IsDBNull(reader.GetOrdinal("Data_Rozhdeniya")) ?
										DateTime.MinValue : Convert.ToDateTime(reader["Data_Rozhdeniya"]),
									Telefon = reader["Telefon"].ToString(),
									Id_napravleniya = reader.IsDBNull(reader.GetOrdinal("Id_napravleniya")) ?
										0 : Convert.ToInt32(reader["Id_napravleniya"]),
									Parol = reader["Parol"].ToString(),
									Foto = reader["Foto"].ToString(),
									Id_pola = reader.IsDBNull(reader.GetOrdinal("Id_pola")) ?
										0 : Convert.ToInt32(reader["Id_pola"])
								};

								juryMembers.Add(jury);
							}
						}
					}
				}

				dgJury.ItemsSource = juryMembers;
				statusItem.Content = $"Всего жюри: {juryMembers.Count}";
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при загрузке жюри: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void BtnRegister_Click(object sender, RoutedEventArgs e)
		{
			// Открытие окна регистрации
			RegisterJuryModeratorWindow registerWindow = new RegisterJuryModeratorWindow();
			registerWindow.Owner = this;
			registerWindow.ShowDialog();

			// После закрытия окна регистрации обновляем таблицу
			LoadJury();
		}

		private void BtnBack_Click(object sender, RoutedEventArgs e)
		{
			// Закрываем текущее окно и возвращаемся на главное
			this.Close();
		}

		public class ZhuriData
		{
			public int Id { get; set; }
			public string FIO { get; set; }
			public string Pochta { get; set; }
			public DateTime Data_Rozhdeniya { get; set; }
			public string Telefon { get; set; }
			public int Id_napravleniya { get; set; }
			public string Parol { get; set; }
			public string Foto { get; set; }
			public int Id_pola { get; set; }
		}
	}
}