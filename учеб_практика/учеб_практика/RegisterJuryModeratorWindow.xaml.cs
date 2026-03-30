using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;
using System.Data.SqlClient;

namespace учеб_практика
{
	public partial class RegisterJuryModeratorWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";

		// Классы для данных
		public class Direction
		{
			public int Id { get; set; }
			public string Nazvaniye_napravleniya { get; set; }
		}

		public class Gender
		{
			public int Id { get; set; }
			public string Nazvaniye { get; set; }
		}

		public class Event
		{
			public int Id { get; set; }
			public string Nazvaniye { get; set; }
		}

		public RegisterJuryModeratorWindow()
		{
			InitializeComponent();
			Loaded += Window_Loaded;
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			InitializeComponents();
		}

		private void InitializeComponents()
		{
			try
			{
				GenerateUniqueIdNumber();
				LoadDirections();
				LoadGenders();
				LoadEvents();
				SetDefaultValues();

				// Подписываемся на события
				txtFullName.TextChanged += (s, e) => ValidateForm();
				txtEmail.TextChanged += (s, e) => ValidateForm();
				txtPhone.TextChanged += (s, e) => ValidateForm();
				txtCustomDirection.TextChanged += (s, e) => ValidateForm();

				cmbGender.SelectionChanged += (s, e) => ValidateForm();
				cmbRole.SelectionChanged += (s, e) => ValidateForm();
				cmbDirection.SelectionChanged += CmbDirection_SelectionChanged;

				chkAttachToEvent.Checked += (s, e) => { cmbEvent.IsEnabled = true; ValidateForm(); };
				chkAttachToEvent.Unchecked += (s, e) => { cmbEvent.IsEnabled = false; cmbEvent.SelectedIndex = -1; ValidateForm(); };
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void GenerateUniqueIdNumber()
		{
			try
			{
				// Генерируем ID в зависимости от выбранной роли
				string selectedRole = (cmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();

					string query = "";
					if (selectedRole == "Модератор")
					{
						query = "SELECT ISNULL(MAX(Id), 0) + 1 FROM Moderatori";
					}
					else // Жюри
					{
						query = "SELECT ISNULL(MAX(Id), 0) + 1 FROM Zhuri";
					}

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						int newId = Convert.ToInt32(command.ExecuteScalar());
						txtIdNumber.Text = newId.ToString();
					}
				}
			}
			catch (Exception ex)
			{
				Random random = new Random();
				txtIdNumber.Text = random.Next(10000, 99999).ToString();
			}
		}

		private void LoadDirections()
		{
			try
			{
				List<Direction> directions = new List<Direction>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = "SELECT Id, Nazvaniye_napravleniya FROM Napravleniya";
					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								directions.Add(new Direction
								{
									Id = Convert.ToInt32(reader["Id"]),
									Nazvaniye_napravleniya = reader["Nazvaniye_napravleniya"].ToString()
								});
							}
						}
					}
				}

				cmbDirection.ItemsSource = directions;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки направлений: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void LoadGenders()
		{
			try
			{
				List<Gender> genders = new List<Gender>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = "SELECT Id, Nazvaniye FROM Pol";
					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								genders.Add(new Gender
								{
									Id = Convert.ToInt32(reader["Id"]),
									Nazvaniye = reader["Nazvaniye"].ToString()
								});
							}
						}
					}
				}

				cmbGender.ItemsSource = genders;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки полов: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void LoadEvents()
		{
			try
			{
				List<Event> events = new List<Event>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();
					string query = "SELECT Id, Nazvaniye FROM Meropriyatiya";
					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								events.Add(new Event
								{
									Id = Convert.ToInt32(reader["Id"]),
									Nazvaniye = reader["Nazvaniye"].ToString()
								});
							}
						}
					}
				}

				cmbEvent.ItemsSource = events;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки мероприятий: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void SetDefaultValues()
		{
			if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
			if (cmbDirection.Items.Count > 0) cmbDirection.SelectedIndex = 0;
			if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;

			// Подписываемся на изменение роли для обновления ID
			cmbRole.SelectionChanged += (s, e) => GenerateUniqueIdNumber();
		}

		private void CmbDirection_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (cmbDirection.SelectedItem is Direction selectedDirection)
			{
				// Если выбран конкретный элемент из базы - скрываем поле ручного ввода
				txtCustomDirection.Visibility = Visibility.Collapsed;
				txtCustomDirection.Clear();
			}
			ValidateForm();
		}

		private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp|All files (*.*)|*.*";

			if (openFileDialog.ShowDialog() == true)
			{
				try
				{
					string imagePath = openFileDialog.FileName;
					BitmapImage bitmap = new BitmapImage();
					bitmap.BeginInit();
					bitmap.UriSource = new Uri(imagePath);
					bitmap.EndInit();
					imgPhoto.Source = bitmap;
					txtPhotoPath.Text = Path.GetFileName(imagePath);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
								  MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private void TxtPassword_PasswordChanged(object sender, RoutedEventArgs e)
		{
			// Синхронизируем текст с видимым полем
			if (txtPasswordVisible.Visibility == Visibility.Visible)
			{
				txtPasswordVisible.Text = txtPassword.Password;
			}
			ValidateForm();
		}

		private void TxtPasswordVisible_TextChanged(object sender, TextChangedEventArgs e)
		{
			// Синхронизируем текст с PasswordBox
			if (txtPassword.Visibility == Visibility.Visible)
			{
				txtPassword.Password = txtPasswordVisible.Text;
				txtConfirmPassword.Password = txtConfirmPasswordVisible.Text;
			}
			ValidateForm();
		}

		// Реализация показа/скрытия пароля
		private void ChkShowPassword_Checked(object sender, RoutedEventArgs e)
		{
			ShowPassword(true);
		}

		private void ChkShowPassword_Unchecked(object sender, RoutedEventArgs e)
		{
			ShowPassword(false);
		}

		private void ShowPassword(bool isVisible)
		{
			if (isVisible)
			{
				// Сохраняем пароли в TextBox
				txtPasswordVisible.Text = txtPassword.Password;
				txtConfirmPasswordVisible.Text = txtConfirmPassword.Password;

				// Переключаем видимость
				txtPassword.Visibility = Visibility.Collapsed;
				txtPasswordVisible.Visibility = Visibility.Visible;
				txtConfirmPassword.Visibility = Visibility.Collapsed;
				txtConfirmPasswordVisible.Visibility = Visibility.Visible;
			}
			else
			{
				// Сохраняем пароли в PasswordBox
				txtPassword.Password = txtPasswordVisible.Text;
				txtConfirmPassword.Password = txtConfirmPasswordVisible.Text;

				// Переключаем видимость
				txtPassword.Visibility = Visibility.Visible;
				txtPasswordVisible.Visibility = Visibility.Collapsed;
				txtConfirmPassword.Visibility = Visibility.Visible;
				txtConfirmPasswordVisible.Visibility = Visibility.Collapsed;
			}
		}

		private void ValidateForm()
		{
			try
			{
				bool isValid = true;

				// Проверка обязательных полей
				if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
					cmbGender.SelectedItem == null ||
					cmbRole.SelectedItem == null ||
					string.IsNullOrWhiteSpace(txtEmail.Text) ||
					string.IsNullOrWhiteSpace(txtPhone.Text) ||
					cmbDirection.SelectedItem == null)
				{
					isValid = false;
				}

				// Получаем текущий пароль в зависимости от режима отображения
				string currentPassword = txtPassword.Visibility == Visibility.Visible
					? txtPassword.Password
					: txtPasswordVisible.Text;

				string currentConfirmPassword = txtConfirmPassword.Visibility == Visibility.Visible
					? txtConfirmPassword.Password
					: txtConfirmPasswordVisible.Text;

				// Проверка пароля
				if (string.IsNullOrEmpty(currentPassword) ||
					!ValidatePassword(currentPassword))
				{
					isValid = false;
				}

				// Проверка совпадения паролей
				if (currentPassword != currentConfirmPassword)
				{
					isValid = false;
				}

				btnOk.IsEnabled = isValid;
			}
			catch (Exception)
			{
				btnOk.IsEnabled = false;
			}
		}

		private bool ValidatePassword(string password)
		{
			if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
				return false;

			bool hasUpperCase = Regex.IsMatch(password, "[A-ZА-Я]");
			bool hasLowerCase = Regex.IsMatch(password, "[a-zа-я]");
			bool hasNumbers = Regex.IsMatch(password, @"\d");
			bool hasSpecialChar = Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]");

			return hasUpperCase && hasLowerCase && hasNumbers && hasSpecialChar;
		}

		private void BtnOk_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (!IsValidEmail(txtEmail.Text))
				{
					MessageBox.Show("Введите корректный email адрес", "Ошибка",
								  MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}

				SaveToDatabase();

				string selectedRole = (cmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString();
				MessageBox.Show($"Регистрация {selectedRole.ToLower()} успешно завершена!", "Успех",
							  MessageBoxButton.OK, MessageBoxImage.Information);

				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
							  MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void SaveToDatabase()
		{
			using (SqlConnection connection = new SqlConnection(connectionString))
			{
				connection.Open();

				// Получаем ID направления
				int directionId = (cmbDirection.SelectedItem as Direction)?.Id ?? 0;

				// Получаем ID пола
				int genderId = (cmbGender.SelectedItem as Gender)?.Id ?? 0;

				// Получаем пароль в зависимости от режима отображения
				string password = txtPassword.Visibility == Visibility.Visible
					? txtPassword.Password
					: txtPasswordVisible.Text;

				// Получаем Id из текстового поля
				int id = int.Parse(txtIdNumber.Text);

				string selectedRole = (cmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString();

				if (selectedRole == "Модератор")
				{
					SaveModerator(connection, id, directionId, genderId, password);
				}
				else // Жюри
				{
					SaveJury(connection, id, directionId, genderId, password);
				}
			}
		}

		private void SaveJury(SqlConnection connection, int id, int directionId, int genderId, string password)
		{
			string query = @"
                INSERT INTO Zhuri (Id, FIO, Pochta, Telefon, Id_napravleniya, Parol, Foto, Id_pola, Data_Rozhdeniya)
                VALUES (@Id, @FIO, @Pochta, @Telefon, @Id_napravleniya, @Parol, @Foto, @Id_pola, @Data_Rozhdeniya)";

			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@Id", id);
				command.Parameters.AddWithValue("@FIO", txtFullName.Text.Trim());
				command.Parameters.AddWithValue("@Pochta", txtEmail.Text.Trim());
				command.Parameters.AddWithValue("@Telefon", txtPhone.Text.Trim());
				command.Parameters.AddWithValue("@Id_napravleniya", directionId);
				command.Parameters.AddWithValue("@Parol", password);
				command.Parameters.AddWithValue("@Foto", string.IsNullOrEmpty(txtPhotoPath.Text) ? DBNull.Value : (object)txtPhotoPath.Text);
				command.Parameters.AddWithValue("@Id_pola", genderId);
				command.Parameters.AddWithValue("@Data_Rozhdeniya", DateTime.Now);

				int result = command.ExecuteNonQuery();

				if (result > 0 && chkAttachToEvent.IsChecked == true && cmbEvent.SelectedItem != null)
				{
					int eventId = (cmbEvent.SelectedItem as Event)?.Id ?? 0;
					SaveEventRelation(id, eventId, "zhuri");
				}
			}
		}

		private void SaveModerator(SqlConnection connection, int id, int directionId, int genderId, string password)
		{
			// Предполагаемая структура таблицы Moderatori (адаптируйте под вашу структуру)
			string query = @"
                INSERT INTO Moderatori (Id, FIO, Pochta, Telefon, Id_napravleniya, Parol, Foto, Id_pola, Data_Rozhdeniya)
                VALUES (@Id, @FIO, @Pochta, @Telefon, @Id_napravleniya, @Parol, @Foto, @Id_pola, @Data_Rozhdeniya)";

			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@Id", id);
				command.Parameters.AddWithValue("@FIO", txtFullName.Text.Trim());
				command.Parameters.AddWithValue("@Pochta", txtEmail.Text.Trim());
				command.Parameters.AddWithValue("@Telefon", txtPhone.Text.Trim());
				command.Parameters.AddWithValue("@Id_napravleniya", directionId);
				command.Parameters.AddWithValue("@Parol", password);
				command.Parameters.AddWithValue("@Foto", string.IsNullOrEmpty(txtPhotoPath.Text) ? DBNull.Value : (object)txtPhotoPath.Text);
				command.Parameters.AddWithValue("@Id_pola", genderId);
				command.Parameters.AddWithValue("@Data_Rozhdeniya", DateTime.Now);

				int result = command.ExecuteNonQuery();

				if (result > 0 && chkAttachToEvent.IsChecked == true && cmbEvent.SelectedItem != null)
				{
					int eventId = (cmbEvent.SelectedItem as Event)?.Id ?? 0;
					SaveEventRelation(id, eventId, "moderator");
				}
			}
		}

		private void SaveEventRelation(int userId, int eventId, string userType)
		{
			try
			{
				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();

					string insertRelationQuery = "";

					if (userType == "jury")
					{
						insertRelationQuery = @"
                            INSERT INTO Zhuri_Meropriyatiya (Id_zhuri, Id_meropriyatiya)
                            VALUES (@Id_user, @Id_meropriyatiya)";
					}
					else // moderator
					{
						// Предполагаемая таблица для связи модераторов с мероприятиями
						insertRelationQuery = @"
                            INSERT INTO Moderatori_Meropriyatiya (Id_moderatora, Id_meropriyatiya)
                            VALUES (@Id_user, @Id_meropriyatiya)";
					}

					using (SqlCommand insertRelationCommand = new SqlCommand(insertRelationQuery, connection))
					{
						insertRelationCommand.Parameters.AddWithValue("@Id_user", userId);
						insertRelationCommand.Parameters.AddWithValue("@Id_meropriyatiya", eventId);
						insertRelationCommand.ExecuteNonQuery();
					}
				}
			}
			catch (Exception ex)
			{
				// Не критичная ошибка - основная запись сохранена
				System.Diagnostics.Debug.WriteLine($"Ошибка сохранения связи: {ex.Message}");
			}
		}

		private bool IsValidEmail(string email)
		{
			try
			{
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address == email;
			}
			catch
			{
				return false;
			}
		}

		private void BtnCancel_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}
	}
}