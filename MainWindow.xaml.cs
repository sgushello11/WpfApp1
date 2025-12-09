using System;
using System.IO;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            textblock.Text = ReadTextFile("word.txt");
        }

        public string ReadTextFile(string filename)
        {
            if (!File.Exists(filename))
                return $"Файл {filename} не найден";

            return File.ReadAllText(filename);
        }
    }
}