using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure;

public class Genre
{
	
	public int GenreId { get; set; }
	public string Name { get; set; }
}