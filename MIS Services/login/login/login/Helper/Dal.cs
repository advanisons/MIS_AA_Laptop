using Microsoft.Extensions.Configuration;
using System;

namespace login.Helper
{
    public class Dal : IDisposable
    {
        private readonly IConfigurationRoot _configuration;
        private bool _disposed = false;

        public Dal()
        {
            // Initialize the configuration object in the constructor
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public string GetConnectionString(string token)
        {
            // Get the database connection string using the initialized configuration object
            return _configuration.GetConnectionString(token);
        }
        public string GetConfigurationValue(string key)
        {
            // Get the database connection string using the initialized configuration object
            return _configuration[key];
        }

        // Destructor
        ~Dal()
        {
            Dispose(false);
        }

        // Dispose method to clean up resources
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Clean up managed resources if needed
                }

                // Clean up unmanaged resources if any
                _disposed = true;
            }
        }
    }
}


