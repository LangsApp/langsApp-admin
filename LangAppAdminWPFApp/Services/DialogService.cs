using LangApp.Admin.WPF.Models;
using LangApp.Admin.WPF.Services.Interfaces;
using LangApp.Admin.WPF.Views.Windows;
using LangApp.Admin.WPF.Views.Windows.Edit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LangApp.Admin.WPF.Services
{
    public class DialogService : IDialogService
    {
        private readonly IWindowFactory _windowFactory;

        public DialogService(IWindowFactory windowFactory)
        {
            _windowFactory = windowFactory;
        }

        public bool OpenAddCategoryDialog()
        {
            AddCategoryWindow window = _windowFactory.Create<AddCategoryWindow>();
            return window.ShowDialog() == true;
        }

        public bool OpenAddLanguageDialog()
        {
            AddLanguageWindow window = _windowFactory.Create<AddLanguageWindow>();
            return window.ShowDialog() == true;
        }
        public bool OpenAddStageDialog()
        {
            AddStageWindow window = _windowFactory.Create<AddStageWindow>();
            return window.ShowDialog() == true;
        }

        public bool OpenAddWordDialog()
        {
            AddWordWindow window = _windowFactory.Create<AddWordWindow>();
            return window.ShowDialog() == true;
        }
        
        public void OpenEditCategoryDialog(Category selectedCategory)
        {
            EditCategoryWindow window = _windowFactory.Create<EditCategoryWindow>(selectedCategory);
            window.ShowDialog();
        }
        public void OpenEditLanguageDialog(Language selectedLanguage)
        {
            EditLanguageWindow window = _windowFactory.Create<EditLanguageWindow>(selectedLanguage);
            window.ShowDialog();
        }
        public void OpenEditStageDialog(Stage selectedStage)
        {
            EditStageWindow window = _windowFactory.Create<EditStageWindow>(selectedStage);
            window.ShowDialog();
        }

        public void OpenEditTranslateDialog(Translate selectedTranslate)
        {
            EditTranslateWindow window = _windowFactory.Create<EditTranslateWindow>(selectedTranslate);
            window.ShowDialog();
        }
        public void OpenEditWordDialog(BaseWord selectedWord)
        {
            EditWordWindow window = _windowFactory.Create<EditWordWindow>(selectedWord);
            window.ShowDialog();
        }
        public bool ConfirmAction(string message, string objToDelete, string title)
        {
            var result = MessageBox.Show($"{message} {objToDelete}?",
                $"{title}",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if(result == MessageBoxResult.Yes)
            {
                return true;
            }
            return false;
        }

        public void ShowError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public void ShowInformation(string message, string title)
        {
            MessageBox.Show(
                message,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
