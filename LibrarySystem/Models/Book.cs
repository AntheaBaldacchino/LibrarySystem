using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; }

    [Required, StringLength(100)]
    public string Author { get; set; }

    public int Year { get; set; }

    [StringLength(50)]
    public string Genre { get; set; }


}
