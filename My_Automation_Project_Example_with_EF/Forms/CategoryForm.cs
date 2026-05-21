using System.Windows.Forms;
using My_Automation_Project_Example_with_EF.Models;
using My_Automation_Project_Example_with_EF.Services;

namespace My_Automation_Project_Example_with_EF.Forms
{
    public class CategoryForm : EntityManagementFormBase
    {
        private readonly AutomationRepository _repository;

        public CategoryForm()
            : base("Category Form")
        {
            _repository = new AutomationRepository();
            ListEntities();
        }

        protected override void BuildFields()
        {
            AddInputField("Category_Id", "Category Id");
            AddInputField("Category_Name", "Category Name");
        }

        protected override void AddEntity()
        {
            _repository.AddCategory(new Category
            {
                Category_Id = ReadInt("Category_Id"),
                Category_Name = ReadRequiredText("Category_Name")
            });

            ListEntities();
            ClearInputs();
            ShowInfo("Kategori kaydi basariyla eklendi.");
        }

        protected override void UpdateEntity()
        {
            _repository.UpdateCategory(new Category
            {
                Category_Id = ReadInt("Category_Id"),
                Category_Name = ReadRequiredText("Category_Name")
            });

            ListEntities();
            ShowInfo("Kategori kaydi basariyla guncellendi.");
        }

        protected override void DeleteEntity()
        {
            var categoryId = ReadInt("Category_Id");
            var deleteResult = MessageBox.Show("Kategori kaydini silmek istiyor musunuz?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (deleteResult != DialogResult.Yes)
            {
                return;
            }

            _repository.DeleteCategory(categoryId);
            ListEntities();
            ClearInputs();
            ShowInfo("Kategori kaydi basariyla silindi.");
        }

        protected override void ListEntities()
        {
            BindData(_repository.GetCategories());
            ShowInfo("Kategori listesi guncellendi.");
        }
    }
}
