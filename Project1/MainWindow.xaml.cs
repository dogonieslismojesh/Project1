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

namespace Project1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            main = groupAdvice;
            GenerateCards(groupAdvice);
        }

        List<Dictionary<string, string>> groupAdvice = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
            {
                {"id", "1"},
                {"title", "Будьте вовлечены в обсуждение"},
                {"text", "Участвуйте в разговоре, задавайте вопросы и выражайте свою точку зрения"},
                {"group", "Группа"},
                {"image_path", "Advice_1"}
            },
            new Dictionary<string, string>
            {
                {"id", "2"},
                {"title", "Следите за невербальными сигналами"},
                {"text", "Обращайте внимание на жесты и мимику других участников группы"},
                {"group", "Группа"},
                {"image_path", "Advice_2"}
            },
            new Dictionary<string, string>
            {
                {"id", "3"},
                {"title", "Не перебивайте говорящего"},
                {"text", "Дождитесь окончания фразы, прежде чем высказывать своё мнение"},
                {"group", "Группа"},
                {"image_path", "Advice_3"}
            },
            new Dictionary<string, string>
            {
                {"id", "4"},
                {"title", "Поддерживайте баланс"},
                {"text", "Не доминируйте в разговоре, дайте возможность высказаться другим"},
                {"group", "Группа"},
                {"image_path", "Advice_4"}
            },
            new Dictionary<string, string>
            {
                {"id", "5"},
                {"title", "Используйте имена"},
                {"text", "Обращайтесь к собеседникам по имени — это создаёт доверительную атмосферу"},
                {"group", "Группа"},
                {"image_path", "Advice_5"}
            }
        };
        List<Dictionary<string, string>> politenessAdvice = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
            {
                {"id", "6"},
                {"title", "Говорите «пожалуйста» и «спасибо»"},
                {"text", "Эти простые слова делают общение более приятным и уважительным"},
                {"group", "Вежливость"},
                {"image_path", "Advice_6"}
            },
            new Dictionary<string, string>
            {
                {"id", "7"},
                {"title", "Избегайте резких формулировок"},
                {"text", "Заменяйте «ты неправ» на «я вижу это иначе»"},
                {"group", "Вежливость"},
                {"image_path", "Advice_7"}
            },
            new Dictionary<string, string>
            {
                {"id", "8"},
                {"title", "Уважайте личное пространство"},
                {"text", "Не вмешивайтесь в чужие дела без разрешения"},
                {"group", "Вежливость"},
                {"image_path", "Advice_8"}
            },
            new Dictionary<string, string>
            {
                {"id", "9"},
                {"title", "Не спорьте ради спора"},
                {"text", "Цель общения — понимание, а не победа в дискуссии"},
                {"group", "Вежливость"},
                {"image_path", "Advice_9"}
            },
            new Dictionary<string, string>
            {
                {"id", "10"},
                {"title", "Будьте терпеливы"},
                {"text", "Дайте собеседнику время сформулировать мысль, не торопите его"},
                {"group", "Вежливость"},
                {"image_path", "Advice_10"}
            }
        };
        List<Dictionary<string, string>> listenerAdvice = new List<Dictionary<string, string>>
        {
            new Dictionary<string, string>
            {
                {"id", "11"},
                {"title", "Смотрите в глаза"},
                {"text", "Это показывает вашу заинтересованность и уважение к собеседнику"},
                {"group", "Слушатель"},
                {"image_path", "Advice_11"}
            },
            new Dictionary<string, string>
            {
                {"id", "12"},
                {"title", "Не отвлекайтесь"},
                {"text", "Отложите телефон и сосредоточьтесь на разговоре"},
                {"group", "Слушатель"},
                {"image_path", "Advice_12"}
            },
            new Dictionary<string, string>
            {
                {"id", "13"},
                {"title", "Повторяйте суть"},
                {"text", "Кратко перефразируйте сказанное — это подтверждает понимание"},
                {"group", "Слушатель"},
                {"image_path", "Advice_13"}
            },
            new Dictionary<string, string>
            {
                {"id", "14"},
                {"title", "Задавайте уточняющие вопросы"},
                {"text", "Это помогает глубже понять позицию собеседника"},
                {"group", "Слушатель"},
                {"image_path", "Advice_14"}
            },
            new Dictionary<string, string>
            {
                {"id", "15"},
                {"title", "Не судите заранее"},
                {"text", "Слушайте с открытым умом, без предвзятости"},
                {"group", "Слушатель"},
                {"image_path", "Advice_15"}
            }
        };

        List<Dictionary<string, string>> main = new List<Dictionary<string, string>>();




        public void advice1(object sender, RoutedEventArgs e) 
        {
            main = groupAdvice;
            GenerateCards(groupAdvice);
        }
        public void advice2(object sender, RoutedEventArgs e)
        {
            main = politenessAdvice;
            GenerateCards(politenessAdvice);
        }
        public void advice3(object sender, RoutedEventArgs e)
        {
            main = listenerAdvice;
            GenerateCards(listenerAdvice);
        }

        public void search(object sender, RoutedEventArgs e)
        {
            List<Dictionary<string, string>> second = new List<Dictionary<string, string>>();
            foreach(var advice in main)
            {
                if (advice["title"].ToUpper().Contains(find.Text.ToUpper()))
                {
                    second.Add(advice);
                }
                else if (advice["text"].ToUpper().Contains(find.Text.ToUpper()))
                {
                    second.Add(advice);
                }
            }
            GenerateCards(second.Count == 0? main:second);
        }

        private async void GenerateCards(List<Dictionary<string, string>> data)
        {

           // var data = await SupabaseHelper.GetNewTasksToCheck();

            DataPanel.Children.Clear();
            foreach (var task in data)
            {
                // Безопасное чтение данных
                string title = $"{task["title"]}";
                string text = $"{task["text"]}";
                

                

                // Содержимое карточки
                StackPanel content = new();
                content.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.Bold, FontSize = 22, Margin = new Thickness(0, 0, 0, 4) });
                content.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 4) });
                
                

               
                

                // Обёртка Border
                Border border = new()
                {
                    Child = content,
                    Background = Brushes.White,
                    BorderBrush = Brushes.LightGray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 5, 0, 5)
                };

                // Добавляем ПОСЛЕ существующего заголовка
                DataPanel.Children.Add(border);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}