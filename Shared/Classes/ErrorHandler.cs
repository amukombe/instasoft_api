using System.Globalization;

namespace PaymentsAPI.Shared.Classes
{
    public class ErrorHandler
    {
        private readonly string _basePath;

        public ErrorHandler(IConfiguration configuration)
        {
            _basePath = configuration["Logs"] ?? AppContext.BaseDirectory;
        }

        public void LogFileError(string errorMessage)
        {
            try
            {
                var errorsDirectory = Path.Combine(_basePath, "Errors");
                Directory.CreateDirectory(errorsDirectory); // ensures folder exists

                var filePath = Path.Combine(
                    errorsDirectory,
                    DateTime.Today.ToString("yyyy_MM_dd", CultureInfo.InvariantCulture) + ".txt"
                );

                using var writer = new StreamWriter(filePath, append: true);

                writer.WriteLine();
                writer.WriteLine("Log Entry : ");
                writer.WriteLine(DateTime.Now.ToString(CultureInfo.InvariantCulture));
                writer.WriteLine("Error Message: " + errorMessage);
                writer.WriteLine(new string('_', 68));
            }
            catch
            {
               
            }
        }
    }
}
