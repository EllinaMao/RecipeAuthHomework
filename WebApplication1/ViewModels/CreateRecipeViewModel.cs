using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class CreateRecipeViewModel
    {
        [Required(ErrorMessage = "Название рецепта обязательно")]
        [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Описание рецепта обязательно")]
        [StringLength(5000, ErrorMessage = "Описание не должно превышать 5000 символов")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Выберите видимость рецепта")]
        public int RecipeVisibilityId { get; set; }
    }
}
