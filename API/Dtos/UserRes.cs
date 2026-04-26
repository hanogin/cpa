


namespace Api.Dtos
{
    public class UserRes
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int UserRoleId { get; set; }

        /// <summary>
        /// This is the master id of the CLient
        /// </summary>
        public Guid ClientMasterId { get; set; }
        public string AmazonS3AccessKey { get; set; }
        public string AmazonS3SecreetKeyId { get; set; }
    }
}
