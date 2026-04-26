//using Amazon;
//using Amazon.Runtime;
//using Amazon.S3;
//using Amazon.S3.Model;
//using API.Dal.Context;
//using API.Dal.MnagmentContext;

//namespace API.Service
//{
//    public class AmazonS3Service
//    {
//        private IAmazonS3 _s3Client;
//        private string _bucketName;

//        private readonly CpaContext _context;
//        private readonly MnagmentContext _mnagmentContext;

//        public AmazonS3Service(
//        CpaContext context,
//        MnagmentContext mnagmentContext
//            )
//        {
//            _context = context;
//            _mnagmentContext = mnagmentContext;
//        }


//        public Dictionary<string, (string UniqueKey, string PreSignedUrl)> GeneratePreSignedUrls(List<string> originalFileNames, Guid clientMasterId)
//        {
//            SetCredentials(clientMasterId);

//            var preSignedUrls = new Dictionary<string, (string UniqueKey, string PreSignedUrl)>();

//            foreach (var originalFileName in originalFileNames)
//            {
//                // Generate a unique filename
//                string uniqueKey = Guid.NewGuid().ToString() + Path.GetExtension(originalFileName);

//                // Generate pre-signed URL for the unique filename
//                var request = new GetPreSignedUrlRequest
//                {
//                    BucketName = _bucketName,
//                    Key = uniqueKey,
//                    Verb = HttpVerb.PUT,
//                    Expires = DateTime.UtcNow.AddHours(1),
//                    Protocol = Protocol.HTTPS
//                };

//                var preSignedUrl = _s3Client.GetPreSignedURL(request);

//                // Add the original filename, unique key, and pre-signed URL to the dictionary
//                preSignedUrls.Add(originalFileName, (uniqueKey, preSignedUrl));

//                // Optionally, save the file metadata (including the original filename and unique key) to the database
//                // var fileMetadata = new FileMetadata
//                // {
//                //     OriginalFileName = originalFileName,
//                //     UniqueFileName = uniqueKey,
//                //     // Set other file metadata properties as needed
//                // };

//                // Save file metadata to the database (using Entity Framework or any other ORM)
//            }

//            return preSignedUrls;

//        }

//        private void SetCredentials(Guid clientMasterId)
//        {
//            // Get the client id
//            var clientS3Details = _mnagmentContext.ClientS3credentials.Where(x => x.ClientId == clientMasterId).First();

//            var awsCredentials = new BasicAWSCredentials(clientS3Details.AmazonS3accessKey, clientS3Details.AmazonS3secretAccessKey);
//            _s3Client = new AmazonS3Client(awsCredentials, RegionEndpoint.ILCentral1);
//            _bucketName = clientS3Details.AmazonS3bucketName;
//        }
//    }
//}
