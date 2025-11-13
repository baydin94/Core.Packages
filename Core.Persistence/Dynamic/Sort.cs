namespace Core.Persistence.Dynamic;

public class Sort
{
    public string Field { get; set; } = string.Empty;  //Hangi alana uygulayacam bunu
    public string Dir { get; set; } = string.Empty; //Hangi yönde ? ASC mi DESC mi Direction'ının kısaltması yoğun bir şekilde böyle kısaltılarak Dir şeklinde kullanılır

    public Sort(string field, string dir)
    {
        Field = field;
        Dir = dir;
    }

}
