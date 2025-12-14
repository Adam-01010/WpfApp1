using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class Autorization : Window
    {
        private BitmapImage canSeeImage = new BitmapImage(new Uri("pack://application:,,,/Resources/CanSee.png"));
        private BitmapImage canTSeeImage = new BitmapImage(new Uri("pack://application:,,,/Resources/CantSee.png"));

        public Autorization()
        {
            InitializeComponent();
            ((Image)PasswordVisibilityContainer.Child).Source = canSeeImage;
        }

        private void ChangeImage(object sender, MouseButtonEventArgs e)
        {
            var currentImage = ((Image)PasswordVisibilityContainer.Child).Source as BitmapImage;


            if (passwordBox.Visibility == Visibility.Visible && currentImage.UriSource.AbsolutePath.Contains("CanSee"))
            {
                passwordBox.Visibility = Visibility.Collapsed;
                passwordTextBox.Visibility = Visibility.Visible;
                passwordTextBox.Text = passwordBox.Password;
                ((Image)PasswordVisibilityContainer.Child).Source = canTSeeImage;
            }
            else if (passwordBox.Visibility == Visibility.Collapsed && !currentImage.UriSource.AbsolutePath.Contains("CanSee"))
            {
                passwordBox.Visibility = Visibility.Visible;
                passwordTextBox.Visibility = Visibility.Collapsed;
                passwordBox.Password = passwordTextBox.Text;
                ((Image)PasswordVisibilityContainer.Child).Source = canSeeImage;
            }

        }

        private void CreateAkk_Btn(object sender, RoutedEventArgs e)
        {
            Window mw = new MainWindow();
            mw.Show();
        }

        private void EmailTextBox_Changed(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(EmailData.Text))
            {
                passwordBox.Visibility = Visibility.Visible;
                passwordTextBox.Visibility = Visibility.Collapsed;

                passwordBox.IsEnabled = false;

                TogglePasswordVisibilityIcon.IsEnabled = false;

                ((Image)PasswordVisibilityContainer.Child).Source = canSeeImage;
            }
            else if (!string.IsNullOrEmpty(EmailData.Text))
            {
                passwordBox.IsEnabled = true;
                passwordTextBox.IsEnabled = true;
                TogglePasswordVisibilityIcon.IsEnabled = true;
            }

        }

        private void OnPasswordLostFocus(object sender, RoutedEventArgs e)
        {

            if (!string.IsNullOrEmpty(passwordBox.Password))
            {
                TogglePasswordVisibilityIcon.IsEnabled = true;
                TogglePasswordVisibilityIcon.Visibility = Visibility.Visible;
            }
            else 
            {
                TogglePasswordVisibilityIcon.Visibility = Visibility.Collapsed;
                TogglePasswordVisibilityIcon.IsEnabled = false;
            }
        }

        private void passwordTextBox_Handler(object sender, TextChangedEventArgs e)
        {
            if (TogglePasswordVisibilityIcon == null) return;

            if (string.IsNullOrEmpty(passwordTextBox.Text))
            {
                TogglePasswordVisibilityIcon.IsEnabled = false;
                TogglePasswordVisibilityIcon.Visibility = Visibility.Collapsed;
            }
            else
            {
                TogglePasswordVisibilityIcon.Visibility = Visibility.Visible;
                TogglePasswordVisibilityIcon.IsEnabled = true;
            }
        }
    }
}
