


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Global
{
    public class TTableUpdateReq
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Descr { get; set; }

        [Required]
        public string Table { get; set; }

    }
}
