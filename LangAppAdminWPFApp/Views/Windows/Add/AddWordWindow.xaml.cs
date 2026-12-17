using LangApp.Admin.WPF.ViewModels.PagesViewModels;
using LangApp.Admin.WPF.ViewModels.WindowsViewModels.Add;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LangApp.Admin.WPF.Views.Windows
{
    /// <summary>
    /// Interaction logic for AddWordWindow.xaml
    /// </summary>
    public partial class AddWordWindow : Window
    {
        public AddWordWindow(AddWordWindowViewModel addWordWindowViewModel)
        {
            InitializeComponent();
            DataContext = addWordWindowViewModel;
            addWordWindowViewModel.CloseAddWordWindowRequested += OnCloseAddWordWindowRequested;
            addWordWindowViewModel.WordsAddedSuccessfully += OnWordsAddedSuccessfully;
        }

        private void OnCloseAddWordWindowRequested(object? sender, EventArgs e)
        {
            Close();
        }

        private async void CategoriesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is AddWordWindowViewModel viewModel)
            {
                await viewModel.LoadCategoriesAsync();
            }
        }

        private void OnWordsAddedSuccessfully(object? sender, EventArgs e)
        {
            DialogResult = true;
        }
    }
}
