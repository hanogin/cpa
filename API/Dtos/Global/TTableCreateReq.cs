


using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Global
{
    public class TTableCreateReq
    {
        [Required]
        public string Descr { get; set; }

        [Required]
        public string Table { get; set; }
    }
}
