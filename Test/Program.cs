using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using System.Net;
using System.Net.Mail;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            GetPreSignUrl();
            //EndEmail();
        }


        static void EndEmail()
        {

            // Gmail SMTP server details
            string smtpAddress = "smtp.gmail.com";
            int portNumber = 587;
            bool enableSSL = true;

            // Gmail credentials (replace with your own)
            string emailFrom = "ygn.cpa@gmail.com";
            string password = "qntysgbsbiunrswo";

            // Email details
            string emailTo = "ch.ginz@gmail.com";
            string subject = "Test Email";
            string body = "This is a test email sent from C#.";

            // Create and configure the SMTP client
            using (SmtpClient smtpClient = new SmtpClient(smtpAddress, portNumber))
            {
                smtpClient.EnableSsl = enableSSL;
                smtpClient.Credentials = new NetworkCredential(emailFrom, password);

                // Create the email message
                using (MailMessage mailMessage = new MailMessage(emailFrom, emailTo))
                {
                    mailMessage.Subject = subject;
                    mailMessage.Body = body;

                    // Send the email
                    try
                    {
                        smtpClient.Send(mailMessage);
                        Console.WriteLine("Email sent successfully.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to send email: ");

                    }
                }
            }
        }

        static void GetPreSignUrl()
        {
            string key = "example-file_.txt"; // You can adjust the key as per your folder structure
            string path = "example-file.txt"; // You can adjust the key as per your folder structure

            // Your AWS S3 bucket name
            string bucketName = "funda-ygncpa-test";

            string secretAccessKeyID = "weGK/SXenZQW9DKwqSaSKKltcD+wQkapRqmgAmrU";
            // The key (object key) for which you want to generate pre-signed URL
            string accessKeyID = "AKIATCKAPKXJUISBMQEC";

            // Set up your AWS credentials and specify the region
            var awsCredentials = new BasicAWSCredentials(accessKeyID, secretAccessKeyID);
            var region = RegionEndpoint.ILCentral1; // Change this to your desired region


            var s3Client = new AmazonS3Client(awsCredentials, region);

            // Create a request to generate a pre-signed URL for uploading the file
            var request = new GetPreSignedUrlRequest
            {
                BucketName = bucketName,
                Key = key,
                Verb = HttpVerb.PUT, // Specify the HTTP verb for the pre-signed URL (PUT for uploading)
                Expires = DateTime.UtcNow.AddHours(1), // URL expiration time
                Protocol = Protocol.HTTPS, // Use HTTPS for secure URLs,

            };


            // Generate the pre-signed URL

            //string preSignedUrl = s3Client.GeneratePresignedPost(request);

            //Console.WriteLine("Pre-signed URL for uploading file: " + preSignedUrl);

            //UploadFileToS3(preSignedUrl, path);
            //Console.WriteLine(url);
            Console.ReadLine();
        }

        static void UploadFileToS3(string preSignedUrl, string filePath)
        {
            using (var httpClient = new HttpClient())
            {
                using (var fileStream = File.OpenRead(filePath))
                {
                    var content = new StreamContent(fileStream);

                    // Make sure to set the correct content type based on the file type you are uploading
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/plain");

                    // Make the PUT request with the file content to the pre-signed URL
                    var response = httpClient.PutAsync(preSignedUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("File uploaded successfully to S3.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to upload file to S3. Status code: " + response.StatusCode);
                    }
                }
            }
        }
    }
}
