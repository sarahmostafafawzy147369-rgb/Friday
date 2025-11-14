using System.ComponentModel.DataAnnotations;

namespace Friday.Models
{
    public class User
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage ="User name not valide")]
        public string Name { get; set; }
        [Required(ErrorMessage = "User Password not valide")]

        public string Password { get; set; }
        [Required(ErrorMessage = "User Gender not valide")]

        public Gender gender { get; set; }
    }
    public enum Gender
    {
        Famale,
        Male
    }
    
       
}
