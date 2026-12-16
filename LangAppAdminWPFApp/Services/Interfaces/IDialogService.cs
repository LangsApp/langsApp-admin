using LangApp.Admin.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.Admin.WPF.Services.Interfaces
{
    public interface IDialogService
    {
        bool OpenAddCategoryDialog();
        void OpenAddLanguageDialog();
        void OpenAddStageDialog();
        void OpenAddWordDialog();
        void OpenEditCategoryDialog(Category selectedCategory);
        void OpenEditLanguageDialog(Language selectedLanguage);
        void OpenEditStageDialog(Stage selectedStage);
        void OpenEditTranslateDialog(Translate selectedTranslate);
        void OpenEditWordDialog(BaseWord selectedWord);
        bool ConfirmAction(string message, string objToDelete, string title);
        void ShowError(string message, string title);
        void ShowInformation(string message, string title);
    }
}
