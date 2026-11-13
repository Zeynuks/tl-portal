using Amazon.Runtime;
using Amazon.S3;
using Application.Interfaces;
using Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions
{
    internal static class S3ServiceCollectionExtensions
    {
        internal static IServiceCollection AddS3Storage( this IServiceCollection services,
            IConfiguration configuration )
        {
            S3Options options = configuration.GetSection( "S3" ).Get<S3Options>() ?? new S3Options();
            services.AddSingleton( options );
            services.AddSingleton<IAmazonS3>( _ =>
            {
                if ( !Uri.TryCreate( options.Endpoint, UriKind.Absolute, out Uri? endpoint ) ||
                     endpoint.Scheme is not ("http" or "https") ||
                     string.IsNullOrWhiteSpace( options.Bucket ) ||
                     string.IsNullOrWhiteSpace( options.AccessKey ) ||
                     string.IsNullOrWhiteSpace( options.SecretKey ) )
                {
                    throw new InvalidOperationException( "Configure S3 endpoint, bucket and credentials." );
                }

                return new AmazonS3Client(
                    new BasicAWSCredentials( options.AccessKey, options.SecretKey ),
                    new AmazonS3Config
                    {
                        ServiceURL = endpoint.AbsoluteUri,
                        AuthenticationRegion = options.Region,
                        ForcePathStyle = true,
                        RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                        ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
                    }
                );
            } );
            services.AddSingleton<IFileObjectStorage, S3FileObjectStorage>();

            return services;
        }
    }
}