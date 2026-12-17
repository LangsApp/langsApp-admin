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
    /// Interaction logic for AddCategoryWindow.xaml
    /// </summary>
    public partial class AddCategoryWindow : Window
    {
        public AddCategoryWindow(AddCategoryWindowViewModel addCategoryWindowViewModel)
        {
            InitializeComponent();
            DataContext = addCategoryWindowViewModel;
            addCategoryWindowViewModel.CloseAddCategoryWindowRequested += OnCloseAddCategoryWindowRequested;
            addCategoryWindowViewModel.CategoryAddedSuccessfully += OnCategoryAddedSuccessfully;
        }

        private void OnCloseAddCategoryWindowRequested(object? sender, EventArgs e)
        {
            Close();
        }

        private void OnCategoryAddedSuccessfully(object? sender, EventArgs e)
        {
            DialogResult = true;
        }
    }
}
