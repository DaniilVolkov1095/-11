using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ПР__11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
       // Задача 1: Выполнить поиск по шаблону a[hce]b из строки ahb acb aeb aeeb adcb axeb
       // Напишите регулярное выражение, которое найдет строки ahb, acb, aeb.
       // Обработчик события решения "1 задания"
        private void btntask1_Click(object sender, RoutedEventArgs e)
        {
            // Исходная строка
            string input = "ahb acb aeb aeeb adcb axeb";
            // Регулярое выражение
            string pattern = @"a[hce]b";
            // Создаем объект Regex для работы с регулярными выражениями
            Regex regex = new Regex(pattern);
            // Выполняем поиск совпадений и сохраняем в коллекцию
            MatchCollection matchCollection = regex.Matches(input);
            // Очищаем список перед выводом
            lbreshtask1.Items.Clear();
            // Если нет совпадений
            if (matchCollection.Count == 0)
            {
                lbreshtask1.Items.Add("Совпадений нет");
            }

            for (int i=0;i<matchCollection.Count;i++)
            {
                lbreshtask1.Items.Add(matchCollection[i].Value);
                
            }
            
        }
        // Дана строка 'aa a1a a22a a333a a4444a a55555a aba aca'.
        // Напишите регулярное выражение, которое найдет строки, в которых по краям стоят буквы 'a', а между        
        // ними любое количество цифр(в том числе и ноль цифр, то есть строка 'aa').
        private void btntask2_Click(object sender, RoutedEventArgs e)
        {
            // Исходная строка 
            string input = "aa a1a a22a a333a a4444a a55555a aba aca";
            // Регулярное выражение 
            string pattern = @"a\d*a";
            // Создаем объект Regex для работы с регулярными выражениями
            Regex regex = new Regex(pattern);
            // Выполняем поиск совпадений и сохраняем их в коллекцию
            MatchCollection matchCollection = regex.Matches(input);
            // Очищаем список перед выводом
            lbreshtask2.Items.Clear();
            // Если нет совпадений
            if (matchCollection.Count == 0)
            {
                lbreshtask2.Items.Add("Совпадений нет");
            }
            for (int i = 0; i < matchCollection.Count; i++)
            {
                lbreshtask2.Items.Add(matchCollection[i].Value);

            }
        }
        // Обработчик события "Очистить результаты"
        private void btnClearResults_Click(object sender, RoutedEventArgs e)
        {
            lbreshtask1.Items.Clear();
            lbreshtask2.Items.Clear();
        }
        // Обработчик события "О программе"
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Автор: Волков Даниил Сергеевич \n Практическая работа №11 \n Написать регулярные выражения");
        }
        // Обработчик события "Выход"
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}