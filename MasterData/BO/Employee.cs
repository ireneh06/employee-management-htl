using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BO;
[Table(nameof(Employee))]
public class Employee { 
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter lastname,"), MaxLength(50)] 
    public string Lastname { get; set; } = null!; 

    [Required(ErrorMessage = "Please enter firstname,"), MaxLength(50)]
    public string Firstname { get; set; } = null!;

    [Required]
    public DateTime BirhtDate { get; set; }

    [Required, EmailAddress, MaxLength(50)]
    public string EMail { get; set; } = null!;

    [Required, Phone(ErrorMessage = "Please enter valid phone number."), MaxLength(50)]
    public string MobilePhone { get; set; } = null!;

    [MaxLength(50)]
    public string? Comment { get; set; }

    [Required]
    public bool IsActive { get; set; }

    #region Members not mapped to the database 
    //Calculated property (no setter, i.e. in RAM only) berechnetes Attribut kein setter
    //werden nicht in database gespeichert, da kein setter
    public string FullName { get => $"{Lastname} {Firstname}, {EMail}"; }

    //public void Dispose()
    //{
    //    throw new NotImplementedException();
    //}

    //Methods are not mapped to the database!
    public override string ToString()
    {
        return "#" + this.Id + ": " + this.FullName;
    }
    #endregion
}
