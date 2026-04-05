using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure;

[Table("media_types")]
public class MediaType
{
	public int MediaTypeId { get; set; }
	public required string Name { get; set; }

}