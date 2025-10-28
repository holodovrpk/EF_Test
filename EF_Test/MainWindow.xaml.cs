using EF_Test.Data;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EF_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        CollegeContext database = new CollegeContext();
        public ObservableCollection<Student> students { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            students = new ObservableCollection<Student>(database.Students.ToList()); 

            StudentGrid.ItemsSource = students;
        }

        private void ReloadStudents()
        {
            students.Clear();
            foreach (var s in database.Students.ToList())
                students.Add(s);
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            database.SaveChanges();
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (StudentGrid.SelectedItem is Student s)
            {
                database.Students.Remove(s);
                database.SaveChanges();        // Сохраняем в БД
                ReloadStudents();
               // students.Remove(s);            // Удаляем из коллекции → обновляет UI
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var student = new Student
            {
                Name = "Вася",
                Phone = "7777777",
                Year = 1982,
                GroupId = 1
            };

            database.Students.Add(student);
            database.SaveChanges();

            // Добавляем тот же объект в коллекцию — UI обновится автоматически
            //students.Add(student);
            ReloadStudents();


        }
    }
}