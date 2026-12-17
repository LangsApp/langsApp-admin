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
    /// Interaction logic for AddStageWindow.xaml
    /// </summary>
    public partial class AddStageWindow : Window
    {
        public AddStageWindow(AddStageWindowViewModel addStageWindowViewModel)
        {
            InitializeComponent();
            DataContext = addStageWindowViewModel;
            addStageWindowViewModel.CloseAddStageWindowRequested += OnCloseAddStageWindowRequested;
            addStageWindowViewModel.StageAddedSuccessfully += OnStageAddedSuccessfully;
        }

        private void OnCloseAddStageWindowRequested(object? sender, EventArgs e)
        {
            Close();
        }

        private void OnStageAddedSuccessfully(object? sender, EventArgs e)
        {
            DialogResult = true;
        }
    }
}
