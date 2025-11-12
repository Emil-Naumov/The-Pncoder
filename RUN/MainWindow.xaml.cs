using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RUN
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void SB_Click(object sender, RoutedEventArgs e)
        {
            int i, n;
            FileStream fs = new FileStream(Edit.Text, FileMode.Open, FileAccess.ReadWrite);
            n = (int)fs.Length;
            byte[] m = new byte[n];
            fs.Read(m, 0, n);
            {
                for (i = 0; i <= n - 1; ++i)
                {
                    m[i] = (byte)~m[i];
                }
                fs.Seek(0, SeekOrigin.Begin);
                fs.Write(m, 0, n);
                fs.Close();
                MessageBox.Show("Готово", "Шифрация");
            }
        }
    }
}
