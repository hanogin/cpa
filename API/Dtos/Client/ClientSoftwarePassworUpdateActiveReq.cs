using System.ComponentModel.DataAnnotations;

namespace Api.Dtos.Client
{
    public partial class ClientSoftwarePassworUpdateActiveReq
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public int ClientSoftwarePasswordId { get; set; }

        /// <summary>
        /// its nullable for the Required attribute to take place
        /// </summary>
        [Required]
        public bool? IsActive { get; set; }
    }
}
