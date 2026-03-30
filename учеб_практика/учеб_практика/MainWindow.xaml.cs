using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows.Controls.Primitives;

namespace учеб_практика
{
	public partial class MainWindow : Window
	{
		private string connectionString = "Data Source=WIN-6JHIV1K4MGC;Initial Catalog=учеб_практика;Integrated Security=True";
		private List<Meropriyatiya> allEvents = new List<Meropriyatiya>();

		public MainWindow()
		{
			InitializeComponent();
			LoadEvents();
		}

		private void LoadEvents()
		{
			try
			{
				allEvents = new List<Meropriyatiya>();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					connection.Open();

					string query = @"
                SELECT 
                    Id,
                    Logotip, 
                    Nazvaniye, 
                    Napravleniye, 
                    Data 
                FROM Meropriyatiya";

					using (SqlCommand command = new SqlCommand(query, connection))
					{
						using (SqlDataReader reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								Meropriyatiya eventItem = new Meropriyatiya();

								// Загружаем ID
								eventItem.Id = reader.IsDBNull(reader.GetOrdinal("Id"))
									? 0
									: Convert.ToInt32(reader["Id"]);

								eventItem.Nazvaniye = reader.IsDBNull(reader.GetOrdinal("Nazvaniye"))
									? string.Empty
									: reader["Nazvaniye"].ToString();

								eventItem.Napravleniye = reader.IsDBNull(reader.GetOrdinal("Napravleniye"))
									? string.Empty
									: reader["Napravleniye"].ToString();

								eventItem.Data = reader.IsDBNull(reader.GetOrdinal("Data"))
									? DateTime.MinValue
									: Convert.ToDateTime(reader["Data"]);

								allEvents.Add(eventItem);
							}
						}
					}
				}

				ApplyFilters();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Ошибка при загрузке данных: {ex.Message}");
			}
		}

		private void ApplyFilters()
		{
			try
			{
				if (allEvents == null || lvEvents == null)
					return;

				var filteredEvents = allEvents.AsEnumerable();

				// Фильтр по направлению
				if (cmbDirection?.SelectedItem is ComboBoxItem selectedDirection)
				{
					string direction = selectedDirection.Content?.ToString();
					if (!string.IsNullOrEmpty(direction) && direction != "Все направления")
					{
						filteredEvents = filteredEvents.Where(e => e.Napravleniye == direction);
					}
				}

				// Фильтр по дате
				if (dpEventDate?.SelectedDate.HasValue == true)
				{
					DateTime selectedDate = dpEventDate.SelectedDate.Value;
					filteredEvents = filteredEvents.Where(e => e.Data.Date == selectedDate.Date);
				}

				// Применяем фильтрацию к ListView
				lvEvents.ItemsSource = filteredEvents.ToList();
				UpdateStatusBar(filteredEvents.Count());
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Ошибка при фильтрации: {ex.Message}");
			}
		}

		private void UpdateStatusBar(int eventCount)
		{
			try
			{
				if (statusBar?.Items.Count > 1 && statusBar.Items[1] is StatusBarItem statusItem)
				{
					statusItem.Content = $"Всего мероприятий: {eventCount}";
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Ошибка обновления статусбара: {ex.Message}");
			}
		}

		private void cmbDirection_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			ApplyFilters();
		}

		private void dpEventDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
		{
			ApplyFilters();
		}

		private void btnResetFilters_Click(object sender, RoutedEventArgs e)
		{
			cmbDirection.SelectedIndex = 0;
			dpEventDate.SelectedDate = null;
			ApplyFilters();
		}

		private void btnLogin_Click(object sender, RoutedEventArgs e)
		{
			LoginWindow loginWindow = new LoginWindow();
			loginWindow.Owner = this;

			// Скрываем главное окно вместо закрытия
			this.Hide();

			bool? result = loginWindow.ShowDialog();

			// Если авторизация не удалась или окно закрыто - показываем главное окно снова
			if (result != true)
			{
				this.Show();
			}
		}

		private void BtnEventEnter_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button button && button.Tag != null)
			{
				int eventId = Convert.ToInt32(button.Tag);
				// Здесь можно добавить логику перехода к конкретному мероприятию
			}
		}
	}

	public class Meropriyatiya
	{
		public string Logotip { get; set; }
		public string Nazvaniye { get; set; }
		public string Napravleniye { get; set; }
		public DateTime Data { get; set; }
		public int Id { get; set; }

		public ImageSource LogoImage
		{
			get
			{
				return LoadLogoImage();
			}
		}

		private BitmapImage LoadLogoImage()
		{
			try
			{
				// Пробуем загрузить через относительный путь (как для организаторов)
				string imagePath = $"/Events/{Id}.jpeg";
				var uri = new Uri(imagePath, UriKind.Relative);
				var bitmap = new BitmapImage(uri);

				return bitmap;
			}
			catch
			{
				// При любой ошибке - заглушка, без сообщений
				return CreatePlaceholderImage();
			}
		}

		private BitmapImage CreatePlaceholderImage()
		{
			try
			{
				// Создаем цветную заглушку с ID мероприятия
				var colors = new[] {
					Color.FromRgb(255, 200, 200), // светло-красный
                    Color.FromRgb(200, 255, 200), // светло-зеленый
                    Color.FromRgb(200, 200, 255), // светло-синий
                    Color.FromRgb(255, 255, 200), // светло-желтый
                    Color.FromRgb(255, 200, 255)  // светло-фиолетовый
                };

				var color = colors[Id % colors.Length];

				var drawingVisual = new DrawingVisual();
				using (var drawingContext = drawingVisual.RenderOpen())
				{
					// Фон
					drawingContext.DrawRectangle(
						new SolidColorBrush(color),
						new Pen(Brushes.Gray, 1),
						new Rect(0, 0, 100, 60));

					// Текст с ID
					var text = new FormattedText(
						$"ID: {Id}",
						System.Globalization.CultureInfo.CurrentCulture,
						FlowDirection.LeftToRight,
						new Typeface("Arial"),
						10,
						Brushes.Black,
						1.0);

					drawingContext.DrawText(text, new Point(35, 20));

					// Текст "No Logo"
					var noLogoText = new FormattedText(
						"No Logo",
						System.Globalization.CultureInfo.CurrentCulture,
						FlowDirection.LeftToRight,
						new Typeface("Arial"),
						8,
						Brushes.DarkGray,
						1.0);

					drawingContext.DrawText(noLogoText, new Point(30, 35));
				}

				var renderBitmap = new RenderTargetBitmap(100, 60, 96, 96, PixelFormats.Pbgra32);
				renderBitmap.Render(drawingVisual);

				// Конвертируем RenderTargetBitmap в BitmapImage
				var bitmapImage = new BitmapImage();
				var encoder = new PngBitmapEncoder();
				encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

				using (var stream = new System.IO.MemoryStream())
				{
					encoder.Save(stream);
					stream.Seek(0, System.IO.SeekOrigin.Begin);

					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.StreamSource = stream;
					bitmapImage.EndInit();
				}

				bitmapImage.Freeze();
				return bitmapImage;
			}
			catch
			{
				// Возвращаем пустой BitmapImage в крайнем случае
				return new BitmapImage();
			}
		}
	}
}