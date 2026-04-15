using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication2;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    private void Button_Click_SaveData(object sender, RoutedEventArgs e)
    {
        ErrorResultFirstName.Text = string.Empty;
        ErrorResultLastName.Text = string.Empty;
        ErrorResultPatronymic.Text = string.Empty;
        if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
        {
            ErrorResultFirstName.Text = "Некорректное имя";
            return;
        }
        if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            ErrorResultLastName.Text = "Некорректная фамилия";
            return;
        }
        var patronymic = PatronymicTextBox.Text.Trim();
        if (PatronymicTextBox.Text == string.Empty || patronymic.Length > 0)
        {
            var person = new Person
            {
                FirstName = FirstNameTextBox.Text,
                LastName = LastNameTextBox.Text,
                Patronymic = PatronymicTextBox.Text,
            };
            File.WriteAllText("C:\\Users\\artem\\Desktop\\person.txt", JsonSerializer.Serialize(person));
            //Сохраняю данные
        }
        else if (patronymic == string.Empty)
        {
            ErrorResultPatronymic.Text = "Некорректное отчество";
            return;
        }
    }
}