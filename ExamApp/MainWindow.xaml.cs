using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.ObjectModel;

namespace ExamApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random random = new Random();
        State state = new State();
        int outMins = 60;
        DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Send);
        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Tick;
            timer.Start();
            actName.Content = state.hours;
        }
        private void Tick(object sender, EventArgs e)
        {
            string error = state.Event();
            if (error == null)
            {
                if (state.curr == Actions.UVirradiation)
                {
                    state.ppm += random.Next(20, 41);
                }
                --outMins;
                if (state.curr == Actions.UVirradiation && state.ppm >= 1200)
                {
                    Save();
                    state.Break();
                }
                if (outMins <= 0) NextHour();
                else Update();
            }
            else
            {
                Save();
                state.Break();
                state.PushData(error, 60-outMins, 0.0);
            }
        }
        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            TableWindow tableWindow = new TableWindow();
            tableWindow.Show();
        }
        void NextHour()
        {
            Save();
            outMins = 60;
            state.UpdHours();
            Update();
        }
        void Save()
        {
            if (state.curr == Actions.Break) return;
            double v = state.curr == Actions.UVirradiation
                ? random.Next(5, 21) / 10.0
                : random.Next(3, 21) / 100.0;

            state.PushData(state.curr.ToString(), 60 - outMins, v);
        }
        void Update()
        {
            MinutesLabel.Content = outMins.ToString();
            actName.Content = state.hours;

            if (state.curr == Actions.UVirradiation)
                ActionName.Content = "УФ облучение";
            else if (state.curr == Actions.IRirradiation)
                ActionName.Content = "ИК обогрев";
            else
                ActionName.Content = "Перерыв";
        }
    }
}
